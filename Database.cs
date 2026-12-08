// Database.cs — слой БД: схема, соединение, права, CRUD, health checker, валидация
using System.Data;
using System.Data.SQLite;

namespace DbApp;

// роли и права (пункт 4: разграничение прав)

public static class Roles
{
    public static readonly Dictionary<string,
        Dictionary<string, bool>> Perms = new()
        {
            ["admin"] = new()
            {
                ["create_table"] = true,
                ["insert"] = true,
                ["update"] = true,
                ["delete"] = true,
                ["manage_users"] = true,
                ["view"] = true,
                ["view_schema"] = true,
                ["health_check"] = true,
                ["run_tests"] = true,
                ["view_audit"] = true
            },

            ["user"] = new()
            {
                ["create_table"] = false,
                ["insert"] = true,
                ["update"] = true,
                ["delete"] = false,
                ["manage_users"] = false,
                ["view"] = true,
                ["view_schema"] = true,
                ["health_check"] = false,
                ["run_tests"] = false,
                ["view_audit"] = false
            },

            ["viewer"] = new()
            {
                ["create_table"] = false,
                ["insert"] = false,
                ["update"] = false,
                ["delete"] = false,
                ["manage_users"] = false,
                ["view"] = true,
                ["view_schema"] = true,
                ["health_check"] = false,
                ["run_tests"] = false,
                ["view_audit"] = false
            }
        };

    // Проверка разрешения
    public static bool HasPermission(
        string role,
        string permission)
    {
        return Perms.TryGetValue(role, out var permissions)
            && permissions.TryGetValue(permission, out bool allowed)
            && allowed;
    }
}

public class DbUser
{
    public int Id;
    public string Login = "";
    public string Role = "";
}

public static class Database
{
    const string DbFile = "app.db";
    const int MaxLoginAttempts = 5;
    const int LockoutSeconds = 60;

    static SQLiteConnection Connect()
    {
        var conn = new SQLiteConnection($"Data Source={DbFile};Version=3;");
        conn.Open();

        using (var cmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", conn))
        {
            cmd.ExecuteNonQuery();
        }

        return conn;
    }

    // инициализация системных таблиц (пункт 3: модель данных)
    public static void Init()
    {
        using var conn = Connect();

        Exec(conn, @"CREATE TABLE IF NOT EXISTS users(
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        login TEXT UNIQUE NOT NULL,
        password TEXT NOT NULL,
        role TEXT NOT NULL DEFAULT 'viewer',
        created_at TEXT DEFAULT CURRENT_TIMESTAMP)");

        Exec(conn, @"CREATE TABLE IF NOT EXISTS audit_log(
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        user TEXT,
        action TEXT,
        target TEXT,
        created_at TEXT DEFAULT CURRENT_TIMESTAMP)");

        // Создание администратора при первом запуске
        if (Query(conn, "SELECT COUNT(*) FROM users")
            .Rows[0][0].ToString() == "0")
        {
            string hash = PasswordSecurity.HashPassword("admin");

            using var cmd = new SQLiteCommand(
                @"INSERT INTO users(login, password, role)
              VALUES(@login, @password, @role)", conn);

            cmd.Parameters.AddWithValue("@login", "admin");
            cmd.Parameters.AddWithValue("@password", hash);
            cmd.Parameters.AddWithValue("@role", "admin");

            cmd.ExecuteNonQuery();
        }

        // Обновление старых паролей
        MigratePasswords(conn);
        MigrateLoginProtection(conn);
    }

    static void MigratePasswords(SQLiteConnection conn)
    {
        using var transaction = conn.BeginTransaction();

        var dt = new DataTable();

        using (var cmd = new SQLiteCommand(
            "SELECT id, password FROM users",
            conn, transaction))
        {
            using var adapter = new SQLiteDataAdapter(cmd);
            adapter.Fill(dt);
        }

        foreach (DataRow row in dt.Rows)
        {
            int id = Convert.ToInt32(row["id"]);
            string password = row["password"].ToString() ?? "";

            // Пропускаем уже хешированные пароли
            if (PasswordSecurity.IsHashed(password))
                continue;

            string hash = PasswordSecurity.HashPassword(password);

            using var cmd = new SQLiteCommand(
                "UPDATE users SET password = @password WHERE id = @id",
                conn, transaction);

            cmd.Parameters.AddWithValue("@password", hash);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    static void MigrateLoginProtection(SQLiteConnection conn)
    {
        var columns = Query(conn, "PRAGMA table_info(users)");

        var names = columns.Rows.Cast<DataRow>()
            .Select(r => r["name"].ToString())
            .ToList();

        if (!names.Contains("failed_attempts"))
        {
            Exec(conn, @"ALTER TABLE users
            ADD COLUMN failed_attempts INTEGER NOT NULL DEFAULT 0");
        }

        if (!names.Contains("locked_until"))
        {
            Exec(conn, @"ALTER TABLE users
            ADD COLUMN locked_until INTEGER NOT NULL DEFAULT 0");
        }
    }

    static void Exec(SQLiteConnection conn, string sql)
    {
        new SQLiteCommand(sql, conn).ExecuteNonQuery();
    }

    static DataTable Query(SQLiteConnection conn, string sql, params object[] args)
    {
        var cmd = new SQLiteCommand(sql, conn);
        for (int i = 0; i < args.Length; i++)
            cmd.Parameters.AddWithValue($"@p{i}", args[i]);
        // заменяем ? на именованные параметры
        for (int i = 0; i < args.Length; i++)
            sql = ReplaceFirst(sql, "?", $"@p{i}");
        cmd.CommandText = sql;
        var dt = new DataTable();
        new SQLiteDataAdapter(cmd).Fill(dt);
        return dt;
    }

    static string ReplaceFirst(string s, string old, string repl)
    {
        int i = s.IndexOf(old);
        return i < 0 ? s : s[..i] + repl + s[(i + old.Length)..];
    }

    public static DbUser? Login(
        string login,
        string password,
        out string error)
    {
        error = "";

        if (string.IsNullOrWhiteSpace(login) ||
            string.IsNullOrEmpty(password))
        {
            error = "Заполните логин и пароль";
            return null;
        }

        using var conn = Connect();

        var dt = Query(
            conn,
            @"SELECT id, login, password, role,
          failed_attempts, locked_until
          FROM users WHERE login=?",
            login
        );

        if (dt.Rows.Count == 0)
        {
            error = "Неверный логин или пароль";

            LogAction(login, "login_failed");

            return null;
        }

        var row = dt.Rows[0];

        int id = Convert.ToInt32(row["id"]);

        int attempts =
            Convert.ToInt32(row["failed_attempts"]);

        long lockedUntil =
            Convert.ToInt64(row["locked_until"]);

        long now =
            DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        // Проверяем временную блокировку
        if (lockedUntil > now)
        {
            long remaining = lockedUntil - now;

            error = $"Повторите вход через {remaining} сек.";

            return null;
        }

        // Если блокировка закончилась
        if (lockedUntil != 0 && lockedUntil <= now)
        {
            attempts = 0;

            Query(conn,
                @"UPDATE users
              SET failed_attempts=0, locked_until=0
              WHERE id=?",
                id);
        }

        string storedHash =
            row["password"].ToString() ?? "";

        // Неправильный пароль
        if (!PasswordSecurity.VerifyPassword(
            password, storedHash))
        {
            attempts++;

            if (attempts >= MaxLoginAttempts)
            {
                long newLock =
                    DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                    + LockoutSeconds;

                Query(conn,
                    @"UPDATE users
                  SET failed_attempts=?, locked_until=?
                  WHERE id=?",
                    attempts, newLock, id);

                error = $"Аккаунт заблокирован на {LockoutSeconds} сек.";

                LogAction(login, "login_failed");
                LogAction(login, "account_locked");
            }
            else
            {
                Query(conn,
                    @"UPDATE users
                  SET failed_attempts=?
                  WHERE id=?",
                    attempts, id);

                int remaining =
                    MaxLoginAttempts - attempts;

                error =
                    $"Неверный пароль. Осталось попыток: {remaining}";

                LogAction(login, "login_failed");
            }

            return null;
        }

        // Успешный вход — сбрасываем счётчик
        Query(conn,
            @"UPDATE users
          SET failed_attempts=0, locked_until=0
          WHERE id=?",
            id);

        return new DbUser
        {
            Id = id,
            Login = row["login"].ToString()!,
            Role = row["role"].ToString()!
        };
    }


    public static void LogAction(string user, string action, string target = "")
    {
        using var conn = Connect();
        Query(conn, "INSERT INTO audit_log(user,action,target) VALUES(?,?,?)", user, action, target);
    }

    public static DataTable ListUsers()
    {
        using var conn = Connect();
        return Query(conn, "SELECT id, login, role, created_at FROM users");
    }

    public static void AddUser(
    string login,
    string password,
    string role)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Введите логин.");

        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Введите пароль.");

        if (password.Length < 8)
            throw new ArgumentException(
                "Пароль должен содержать не менее 8 символов.");

        if (!Roles.Perms.ContainsKey(role))
            throw new ArgumentException("Недопустимая роль.");

        string hash = PasswordSecurity.HashPassword(password);

        using var conn = Connect();

        Query(
            conn,
            "INSERT INTO users(login,password,role) VALUES(?,?,?)",
            login.Trim(),
            hash,
            role
        );
    }


    // Проверка системных таблиц
    static bool IsSystemTable(string table)
    {
        return table.Equals(
            "users", StringComparison.OrdinalIgnoreCase)

            || table.Equals(
            "audit_log", StringComparison.OrdinalIgnoreCase)

            || table.StartsWith(
            "sqlite_", StringComparison.OrdinalIgnoreCase);
    }

    // Безопасное экранирование SQL-идентификаторов
    static string QuoteIdentifier(string name)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            name.Contains('\0'))
        {
            throw new ArgumentException(
                "Недопустимое имя таблицы или столбца.");
        }

        return "\"" + name.Replace("\"", "\"\"") + "\"";
    }

    // Проверка существования пользовательской таблицы
    static void EnsureUserTable(
        SQLiteConnection conn,
        string table)
    {
        if (string.IsNullOrWhiteSpace(table))
            throw new ArgumentException("Укажите таблицу.");

        if (IsSystemTable(table))
        {
            throw new UnauthorizedAccessException(
                "Доступ к системной таблице запрещён.");
        }

        var dt = Query(
            conn,
            @"SELECT name FROM sqlite_master
          WHERE type='table' AND name=? COLLATE NOCASE",
            table
        );

        if (dt.Rows.Count == 0)
        {
            throw new ArgumentException(
                "Указанная таблица не существует.");
        }
    }

    // Проверка существования столбцов
    static void EnsureColumns(
        SQLiteConnection conn,
        string table,
        IEnumerable<string> columns)
    {
        var dt = Query(
            conn,
            "SELECT name FROM pragma_table_info(?)",
            table
        );

        var existing = new HashSet<string>(
            dt.Rows.Cast<DataRow>()
                .Select(r => r["name"].ToString()!),
            StringComparer.OrdinalIgnoreCase
        );

        foreach (string column in columns)
        {
            if (!existing.Contains(column))
            {
                throw new ArgumentException(
                    $"Столбец '{column}' не существует.");
            }
        }
    }

    // ---- таблицы (пункт 3) ----
    public static List<string> GetTables()
    {
        using var conn = Connect();

        var dt = Query(conn,
            "SELECT name FROM sqlite_master WHERE type='table'");

        return dt.Rows.Cast<DataRow>()
            .Select(r => r["name"].ToString()!)
            .Where(name => !IsSystemTable(name))
            .OrderBy(name => name)
            .ToList();
    }

    public static List<(string Name, string Type)>
        GetColumns(string table)
    {
        using var conn = Connect();

        EnsureUserTable(conn, table);

        var dt = Query(
            conn,
            "SELECT name, type FROM pragma_table_info(?)",
            table
        );

        return dt.Rows.Cast<DataRow>()
            .Select(r => (
                r["name"].ToString()!,
                r["type"].ToString()!
            ))
            .ToList();
    }

    public static void CreateTable(string name, string columnsSql)
    {
        using var conn = Connect();
        Exec(conn, $"CREATE TABLE IF NOT EXISTS {name}({columnsSql})");
    }

    // ---- CRUD (пункт 6) ----
    public static DataTable SelectRows(string table)
    {
        using var conn = Connect();

        EnsureUserTable(conn, table);

        string safeTable = QuoteIdentifier(table);

        return Query(
            conn,
            $"SELECT * FROM {safeTable} LIMIT 100"
        );
    }


    public static void InsertRow(
        string table,
        Dictionary<string, object> values)
    {
        using var conn = Connect();

        EnsureUserTable(conn, table);

        if (values.Count == 0)
            throw new ArgumentException("Нет данных для добавления.");

        EnsureColumns(conn, table, values.Keys);

        string safeTable = QuoteIdentifier(table);

        string cols = string.Join(",",
            values.Keys.Select(QuoteIdentifier));

        string ph = string.Join(",",
            values.Keys.Select(_ => "?"));

        Query(
            conn,
            $"INSERT INTO {safeTable}({cols}) VALUES({ph})",
            values.Values.ToArray()
        );
    }



    public static void UpdateRow(
        string table,
        string pkCol,
        object pk,
        Dictionary<string, object> values)
    {
        using var conn = Connect();

        EnsureUserTable(conn, table);

        if (values.Count == 0)
            throw new ArgumentException("Нет данных для изменения.");

        EnsureColumns(
            conn,
            table,
            values.Keys.Append(pkCol)
        );

        string safeTable = QuoteIdentifier(table);
        string safePk = QuoteIdentifier(pkCol);

        string set = string.Join(",",
            values.Keys.Select(k =>
                $"{QuoteIdentifier(k)}=?"));

        Query(
            conn,
            $"UPDATE {safeTable} SET {set} WHERE {safePk}=?",
            values.Values.Append(pk).ToArray()
        );
    }



    public static void DeleteRow(
        string table,
        string pkCol,
        object pk)
    {
        using var conn = Connect();

        EnsureUserTable(conn, table);

        EnsureColumns(conn, table, new[] { pkCol });

        string safeTable = QuoteIdentifier(table);
        string safePk = QuoteIdentifier(pkCol);

        Query(
            conn,
            $"DELETE FROM {safeTable} WHERE {safePk}=?",
            pk
        );
    }


    // ---- health checker (пункт 5) ----
    public static List<(string, string)> HealthCheck()
    {
        var result = new List<(string, string)>();
        try
        {
            using var conn = Connect();
            Query(conn, "SELECT 1");
            result.Add(("OK", "Соединение с БД"));
            foreach (var t in new[] { "users", "audit_log" }.Concat(GetTables()))
            {
                try { Query(conn, $"SELECT COUNT(*) FROM {t}"); result.Add(("OK", $"Таблица {t} читается")); }
                catch (Exception ex) { result.Add(("FAIL", $"Таблица {t}: {ex.Message}")); }
            }
        }
        catch (Exception ex) { result.Add(("FAIL", $"БД недоступна: {ex.Message}")); }
        return result;
    }

    // ---- валидация данных (пункт 7) ----
    public static List<(string, string)> ValidateData()
    {
        var issues = new List<(string, string)>();
        using var conn = Connect();
        var dupes = Query(conn, "SELECT login FROM users GROUP BY login HAVING COUNT(*)>1");
        if (dupes.Rows.Count > 0)
            issues.Add(("FAIL", "Дубликаты логинов: " + string.Join(", ", dupes.Rows.Cast<DataRow>().Select(r => r["login"]))));
        var bad = Query(conn, "SELECT login FROM users WHERE role NOT IN ('admin','user','viewer')");
        if (bad.Rows.Count > 0)
            issues.Add(("FAIL", "Неизвестные роли: " + string.Join(", ", bad.Rows.Cast<DataRow>().Select(r => r["login"]))));
        var empty = Query(conn, "SELECT login FROM users WHERE TRIM(login)='' OR TRIM(password)=''");
        if (empty.Rows.Count > 0) issues.Add(("FAIL", "Пустые логины/пароли"));
        if (issues.Count == 0) issues.Add(("OK", "Валидация данных: нарушений не найдено"));
        return issues;
    }

    public static DataTable GetAuditLog()
    {
        using var conn = Connect();
        return Query(conn, "SELECT user, action, target, created_at FROM audit_log ORDER BY id DESC LIMIT 100");
    }

    // ---- Dashboard: статистика базы данных ----

    public static int GetTableCount()
    {
        return GetTables().Count;
    }

    public static long GetTotalRows()
    {
        using var conn = Connect();
        long total = 0;

        foreach (var table in GetTables())
        {
            string safeName = table.Replace("\"", "\"\"");

            var dt = Query(conn,
                $"SELECT COUNT(*) FROM \"{safeName}\"");

            total += Convert.ToInt64(dt.Rows[0][0]);
        }

        return total;
    }

    public static int GetUserCount()
    {
        using var conn = Connect();

        var dt = Query(conn, "SELECT COUNT(*) FROM users");

        return Convert.ToInt32(dt.Rows[0][0]);
    }

    public static long GetAuditCount()
    {
        using var conn = Connect();

        var dt = Query(conn, "SELECT COUNT(*) FROM audit_log");

        return Convert.ToInt64(dt.Rows[0][0]);
    }

    public static DataTable GetRecentActions()
    {
        using var conn = Connect();

        return Query(conn, @"SELECT
        user AS 'Пользователь',
        action AS 'Действие',
        target AS 'Объект',
        created_at AS 'Дата и время'
        FROM audit_log
        ORDER BY id DESC
        LIMIT 5");
    }

    public static bool IsConnected()
    {
        try
        {
            using var conn = Connect();
            Query(conn, "SELECT 1");
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static DataTable GetTableInfo(string table)
    {
        using var conn = Connect();
        EnsureUserTable(conn, table);

        return Query(
            conn,
            "SELECT * FROM pragma_table_info(?)",
            table
        );
    }

    public static DataTable GetForeignKeys(string table)
    {
        using var conn = Connect();
        EnsureUserTable(conn, table);

        return Query(
            conn,
            "SELECT * FROM pragma_foreign_key_list(?)",
            table
        );
    }

    public static string GetTableSql(string table)
    {
        using var conn = Connect();
        EnsureUserTable(conn, table);

        var dt = Query(conn,
            "SELECT sql FROM sqlite_master WHERE type='table' AND name=?",
            table);

        return dt.Rows.Count > 0
            ? dt.Rows[0]["sql"].ToString()!
            : "Таблица не найдена";
    }

    public static void FixGamesForeignKey()
    {
        using var conn = Connect();

        // Проверяем, существует ли уже связь
        var fk = Query(conn, "PRAGMA foreign_key_list('games')");

        if (fk.Rows.Cast<DataRow>().Any(r =>
            r["from"].ToString() == "genre_id" &&
            r["table"].ToString() == "genres" &&
            r["to"].ToString() == "id"))
            return;

        // Временно отключаем проверку внешних ключей
        Exec(conn, "PRAGMA foreign_keys = OFF");

        try
        {
            Exec(conn, "BEGIN TRANSACTION");

            Exec(conn, @"CREATE TABLE games_new(
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            title TEXT NOT NULL,
            price REAL NOT NULL,
            genre_id INTEGER,
            release_year INTEGER,
            FOREIGN KEY (genre_id) REFERENCES genres(id)
        )");

            Exec(conn, @"INSERT INTO games_new
            (id, title, price, genre_id, release_year)
            SELECT id, title, price, genre_id, release_year
            FROM games");

            Exec(conn, "DROP TABLE games");

            Exec(conn, "ALTER TABLE games_new RENAME TO games");

            // Проверяем целостность связей
            var errors = Query(conn, "PRAGMA foreign_key_check");

            if (errors.Rows.Count > 0)
                throw new Exception(
                    "Обнаружены нарушения связей в базе данных.");

            Exec(conn, "COMMIT");
        }
        catch
        {
            Exec(conn, "ROLLBACK");
            throw;
        }
        finally
        {
            Exec(conn, "PRAGMA foreign_keys = ON");
        }
    }

    public static int GetLockoutRemaining(string login)
    {
        using var conn = Connect();

        var dt = Query(
            conn,
            "SELECT locked_until FROM users WHERE login=?",
            login
        );

        if (dt.Rows.Count == 0)
            return 0;

        long lockedUntil =
            Convert.ToInt64(dt.Rows[0]["locked_until"]);

        long now =
            DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        return (int)Math.Max(0, lockedUntil - now);
    }

    public static bool ChangePassword(
        int userId,
        string currentPassword,
        string newPassword,
        out string error)
    {
        error = "";

        if (string.IsNullOrEmpty(currentPassword))
        {
            error = "Введите текущий пароль.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(newPassword) ||
            newPassword.Length < 8)
        {
            error = "Новый пароль должен содержать минимум 8 символов.";
            return false;
        }

        if (currentPassword == newPassword)
        {
            error = "Новый пароль должен отличаться от текущего.";
            return false;
        }

        using var conn = Connect();

        var dt = Query(
            conn,
            "SELECT login, password FROM users WHERE id=?",
            userId
        );

        if (dt.Rows.Count == 0)
        {
            error = "Пользователь не найден.";
            return false;
        }

        string login = dt.Rows[0]["login"].ToString()!;
        string storedHash = dt.Rows[0]["password"].ToString()!;

        // Проверка текущего пароля с учётом блокировки
        var verifiedUser = Login(
            login,
            currentPassword,
            out error
        );

        if (verifiedUser == null)
            return false;

        // Создаём новый хеш
        string newHash =
            PasswordSecurity.HashPassword(newPassword);

        using var cmd = new SQLiteCommand(
            @"UPDATE users
          SET password=@password,
              failed_attempts=0,
              locked_until=0
          WHERE id=@id AND password=@oldHash",
            conn
        );

        cmd.Parameters.AddWithValue("@password", newHash);
        cmd.Parameters.AddWithValue("@id", userId);
        cmd.Parameters.AddWithValue("@oldHash", storedHash);

        if (cmd.ExecuteNonQuery() != 1)
        {
            error = "Не удалось изменить пароль.";
            return false;
        }

        return true;
    }

}
