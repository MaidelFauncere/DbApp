// App.cs — GUI: серый минималистичный WinForms. Вход -> главное окно с разделами (пункты 3-7)
using System.Data;

namespace DbApp;

static class Style
{
    // серая палитра
    public static readonly Color Bg = Color.FromArgb(241, 245, 249);
    public static readonly Color Menu = Color.FromArgb(23, 38, 60);
    public static readonly Color Btn = Color.FromArgb(37, 99, 235);
    public static readonly Color Field = Color.White;
    public static readonly Color Fg = Color.FromArgb(30, 41, 59);

    public static Button MkButton(string text, EventHandler onClick, int w = 180)
    {
        var b = new Button { Text = text, BackColor = Btn, ForeColor = Fg, FlatStyle = FlatStyle.Flat,
            Width = w, Height = 30, Font = new Font("Segoe UI", 9.75f) };
        b.UseVisualStyleBackColor = false;
        b.Cursor = Cursors.Hand;
        b.ForeColor = Color.White;
        if (text == "Добавить" || text == "Создать") b.BackColor = Color.FromArgb(22, 131, 91);
        if (text == "Удалить") b.BackColor = Color.FromArgb(185, 28, 28);
        if (text == "Очистить" || text == "Сбросить")
        {
            b.BackColor = Color.FromArgb(226, 232, 240);
            b.ForeColor = Fg;
        }
        b.FlatAppearance.BorderSize = 0;
        b.Click += onClick;
        return b;
    }

    public static Label MkLabel(string text)
    {
        return new Label { Text = text, BackColor = Bg, ForeColor = Fg, Font = new Font("Segoe UI", 9.75f), AutoSize = true };
    }

    public static TextBox MkTextBox(int w = 180)
    {
        return new TextBox { BackColor = Field, ForeColor = Fg, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9.75f), Width = w };
    }

    public static DataGridView MkGrid()
    {
        var g = new DataGridView { BackgroundColor = Bg, ReadOnly = true, AllowUserToAddRows = false,
            AllowUserToDeleteRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BorderStyle = BorderStyle.FixedSingle, Dock = DockStyle.Fill };
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.None;
        g.GridColor = Color.FromArgb(226, 232, 240);
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 232, 240);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Fg;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 232, 240);
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Fg;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        g.ColumnHeadersHeight = 34;
        g.RowTemplate.Height = 30;
        g.DefaultCellStyle.Font = new Font("Segoe UI", 10);
        g.DefaultCellStyle.ForeColor = Fg;
        g.DefaultCellStyle.BackColor = Color.White;
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        g.DefaultCellStyle.SelectionForeColor = Fg;
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        g.EnableHeadersVisualStyles = false;
        return g;
    }

    public static DataGridView FillGrid(DataGridView g, DataTable dt)
    {
        g.DataSource = dt;
        return g;
    }
}

class LoginForm : Form
{
    readonly TextBox txtLogin = Style.MkTextBox();
    readonly TextBox txtPass = Style.MkTextBox();

    readonly Label errorLabel = new Label();

    readonly System.Windows.Forms.Timer lockoutTimer = new()
    {
        Interval = 1000
    };

    Button loginButton = null!;

    bool isLocked = false;

    public DbUser? User;

    public LoginForm()
    {
        Text = "DbApp — Авторизация";
        ClientSize = new Size(760, 430);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Style.Bg;
        StartPosition = FormStartPosition.CenterScreen;

        // Левая панель
        var leftPanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 280,
            BackColor = Style.Menu
        };

        // Иконка приложения
        var appIcon = new Label
        {
            Text = "\uE80A",
            Font = new Font("Segoe MDL2 Assets", 48),
            ForeColor = Color.White,
            Location = new Point(30, 65),
            AutoSize = true
        };

        // Название приложения
        var brand = new Label
        {
            Text = "DbApp",
            Font = new Font("Segoe UI", 32, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(25, 145),
            AutoSize = true
        };

        var description = new Label
        {
            Text = "Система управления\nбазами данных",
            Font = new Font("Segoe UI", 13),
            ForeColor = Color.FromArgb(203, 213, 225),
            Location = new Point(30, 215),
            Size = new Size(230, 65)
        };

        var separator = new Panel
        {
            BackColor = Color.FromArgb(51, 65, 85),
            Location = new Point(30, 295),
            Size = new Size(220, 1)
        };

        var slogan = new Label
        {
            Text = "Управление. Контроль.\nБезопасность.",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(148, 163, 184),
            Location = new Point(30, 315),
            Size = new Size(230, 60)
        };

        leftPanel.Controls.AddRange(new Control[]
        {
            appIcon,
            brand,
            description,
            separator,
            slogan
        });

        // Правая панель
        var rightPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Style.Bg
        };

        var heading = new Label
        {
            Text = "Вход в систему",
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            ForeColor = Style.Fg,
            Location = new Point(40, 30),
            AutoSize = true
        };

        var subtitle = new Label
        {
            Text = "Войдите в свой аккаунт",
            Font = new Font("Segoe UI", 11),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(43, 80),
            AutoSize = true
        };

        // Логин
        var lblL = Style.MkLabel("Логин");
        lblL.SetBounds(42, 125, 200, 22);

        var loginIcon = new Label
        {
            Text = "\uE77B",
            Font = new Font("Segoe MDL2 Assets", 16),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(42, 156),
            Size = new Size(30, 30)
        };

        txtLogin.SetBounds(78, 155, 355, 30);
        txtLogin.Font = new Font("Segoe UI", 12);
        txtLogin.PlaceholderText = "Введите логин";
        txtLogin.BackColor = Color.White;
        txtLogin.TabIndex = 0;

        // Пароль
        var lblP = Style.MkLabel("Пароль");
        lblP.SetBounds(42, 205, 200, 22);

        var passIcon = new Label
        {
            Text = "\uE72E",
            Font = new Font("Segoe MDL2 Assets", 16),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(42, 236),
            Size = new Size(30, 30)
        };

        txtPass.SetBounds(78, 235, 355, 30);
        txtPass.Font = new Font("Segoe UI", 12);
        txtPass.PlaceholderText = "Введите пароль";
        txtPass.BackColor = Color.White;
        txtPass.UseSystemPasswordChar = true;
        txtPass.TabIndex = 1;

        // Показать пароль
        var showPassword = new CheckBox
        {
            Text = "Показать пароль",
            Font = new Font("Segoe UI", 10),
            ForeColor = Style.Fg,
            Location = new Point(78, 275),
            AutoSize = true,
            Cursor = Cursors.Hand,
            TabIndex = 2
        };

        showPassword.CheckedChanged += (s, e) =>
        {
            txtPass.UseSystemPasswordChar =
                !showPassword.Checked;
        };

        // Сообщение об ошибке
        errorLabel.ForeColor = Color.FromArgb(185, 28, 28);
        errorLabel.Font = new Font("Segoe UI", 10);
        errorLabel.SetBounds(42, 310, 395, 24);
        errorLabel.Visible = false;

        // Кнопка входа
        var btn = Style.MkButton(
            "Войти в систему",
            (s, e) => DoLogin(),
            390
        );
        loginButton = btn;

        btn.SetBounds(42, 345, 390, 42);
        btn.BackColor = Style.Btn;
        btn.ForeColor = Color.White;
        btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;
        btn.TabIndex = 3;

        btn.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(29, 78, 216);

        // Нижняя подпись
        var footer = new Label
        {
            Text = "DbApp  •  Система управления БД",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(148, 163, 184),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(42, 398),
            Size = new Size(390, 22)
        };

        // Скрываем ошибку при изменении данных
        txtLogin.TextChanged += (s, e) =>
            errorLabel.Visible = false;

        txtPass.TextChanged += (s, e) =>
        {
            if (!isLocked)
                errorLabel.Visible = false;
        };

        rightPanel.Controls.AddRange(new Control[]
        {
            heading,
            subtitle,
            lblL,
            loginIcon,
            txtLogin,
            lblP,
            passIcon,
            txtPass,
            showPassword,
            errorLabel,
            btn,
            footer
        });

        Controls.Add(rightPanel);
        Controls.Add(leftPanel);

        AcceptButton = btn;

        lockoutTimer.Tick += (s, e) =>
        {
            UpdateLockout();
        };

        txtLogin.TextChanged += (s, e) =>
        {
            UpdateLockout();
        };

        Shown += (s, e) =>
        {
            txtLogin.Focus();

            UpdateLockout();
            lockoutTimer.Start();
        };

        FormClosed += (s, e) =>
        {
            lockoutTimer.Stop();
            lockoutTimer.Dispose();
        };
    }

    void UpdateLockout()
    {
        if (loginButton == null)
            return;

        int remaining = 0;

        try
        {
            if (!string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                remaining = Database.GetLockoutRemaining(
                    txtLogin.Text
                );
            }
        }
        catch (Exception)
        {
            return;
        }

        if (remaining > 0)
        {
            isLocked = true;

            loginButton.Enabled = false;

            loginButton.Text =
                $"Повторите через {remaining} сек.";

            loginButton.BackColor =
                Color.FromArgb(148, 163, 184);

            ShowError(
                $"Аккаунт заблокирован. Осталось {remaining} сек."
            );
        }
        else
        {
            if (isLocked)
            {
                errorLabel.Visible = false;
            }

            isLocked = false;

            loginButton.Enabled = true;
            loginButton.Text = "Войти в систему";
            loginButton.BackColor = Style.Btn;
        }
    }

    // Авторизация пользователя
    void DoLogin()
    {
        errorLabel.Visible = false;

        if (string.IsNullOrWhiteSpace(txtLogin.Text) ||
            string.IsNullOrEmpty(txtPass.Text))
        {
            ShowError("Заполните логин и пароль");
            return;
        }

        try
        {
            User = Database.Login(
                txtLogin.Text,
                txtPass.Text,
                out string error
            );

            if (User == null)
            {
                ShowError(error);

                txtPass.SelectAll();
                txtPass.Focus();

                UpdateLockout();

                return;
            }

            Database.LogAction(User.Login, "login");

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception)
        {
            ShowError("Ошибка авторизации. Попробуйте позже.");
        }
    }

    // Отображение ошибки
    void ShowError(string message)
    {
        errorLabel.Text = message;
        errorLabel.Visible = true;
    }
}

class MainForm : Form
{
    // главное окно: меню разделов + контент-зона
    readonly DbUser user;
    readonly Dictionary<string, bool> perms;
    readonly Panel content = new() { Dock = DockStyle.Fill, BackColor = Style.Bg };
    readonly TextBox txtTable = Style.MkTextBox();
    readonly TextBox txtCols = Style.MkTextBox(400);
    ComboBox cmbView = new(), cmbCrud = new(), cmbRole = new();
    TextBox txtULogin = Style.MkTextBox(), txtUPass = Style.MkTextBox();
    DataGridView gridHealth = Style.MkGrid(), gridData = Style.MkGrid(), gridCrud = Style.MkGrid();
    FlowLayoutPanel crudBtns = new();
    bool crudIgnoreSelection = false;
    TextBox txtCrudSearch = new();
    Label lblCrudCount = new();
    DataTable? crudSearchData;

    public bool LogoutRequested { get; private set; } = false;
    public MainForm(DbUser u)
    {
        user = u;
        perms = Roles.Perms[u.Role];

        Text = $"Управление БД — {u.Login} ({u.Role})";
        Size = new Size(1120, 760);
        MinimumSize = new Size(950, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Style.Bg;

        // Боковое меню
        var menu = new Panel
        {
            Dock = DockStyle.Left,
            Width = 250,
            BackColor = Style.Menu
        };

        // Название приложения
        var brand = new Label
        {
            Text = "DbApp",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(16, 14)
        };

        var title = new Label
        {
            Text = "УПРАВЛЕНИЕ БД  /  РАЗДЕЛЫ",
            ForeColor = Color.FromArgb(148, 163, 184),
            AutoSize = true,
            Location = new Point(18, 60)
        };

        menu.Controls.Add(brand);
        menu.Controls.Add(title);

        // Нижняя панель пользователя
        var bottomPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 165,
            BackColor = Style.Menu
        };

        var separator = new Panel
        {
            Location = new Point(12, 0),
            Size = new Size(226, 1),
            BackColor = Color.FromArgb(51, 65, 85)
        };

        var userIcon = new Label
        {
            Text = "\uE77B",
            Font = new Font("Segoe MDL2 Assets", 20),
            ForeColor = Color.White,
            Location = new Point(16, 14),
            Size = new Size(35, 35)
        };

        var profile = new Label
        {
            Text = u.Login,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Location = new Point(58, 10),
            AutoSize = true
        };

        var role = new Label
        {
            Text = u.Role,
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 9),
            Location = new Point(58, 33),
            AutoSize = true
        };

        // Кнопка смены пароля
        var changePassword = Style.MkButton(
            "Сменить пароль",
            (s, e) =>
            {
                using var form = new ChangePasswordForm(user);
                form.ShowDialog(this);
            },
            226
        );

        changePassword.SetBounds(12, 62, 226, 40);
        changePassword.BackColor = Color.FromArgb(51, 65, 85);
        changePassword.ForeColor = Color.White;
        changePassword.TextAlign = ContentAlignment.MiddleLeft;
        changePassword.Padding = new Padding(38, 0, 0, 0);

        changePassword.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(71, 85, 105);

        var passwordIcon = new Label
        {
            Text = "\uE72E",
            Font = new Font("Segoe MDL2 Assets", 14),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Location = new Point(12, 10),
            Size = new Size(24, 24)
        };

        passwordIcon.Click += (s, e) =>
            changePassword.PerformClick();

        changePassword.Controls.Add(passwordIcon);

        // Кнопка выхода
        var logout = Style.MkButton(
            "Выйти из аккаунта",
            (s, e) =>
            {
                var result = MessageBox.Show(
                    "Вы действительно хотите выйти из аккаунта?",
                    "Выход из аккаунта",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    LogoutRequested = true;
                    Close();
                }
            },
            226
        );

        logout.SetBounds(12, 112, 226, 40);
        logout.BackColor = Color.FromArgb(51, 65, 85);
        logout.ForeColor = Color.FromArgb(252, 165, 165);
        logout.TextAlign = ContentAlignment.MiddleLeft;
        logout.Padding = new Padding(38, 0, 0, 0);

        logout.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(127, 29, 29);

        // Иконка выхода
        var logoutIcon = new Label
        {
            Text = "\uE8AC",
            Font = new Font("Segoe MDL2 Assets", 14),
            ForeColor = Color.FromArgb(252, 165, 165),
            BackColor = Color.Transparent,
            Location = new Point(12, 10),
            Size = new Size(24, 24)
        };

        logoutIcon.Click += (s, e) => logout.PerformClick();
        logout.Controls.Add(logoutIcon);

        bottomPanel.Controls.AddRange(new Control[]
        {
            separator,
            userIcon,
            profile,
            role,
            changePassword,
            logout
        });

        menu.Controls.Add(bottomPanel);

        // Разделы и их иконки

        (string text, string icon, string permission, EventHandler fn)[] items =
        {
            ("Главная", "\uE80F",
                "view", (s,e) => PageDashboard()),

            ("Проектирование БД", "\uE943",
                "create_table", (s,e) => PageDesign()),

            ("Схема и связи данных", "\uE968",
                "view_schema", (s,e) => PageSchema()),

            ("Разграничение прав", "\uE72E",
                "manage_users", (s,e) => PageRoles()),

            ("Health checker / просмотр", "\uE9D9",
                "health_check", (s,e) => PageHealth()),

            (u.Role == "viewer"
                ? "Просмотр данных"
                : "Контроль: CRUD данных",
                "\uE80A", "view", (s,e) => PageCrud()),

            ("Система тестирования", "\uE9D5",
                "run_tests", (s,e) => PageTest()),

            ("Журнал действий", "\uE81C",
                "view_audit", (s,e) => PageAudit()),
        };


        int y = 92;

        var navButtons = new List<Button>();

        foreach (var (text, icon, permission, fn) in items)
        {
            // Пропускаем недоступные разделы
            if (!Roles.HasPermission(user.Role, permission))
                continue;

            var b = Style.MkButton(text, fn, 234);

            b.SetBounds(8, y, 234, 40);
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(38, 0, 0, 0);
            b.BackColor = Style.Menu;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 9.5f);

            b.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(51, 65, 85);

            // Иконка раздела
            var iconLabel = new Label
            {
                Text = icon,
                Font = new Font("Segoe MDL2 Assets", 14),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(12, 10),
                Size = new Size(24, 24)
            };

            iconLabel.Click += (s, e) => b.PerformClick();

            b.Controls.Add(iconLabel);

            b.Click += (s, e) =>
            {
                foreach (var item in navButtons)
                    item.BackColor = Style.Menu;

                b.BackColor = Style.Btn;
            };

            navButtons.Add(b);
            menu.Controls.Add(b);

            y += 46;
        }

        Controls.Add(content);
        Controls.Add(menu);

        navButtons[0].BackColor = Style.Btn;

        PageDashboard();
    }

    bool RequirePermission(string permission)
    {
        if (Roles.HasPermission(user.Role, permission))
            return true;

        MessageBox.Show(
            this,
            "У вас недостаточно прав для выполнения этой операции.",
            "Доступ запрещён",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        );

        return false;
    }

    void Clear() { content.Controls.Clear(); }

    void ClearCrudFields(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is TextBox tb && tb.Name.StartsWith("col_"))
            {
                tb.Clear();
            }

            if (control.HasChildren)
            {
                ClearCrudFields(control);
            }
        }
    }

    TextBox? FindCrudTextBox(Control parent, string name)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is TextBox tb && tb.Name == name)
                return tb;

            var found = FindCrudTextBox(control, name);

            if (found != null)
                return found;
        }

        return null;
    }

    Label Header(string text)
    {
        var l = Style.MkLabel(text); l.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        return l;
    }

    // пункт 3: проектирование БД — создание таблиц

    Panel CreateDashboardCard(
    string title,
    string value,
    string icon,
    Color accent)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(8)
        };

        var line = new Panel
        {
            Dock = DockStyle.Left,
            Width = 4,
            BackColor = accent
        };

        var iconLabel = new Label
        {
            Text = icon,
            Font = new Font("Segoe MDL2 Assets", 22),
            ForeColor = accent,
            Location = new Point(18, 18),
            Size = new Size(40, 40)
        };

        var titleLabel = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(65, 18),
            AutoSize = true
        };

        var valueLabel = new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 25, FontStyle.Bold),
            ForeColor = Style.Fg,
            Location = new Point(60, 43),
            AutoSize = true
        };

        card.Controls.AddRange(new Control[]
        {
        line,
        iconLabel,
        titleLabel,
        valueLabel
        });

        return card;
    }

    void PageDashboard()
    {
        Clear();

        // Основной контейнер
        var dashboard = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Style.Bg,
            Padding = new Padding(15),
            AutoScroll = true
        };

        dashboard.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        dashboard.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 80));

        dashboard.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 230));

        dashboard.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 85));

        dashboard.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 40));

        dashboard.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        // Заголовок
        var topPanel = new Panel
        {
            Dock = DockStyle.Fill
        };

        var heading = new Label
        {
            Text = "Главная страница",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Style.Fg,
            Location = new Point(5, 0),
            AutoSize = true
        };

        var welcome = new Label
        {
            Text = $"Добро пожаловать, {user.Login}!",
            Font = new Font("Segoe UI", 11),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(8, 42),
            AutoSize = true
        };

        var refresh = Style.MkButton(
            "Обновить",
            (s, e) => PageDashboard(),
            110
        );

        refresh.Size = new Size(110, 34);
        refresh.Dock = DockStyle.None;
        refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        refresh.SetBounds(
            topPanel.ClientSize.Width - 120,
            10,
            110,
            36
        );

        topPanel.Controls.AddRange(new Control[]
        {
        heading,
        welcome,
        refresh
        });

        dashboard.Controls.Add(topPanel, 0, 0);

        // Получение статистики
        string tables = "—";
        string records = "—";
        string users = "—";
        string actions = "—";

        bool connected = Database.IsConnected();
        bool isAdmin = perms["manage_users"];

        if (connected)
        {
            try
            {
                tables = Database.GetTableCount().ToString();
                records = Database.GetTotalRows().ToString();

                if (isAdmin)
                {
                    users = Database.GetUserCount().ToString();
                    actions = Database.GetAuditCount().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка получения статистики",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // Контейнер карточек
        var cards = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2
        };

        cards.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        cards.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        cards.RowStyles.Add(
            new RowStyle(SizeType.Percent, 50));

        cards.RowStyles.Add(
            new RowStyle(SizeType.Percent, 50));

        cards.Controls.Add(
            CreateDashboardCard(
                "Таблицы",
                tables,
                "\uE80A",
                Color.FromArgb(37, 99, 235)),
            0, 0);

        cards.Controls.Add(
            CreateDashboardCard(
                "Всего записей",
                records,
                "\uE8FD",
                Color.FromArgb(21, 128, 93)),
            1, 0);

        cards.Controls.Add(
            CreateDashboardCard(
                "Пользователи",
                users,
                "\uE716",
                Color.FromArgb(124, 58, 237)),
            0, 1);

        cards.Controls.Add(
            CreateDashboardCard(
                "Действия в журнале",
                actions,
                "\uE81C",
                Color.FromArgb(217, 119, 6)),
            1, 1);

        dashboard.Controls.Add(cards, 0, 1);

        // Состояние базы данных
        var statusPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(8)
        };

        var statusIcon = new Label
        {
            Text = connected ? "\uE73E" : "\uE711",
            Font = new Font("Segoe MDL2 Assets", 22),
            ForeColor = connected
                ? Color.SeaGreen
                : Color.Firebrick,
            Location = new Point(18, 18),
            Size = new Size(40, 40)
        };

        var statusText = new Label
        {
            Text = connected
                ? "База данных подключена"
                : "База данных недоступна",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = connected
                ? Color.SeaGreen
                : Color.Firebrick,
            Location = new Point(65, 10),
            AutoSize = true
        };

        var statusDescription = new Label
        {
            Text = "СУБД: SQLite  •  Файл: app.db",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(65, 36),
            AutoSize = true
        };

        statusPanel.Controls.AddRange(new Control[]
        {
        statusIcon,
        statusText,
        statusDescription
        });

        dashboard.Controls.Add(statusPanel, 0, 2);

        // Заголовок журнала
        var recentTitle = new Label
        {
            Text = "Последние действия",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Style.Fg,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0)
        };

        dashboard.Controls.Add(recentTitle, 0, 3);

        // Последние действия доступны администратору
        if (isAdmin && connected)
        {
            var recentGrid = Style.MkGrid();

            recentGrid.Dock = DockStyle.Fill;
            recentGrid.ReadOnly = true;
            recentGrid.AllowUserToAddRows = false;
            recentGrid.AllowUserToDeleteRows = false;
            recentGrid.Margin = new Padding(8);

            dashboard.Controls.Add(recentGrid, 0, 4);

            try
            {
                Style.FillGrid(
                    recentGrid,
                    Database.GetRecentActions()
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка загрузки журнала"
                );
            }
        }
        else
        {
            var info = new Label
            {
                Text = !connected
                    ? "Нет подключения к базе данных"
                    : "Журнал доступен администратору",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            dashboard.Controls.Add(info, 0, 4);
        }

        content.Controls.Add(dashboard);
    }

    void PageDesign()
    {
        if (!RequirePermission("create_table"))
            return;
        Clear();
        var header = Header("Проектирование БД — создание таблиц"); header.SetBounds(10, 10, 600, 24);
        var model = Style.MkLabel("Системная модель: users(id, login, password, role) | audit_log(id, user, action, target)");
        model.ForeColor = Color.FromArgb(85, 85, 85); model.SetBounds(10, 38, 700, 20);

        content.Controls.Add(header); content.Controls.Add(model);

        if (!perms["create_table"])
        {
            var den = Style.MkLabel("Недоступно для вашей роли"); den.ForeColor = Color.FromArgb(119, 119, 119);
            den.SetBounds(10, 70, 300, 20); content.Controls.Add(den);
            return;
        }

        var l1 = Style.MkLabel("Имя таблицы"); l1.SetBounds(10, 70, 100, 20);
        txtTable.SetBounds(120, 68, 200, 26);
        var l2 = Style.MkLabel("Колонки (по одной на строку: имя тип)"); l2.SetBounds(10, 105, 260, 20);
        txtCols.Multiline = true; txtCols.Height = 90; txtCols.SetBounds(10, 125, 400, 90);
        txtCols.Text = "id INTEGER PRIMARY KEY AUTOINCREMENT\r\n";
        var btn = Style.MkButton("Создать", (s, e) => DoCreateTable(), 100); btn.SetBounds(10, 225, 100, 30);

        var lt = Style.MkLabel("Таблицы БД:"); lt.SetBounds(10, 265, 100, 20);
        var grid = Style.MkGrid();
        var holder = new Panel { Dock = DockStyle.Bottom, Height = 250 };
        holder.Controls.Add(grid);
        grid.Dock = DockStyle.Fill;

        var tables = new DataTable(); tables.Columns.Add("Таблицы");
        foreach (var t in Database.GetTables()) tables.Rows.Add(t);
        Style.FillGrid(grid, tables);

        content.Controls.AddRange(new Control[] { l1, txtTable, l2, txtCols, btn, lt, holder });
    }

    void DoCreateTable()
    {
        var name = txtTable.Text.Trim();
        if (name == "" || txtCols.Text.Trim() == "") { MessageBox.Show("Заполните имя и колонки"); return; }
        try
        {
            var cols = string.Join(", ",
                txtCols.Text
                .Split('\n')
                .Select(s => s.Trim().TrimEnd(',').Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s)));
            Database.CreateTable(name, cols);
            Database.LogAction(user.Login, "create_table", name);
            MessageBox.Show($"Таблица {name} создана", "OK");
            PageDesign();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    // пункт 3(б): схема данных
    void PageSchema()
    {
        if (!RequirePermission("view_schema"))
            return;
        Clear();

        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 85,
            BackColor = Style.Bg
        };

        var header = Header("Схема и связи данных");
        header.SetBounds(20, 12, 400, 30);

        var subtitle = new Label
        {
            Text = "Визуальная структура базы данных",
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 10),
            AutoSize = true,
            Location = new Point(20, 45)
        };

        var refresh = Style.MkButton(
            "Обновить",
            (s, e) => PageSchema(),
            110
        );

        refresh.Size = new Size(110, 36);

        headerPanel.Resize += (s, e) =>
        {
            refresh.Location = new Point(
                headerPanel.ClientSize.Width - refresh.Width - 20,
                20
            );
        };

        refresh.Location = new Point(
            headerPanel.ClientSize.Width - refresh.Width - 20,
            20
        );

        headerPanel.Controls.AddRange(new Control[]
        {
        header,
        subtitle,
        refresh
        });

        // Нижняя панель с обозначениями
        var legend = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 35,
            Text = "PK — первичный ключ    |    FK — внешний ключ    |    Линия — связь таблиц",
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 9),
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Рабочая область диаграммы
        var scrollPanel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Style.Bg
        };

        var canvas = new Panel
        {
            Location = new Point(0, 0),
            BackColor = Color.FromArgb(241, 245, 249)
        };

        scrollPanel.Controls.Add(canvas);

        content.Controls.Add(scrollPanel);
        content.Controls.Add(legend);
        content.Controls.Add(headerPanel);

        BuildSchema(canvas);
    }

    void BuildSchema(Panel canvas)
    {
        var tables = Database.GetTables();

        var cards = new Dictionary<string, Panel>();

        var relations = new List<(string From, string To)>();

        int x = 30;
        int y = 30;
        int rowHeight = 0;
        int index = 0;

        foreach (var table in tables)
        {
            var columns = Database.GetTableInfo(table);
            var foreignKeys = Database.GetForeignKeys(table);

            var fkColumns = new HashSet<string>();

            foreach (DataRow fk in foreignKeys.Rows)
            {
                fkColumns.Add(fk["from"].ToString()!);

                relations.Add((
                    table,
                    fk["table"].ToString()!
                ));
            }

            // Карточка таблицы
            var card = new Panel
            {
                Location = new Point(x, y),
                Width = 240,
                Height = 42 + columns.Rows.Count * 30,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Заголовок таблицы
            var title = new Label
            {
                Text = "   " + table,
                Dock = DockStyle.Top,
                Height = 38,
                BackColor = Style.Btn,
                ForeColor = Color.White,
                Font = new Font(
                    "Segoe UI", 11, FontStyle.Bold
                ),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.SizeAll
            };

            card.Controls.Add(title);

            int fieldY = 40;

            foreach (DataRow column in columns.Rows)
            {
                string name = column["name"].ToString()!;
                string type = column["type"].ToString()!;

                bool isPk = Convert.ToInt32(column["pk"]) > 0;
                bool isFk = fkColumns.Contains(name);

                string prefix = isPk && isFk ? "PK/FK" :
                                isPk ? "PK" :
                                isFk ? "FK" : "";

                var field = new Label
                {
                    Text = $"{prefix,-6} {name} : {type}",
                    Location = new Point(8, fieldY),
                    Size = new Size(222, 28),
                    Font = new Font("Segoe UI", 9),
                    ForeColor = isPk
                        ? Color.FromArgb(180, 120, 20)
                        : isFk
                            ? Color.FromArgb(37, 99, 235)
                            : Style.Fg,
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                };

                card.Controls.Add(field);

                fieldY += 30;
            }

            canvas.Controls.Add(card);
            cards[table] = card;

            // Перемещение карточки мышкой
            bool dragging = false;
            Point dragStart = Point.Empty;

            title.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Left)
                    return;

                dragging = true;
                dragStart = Cursor.Position;

                card.BringToFront();
            };

            title.MouseMove += (s, e) =>
            {
                if (!dragging)
                    return;

                var current = Cursor.Position;

                int dx = current.X - dragStart.X;
                int dy = current.Y - dragStart.Y;

                card.Left = Math.Max(0, card.Left + dx);
                card.Top = Math.Max(0, card.Top + dy);

                dragStart = current;

                canvas.Width = Math.Max(
                    canvas.Width, card.Right + 30
                );

                canvas.Height = Math.Max(
                    canvas.Height, card.Bottom + 30
                );

                canvas.Invalidate();
            };

            title.MouseUp += (s, e) =>
            {
                dragging = false;
            };

            title.MouseCaptureChanged += (s, e) =>
            {
                dragging = false;
            };

            // Расположение карточек
            rowHeight = Math.Max(rowHeight, card.Height);

            index++;

            if (index % 2 == 0)
            {
                x = 30;
                y += rowHeight + 90;
                rowHeight = 0;
            }
            else
            {
                x += 350;
            }
        }

        canvas.Size = new Size(
            Math.Max(680, content.Width - 30),
            Math.Max(600, y + rowHeight + 50)
        );

        // Рисование сетки и связей
        canvas.Paint += (s, e) =>
        {
            var g = e.Graphics;

            g.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using var gridPen = new Pen(
                Color.FromArgb(226, 232, 240), 1
            );

            // Фоновая сетка
            for (int gx = 0; gx < canvas.Width; gx += 20)
            {
                g.DrawLine(
                    gridPen, gx, 0, gx, canvas.Height
                );
            }

            for (int gy = 0; gy < canvas.Height; gy += 20)
            {
                g.DrawLine(
                    gridPen, 0, gy, canvas.Width, gy
                );
            }

            // Линии между таблицами
            using var relationPen = new Pen(
                Color.FromArgb(100, 116, 139), 2
            );

            relationPen.EndCap =
                System.Drawing.Drawing2D.LineCap.ArrowAnchor;

            foreach (var relation in relations)
            {
                if (!cards.ContainsKey(relation.From) ||
                    !cards.ContainsKey(relation.To))
                    continue;

                var from = cards[relation.From];
                var to = cards[relation.To];

                if (from == to)
                    continue;

                Point start;
                Point end;

                if (from.Right <= to.Left)
                {
                    start = new Point(
                        from.Right, from.Top + 20
                    );

                    end = new Point(
                        to.Left, to.Top + 20
                    );
                }
                else if (to.Right <= from.Left)
                {
                    start = new Point(
                        from.Left, from.Top + 20
                    );

                    end = new Point(
                        to.Right, to.Top + 20
                    );
                }
                else if (from.Top < to.Top)
                {
                    start = new Point(
                        from.Left + from.Width / 2,
                        from.Bottom
                    );

                    end = new Point(
                        to.Left + to.Width / 2,
                        to.Top
                    );
                }
                else
                {
                    start = new Point(
                        from.Left + from.Width / 2,
                        from.Top
                    );

                    end = new Point(
                        to.Left + to.Width / 2,
                        to.Bottom
                    );
                }

                g.DrawLine(relationPen, start, end);
            }
        };

        canvas.Invalidate();
    }

    // пункт 4: разграничение прав
    void PageRoles()
    {
        if (!RequirePermission("manage_users"))
            return;
        // Сохраняем поля перед очисткой старой страницы
        txtULogin.Parent?.Controls.Remove(txtULogin);
        txtUPass.Parent?.Controls.Remove(txtUPass);

        Clear();

        Color muted = Color.FromArgb(100, 116, 139);

        // Основная панель с прокруткой
        var scroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Style.Bg
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 0,
            Padding = new Padding(20),
            BackColor = Style.Bg
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        // Добавление блоков на страницу
        void AddBlock(Control block, int height)
        {
            int row = layout.RowCount++;

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, height));

            block.Dock = DockStyle.Fill;
            block.Margin = new Padding(0, 0, 0, 12);

            layout.Controls.Add(block, 0, row);
        }

        // Заголовок страницы
        var headerPanel = new Panel();

        var heading = new Label
        {
            Text = "Разграничение прав",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(0, 0)
        };

        var subtitle = new Label
        {
            Text = "Управление пользователями и разрешениями доступа",
            Font = new Font("Segoe UI", 10),
            ForeColor = muted,
            AutoSize = true,
            Location = new Point(2, 35)
        };

        headerPanel.Controls.AddRange(new Control[]
        {
        heading, subtitle
        });

        AddBlock(headerPanel, 75);

        // Карточка текущей роли
        var profilePanel = new Panel
        {
            BackColor = Color.White
        };

        var roleIcon = new Label
        {
            Text = "\uE72E",
            Font = new Font("Segoe MDL2 Assets", 24),
            ForeColor = Style.Btn,
            Location = new Point(15, 17),
            Size = new Size(45, 45)
        };

        var roleTitle = new Label
        {
            Text = "Ваша текущая роль",
            ForeColor = muted,
            AutoSize = true,
            Location = new Point(65, 10)
        };

        string roleName = user.Role switch
        {
            "admin" => "Администратор",
            "user" => "Пользователь",
            "viewer" => "Наблюдатель",
            _ => user.Role
        };

        var roleValue = new Label
        {
            Text = $"{roleName} ({user.Role})",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(65, 32)
        };

        profilePanel.Controls.AddRange(new Control[]
        {
        roleIcon, roleTitle, roleValue
        });

        AddBlock(profilePanel, 85);

        // Матрица прав доступа
        var dt = new DataTable();

        dt.Columns.Add("Разрешение");
        dt.Columns.Add("Admin");
        dt.Columns.Add("User");
        dt.Columns.Add("Viewer");

        (string key, string name)[] permissions =
        {
        ("view", "Просмотр данных"),
        ("insert", "Добавление записей"),
        ("update", "Изменение записей"),
        ("delete", "Удаление записей"),
        ("create_table", "Создание таблиц"),
        ("manage_users", "Управление пользователями")
    };

        foreach (var (key, name) in permissions)
        {
            dt.Rows.Add(
                name,
                Roles.Perms["admin"][key] ? "Да" : "Нет",
                Roles.Perms["user"][key] ? "Да" : "Нет",
                Roles.Perms["viewer"][key] ? "Да" : "Нет"
            );
        }

        var rightsPanel = new Panel
        {
            BackColor = Color.White,
            Padding = new Padding(12)
        };

        var rightsTitle = new Label
        {
            Text = "Права доступа",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Style.Fg,
            Dock = DockStyle.Top,
            Height = 35
        };

        var grid = Style.MkGrid();

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        grid.AutoGenerateColumns = true;
        grid.BindingContext = new BindingContext();

        Style.FillGrid(grid, dt);

        if (grid.Columns.Count > 0)
        {
            grid.Columns[0].FillWeight = 220;
        }

        for (int i = 1; i < grid.Columns.Count; i++)
        {
            grid.Columns[i].FillWeight = 80;

            grid.Columns[i].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.Columns[i].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        // Цвет разрешений
        grid.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 1)
                return;

            if (e.Value?.ToString() == "Да")
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(22, 128, 75);
            }
            else
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(185, 28, 28);
            }
        };

        grid.ClearSelection();

        rightsPanel.Controls.Add(grid);
        rightsPanel.Controls.Add(rightsTitle);

        AddBlock(rightsPanel, 300);

        // Управление пользователями только для администратора
        if (perms["manage_users"])
        {
            var addPanel = new Panel
            {
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            var addTitle = new Label
            {
                Text = "Добавление пользователя",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Style.Fg,
                AutoSize = true,
                Location = new Point(15, 12)
            };

            var lblLogin = Style.MkLabel("Логин");
            lblLogin.SetBounds(15, 48, 160, 22);

            var lblPass = Style.MkLabel("Пароль");
            lblPass.SetBounds(195, 48, 160, 22);

            var lblRole = Style.MkLabel("Роль");
            lblRole.SetBounds(375, 48, 130, 22);

            txtULogin.Text = "";
            txtULogin.PlaceholderText = "Введите логин";
            txtULogin.SetBounds(15, 73, 165, 28);

            txtUPass.Text = "";
            txtUPass.PlaceholderText = "Введите пароль";
            txtUPass.UseSystemPasswordChar = true;
            txtUPass.SetBounds(195, 73, 165, 28);

            cmbRole = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            cmbRole.Items.AddRange(new object[]
            {
            "admin", "user", "viewer"
            });

            cmbRole.SelectedIndex = 2;
            cmbRole.SetBounds(375, 73, 135, 28);

            var btn = Style.MkButton(
                "Добавить пользователя",
                (s, e) => DoAddUser(),
                220
            );

            btn.SetBounds(15, 118, 220, 36);

            addPanel.Controls.AddRange(new Control[]
            {
            addTitle,
            lblLogin,
            lblPass,
            lblRole,
            txtULogin,
            txtUPass,
            cmbRole,
            btn
            });

            AddBlock(addPanel, 185);

            // Список пользователей
            var usersPanel = new Panel
            {
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            var usersTitle = new Label
            {
                Text = "Зарегистрированные пользователи",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Style.Fg,
                Dock = DockStyle.Top,
                Height = 35
            };

            var grid2 = Style.MkGrid();

            grid2.Dock = DockStyle.Fill;
            grid2.ReadOnly = true;
            grid2.AllowUserToAddRows = false;
            grid2.RowHeadersVisible = false;
            grid2.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            Style.FillGrid(grid2, Database.ListUsers());

            if (grid2.Columns.Contains("id"))
            {
                grid2.Columns["id"].HeaderText = "ID";
                grid2.Columns["id"].FillWeight = 35;
            }

            if (grid2.Columns.Contains("login"))
                grid2.Columns["login"].HeaderText = "Логин";

            if (grid2.Columns.Contains("role"))
                grid2.Columns["role"].HeaderText = "Роль";

            if (grid2.Columns.Contains("created_at"))
            {
                grid2.Columns["created_at"].HeaderText =
                    "Дата регистрации";

                grid2.Columns["created_at"].FillWeight = 150;
            }

            grid2.ClearSelection();

            usersPanel.Controls.Add(grid2);
            usersPanel.Controls.Add(usersTitle);

            AddBlock(usersPanel, 260);
        }

        scroll.Controls.Add(layout);
        content.Controls.Add(scroll);
    }

    void DoAddUser()
    {
        try
        {
            Database.AddUser(txtULogin.Text.Trim(), txtUPass.Text, cmbRole.Text);
            Database.LogAction(user.Login, "add_user", txtULogin.Text);
            PageRoles();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    // пункт 5: health checker + просмотр БД

    void PageHealth()
    {
        if (!RequirePermission("health_check"))
            return;
        Clear();

        var scroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Style.Bg
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 0,
            Padding = new Padding(20),
            BackColor = Style.Bg
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        scroll.Controls.Add(layout);
        content.Controls.Add(scroll);

        void AddBlock(Control control)
        {
            int row = layout.RowCount++;

            layout.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            control.Dock = DockStyle.Top;
            control.Margin = new Padding(0, 0, 0, 12);

            layout.Controls.Add(control, 0, row);
        }

        // Заголовок страницы
        var headerPanel = new Panel
        {
            Height = 65,
            BackColor = Style.Bg
        };

        var header = new Label
        {
            Text = "Диагностика базы данных",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(5, 0)
        };

        var subtitle = new Label
        {
            Text = "Проверка работоспособности и просмотр содержимого БД",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(100, 116, 139),
            AutoSize = true,
            Location = new Point(5, 35)
        };

        headerPanel.Controls.AddRange(new Control[]
        {
        header, subtitle
        });

        AddBlock(headerPanel);

        // Карточка состояния базы данных
        var statusPanel = new Panel
        {
            Height = 85,
            BackColor = Color.White
        };

        var statusIcon = new Label
        {
            Text = "\uE9D9",
            Font = new Font("Segoe MDL2 Assets", 26),
            ForeColor = Style.Btn,
            Location = new Point(20, 22),
            Size = new Size(45, 45)
        };

        var statusText = new Label
        {
            Text = "Диагностика не запущена",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(80, 15)
        };

        var statusDescription = new Label
        {
            Text = "СУБД: SQLite  •  Файл: app.db",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(100, 116, 139),
            AutoSize = true,
            Location = new Point(80, 43)
        };

        statusPanel.Controls.AddRange(new Control[]
        {
        statusIcon, statusText, statusDescription
        });

        AddBlock(statusPanel);

        // Карточки статистики
        var stats = new TableLayoutPanel
        {
            Height = 100,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = Style.Bg
        };

        for (int i = 0; i < 3; i++)
        {
            stats.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100f / 3));
        }

        Label CreateStat(string title, Color color, int column)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 8, 0)
            };

            var accent = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = color
            };

            var caption = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = true,
                Location = new Point(15, 15)
            };

            var value = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = color,
                AutoSize = true,
                Location = new Point(15, 40)
            };

            card.Controls.AddRange(new Control[]
            {
            accent, caption, value
            });

            stats.Controls.Add(card, column, 0);

            return value;
        }

        var totalValue = CreateStat(
            "Всего проверок",
            Style.Btn,
            0);

        var successValue = CreateStat(
            "Успешно",
            Color.FromArgb(21, 128, 61),
            1);

        var errorValue = CreateStat(
            "Ошибок",
            Color.FromArgb(220, 38, 38),
            2);

        AddBlock(stats);

        // Блок результатов диагностики
        var healthPanel = new Panel
        {
            Height = 380,
            BackColor = Color.White,
            Padding = new Padding(15)
        };

        var healthHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 55
        };

        var healthTitle = new Label
        {
            Text = "Результаты диагностики",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(0, 8)
        };

        gridHealth = Style.MkGrid();

        gridHealth.Dock = DockStyle.Fill;
        gridHealth.ReadOnly = true;
        gridHealth.AllowUserToAddRows = false;
        gridHealth.RowHeadersVisible = false;
        gridHealth.AutoGenerateColumns = true;
        gridHealth.BindingContext = new BindingContext();

        gridHealth.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        // Цвета результатов проверки
        gridHealth.CellFormatting += (s, e) =>
        {
            if (e.Value == null)
                return;

            string value = e.Value.ToString() ?? "";

            if (value == "OK")
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(21, 128, 61);

                e.CellStyle.SelectionForeColor =
                    Color.FromArgb(21, 128, 61);
            }
            else if (value == "FAIL")
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(220, 38, 38);

                e.CellStyle.SelectionForeColor =
                    Color.FromArgb(220, 38, 38);
            }
        };

        // Запуск диагностики
        void RunHealth()
        {
            var results = Database.HealthCheck();

            int total = results.Count;
            int success = results.Count(r => r.Item1 == "OK");
            int errors = results.Count(r => r.Item1 == "FAIL");

            totalValue.Text = total.ToString();
            successValue.Text = success.ToString();
            errorValue.Text = errors.ToString();

            var dt = new DataTable();

            dt.Columns.Add("Статус");
            dt.Columns.Add("Проверка");

            foreach (var result in results)
            {
                dt.Rows.Add(result.Item1, result.Item2);
            }

            Style.FillGrid(gridHealth, dt);

            if (gridHealth.Columns.Count > 0)
            {
                gridHealth.Columns[0].FillWeight = 25;
            }

            if (gridHealth.Columns.Count > 1)
            {
                gridHealth.Columns[1].FillWeight = 75;
            }

            gridHealth.ClearSelection();

            if (errors == 0 && total > 0)
            {
                statusIcon.Text = "\uE73E";
                statusIcon.ForeColor = Color.FromArgb(21, 128, 61);

                statusText.Text = "Все проверки пройдены";
                statusText.ForeColor = Color.FromArgb(21, 128, 61);
            }
            else
            {
                statusIcon.Text = "\uE783";
                statusIcon.ForeColor = Color.FromArgb(220, 38, 38);

                statusText.Text = "Обнаружены проблемы";
                statusText.ForeColor = Color.FromArgb(220, 38, 38);
            }

            statusDescription.Text =
                $"Последняя проверка: {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
        }

        var btnHealth = Style.MkButton(
            "Запустить проверку",
            (s, e) => RunHealth(),
            180
        );

        btnHealth.Size = new Size(180, 36);

        btnHealth.Location = new Point(
            Math.Max(0, healthHeader.Width - 180),
            0
        );

        healthHeader.Resize += (s, e) =>
        {
            btnHealth.Location = new Point(
                Math.Max(0, healthHeader.Width - 180),
                0
            );
        };

        healthHeader.Controls.AddRange(new Control[]
        {
        healthTitle, btnHealth
        });

        healthPanel.Controls.Add(gridHealth);
        healthPanel.Controls.Add(healthHeader);

        AddBlock(healthPanel);

        // Просмотр содержимого таблиц
        var viewPanel = new Panel
        {
            Height = 340,
            BackColor = Color.White,
            Padding = new Padding(15)
        };

        var viewHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 100
        };

        var viewTitle = new Label
        {
            Text = "Просмотр содержимого таблиц",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(0, 0)
        };

        var lbl = new Label
        {
            Text = "Выберите таблицу",
            Font = new Font("Segoe UI", 9),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(0, 32)
        };

        cmbView = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10),
            Location = new Point(0, 55),
            Width = 220
        };

        // Только пользовательские таблицы
        cmbView.Items.AddRange(
            Database.GetTables().ToArray());

        if (cmbView.Items.Count > 0)
            cmbView.SelectedIndex = 0;

        var btnView = Style.MkButton(
            "Показать",
            (s, e) =>
            {
                if (cmbView.SelectedItem != null)
                    DoView();
            },
            110
        );

        btnView.SetBounds(235, 52, 110, 34);
        btnView.Enabled = cmbView.Items.Count > 0;

        viewHeader.Controls.AddRange(new Control[]
        {
        viewTitle, lbl, cmbView, btnView
        });

        gridData = Style.MkGrid();

        gridData.Dock = DockStyle.Fill;
        gridData.ReadOnly = true;
        gridData.AllowUserToAddRows = false;
        gridData.RowHeadersVisible = false;
        gridData.AutoGenerateColumns = true;
        gridData.BindingContext = new BindingContext();

        viewPanel.Controls.Add(gridData);
        viewPanel.Controls.Add(viewHeader);

        AddBlock(viewPanel);

        // Автоматическая проверка при открытии страницы
        RunHealth();
    }


    void DoHealth()
    {
        var dt = new DataTable();
        dt.Columns.Add("Статус"); dt.Columns.Add("Проверка");
        foreach (var (s, m) in Database.HealthCheck()) dt.Rows.Add(s, m);
        Style.FillGrid(gridHealth, dt);
        Database.LogAction(user.Login, "health_check");
    }

    void DoView()
    {
        Style.FillGrid(gridData, Database.SelectRows(cmbView.Text));
    }

    // пункт 6: контроль данных

    void PageCrud()
    {
        Clear();

        // Заголовок
        var header = Header("Контроль данных (CRUD)");

        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 45,
            BackColor = Style.Bg
        };

        header.SetBounds(15, 10, 400, 28);
        headerPanel.Controls.Add(header);

        // Выбор таблицы
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 50,
            BackColor = Style.Bg,
            WrapContents = false,
            Padding = new Padding(10, 5, 0, 5)
        };

        var lbl = Style.MkLabel("Таблица:");

        cmbCrud = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 170,
            Font = new Font("Segoe UI", 10)
        };

        cmbCrud.Items.AddRange(Database.GetTables().ToArray());

        if (cmbCrud.Items.Count > 0)
            cmbCrud.SelectedIndex = 0;

        var btn = Style.MkButton(
            "Открыть",
            (s, e) =>
            {
                if (cmbCrud.SelectedIndex < 0) return;
                crudSearchData = null;
                txtCrudSearch.Clear();
                ShowCrudTable(cmbCrud.Text);
            },
            90);

        panel.Controls.AddRange(new Control[]
        {
        lbl, cmbCrud, btn
        });

        foreach (Control c in panel.Controls)
            c.Margin = new Padding(5, 7, 5, 5);

        // Поиск по всем колонкам открытой таблицы
        crudSearchData = null;
        var searchPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 45,
            BackColor = Style.Bg,
            WrapContents = false,
            Padding = new Padding(10, 3, 0, 3)
        };
        txtCrudSearch = Style.MkTextBox(190);
        txtCrudSearch.PlaceholderText = "Поиск по таблице...";
        lblCrudCount = Style.MkLabel("Записей: 0");
        var resetSearch = Style.MkButton("Сбросить", (s, e) => txtCrudSearch.Clear(), 90);
        searchPanel.Controls.AddRange(new Control[]
        {
            Style.MkLabel("Поиск:"), txtCrudSearch, resetSearch, lblCrudCount
        });
        foreach (Control c in searchPanel.Controls)
            c.Margin = new Padding(5, 6, 5, 4);
        txtCrudSearch.TextChanged += (s, e) => ApplyCrudSearch();

        // Область ввода данных
        crudBtns = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 260,
            AutoScroll = true,
            WrapContents = false,
            FlowDirection = FlowDirection.TopDown,
            BackColor = Style.Bg,
            Padding = new Padding(10, 5, 5, 5)
        };

        // Таблица данных
        gridCrud = Style.MkGrid();

        gridCrud.SelectionChanged += (s, e) =>
        {
            if (crudIgnoreSelection || gridCrud.CurrentCell == null ||
                gridCrud.CurrentRow == null || gridCrud.SelectedCells.Count == 0)
                return;

            foreach (DataGridViewColumn column in gridCrud.Columns)
            {
                string columnName = column.Name;

                var textBox = FindCrudTextBox(crudBtns, "col_" + columnName);

                if (textBox != null)
                {
                    var value = gridCrud.CurrentRow.Cells[column.Index].Value;

                    textBox.Text = value == null || value == DBNull.Value
                        ? ""
                        : value.ToString();
                }
            }
        };

        var holder = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(5)
        };

        holder.Controls.Add(gridCrud);
        gridCrud.Dock = DockStyle.Fill;

        // Добавляем элементы
        content.Controls.Add(holder);
        content.Controls.Add(crudBtns);
        content.Controls.Add(searchPanel);
        content.Controls.Add(panel);
        content.Controls.Add(headerPanel);

        // Открываем первую таблицу
        if (cmbCrud.Items.Count > 0)
            ShowCrudTable(cmbCrud.Text);
    }



    void ShowCrudTable(string table)
    {
        crudBtns.Controls.Clear();

        var cols = Database.GetColumns(table);
        string pk = cols[0].Name;

        crudBtns.SuspendLayout();

        var layout = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(10),
            Margin = new Padding(0)
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));

        int index = 0;

        foreach (var c in cols)
        {
            var field = new FlowLayoutPanel
            {
                Width = 250,
                Height = 48,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Margin = new Padding(5)
            };

            var lbl = Style.MkLabel(c.Name);
            lbl.AutoSize = true;

            var tb = Style.MkTextBox(220);
            tb.Name = "col_" + c.Name;

            if (c.Name == pk)
            {
                lbl.Text += " (ID)";
                tb.PlaceholderText = "Пусто при добавлении";
            }

            field.Controls.Add(lbl);
            field.Controls.Add(tb);

            int row = index / 2;
            int col = index % 2;

            while (layout.RowCount <= row)
            {
                layout.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));
                layout.RowCount++;
            }

            layout.Controls.Add(field, col, row);
            index++;
        }

        // Панель с кнопками
        var buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Padding = new Padding(5)
        };

        if (perms["insert"])
        {
            buttons.Controls.Add(
                Style.MkButton("Добавить",
                    (s, e) => CrudOp("insert", table, pk), 120));
        }

        if (perms["update"])
        {
            buttons.Controls.Add(
                Style.MkButton("Изменить",
                    (s, e) => CrudOp("update", table, pk), 120));
        }

        if (perms["delete"])
        {
            buttons.Controls.Add(
                Style.MkButton("Удалить",
                    (s, e) => CrudOp("delete", table, pk), 120));
        }

        if (!perms["insert"] &&
            !perms["update"] &&
            !perms["delete"])
        {
            buttons.Controls.Add(
                Style.MkLabel("Только просмотр"));
        }

        // Очистка формы без повторного заполнения из выбранной строки
        var btnClear = Style.MkButton("Очистить", (s, e) =>
        {
            crudIgnoreSelection = true;
            try
            {
                gridCrud.ClearSelection();
                gridCrud.CurrentCell = null;
                ClearCrudFields(crudBtns);
            }
            finally
            {
                crudIgnoreSelection = false;
            }
        }, 110);

        // Кнопка должна быть в одном ряду с остальными действиями
        buttons.Controls.Add(btnClear);

        int buttonRow = (index + 1) / 2;

        layout.RowCount = buttonRow + 1;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        layout.Controls.Add(buttons, 0, buttonRow);
        layout.SetColumnSpan(buttons, 2);

        // Добавляем новую форму
        crudBtns.Controls.Add(layout);

        crudBtns.Height = Math.Min(280, Math.Max(125, layout.PreferredSize.Height + 16));
        crudBtns.ResumeLayout(true);

        // Обновляем таблицу
        crudSearchData = Database.SelectRows(table);
        ApplyCrudSearch();
    }


    void ApplyCrudSearch()
    {
        if (crudSearchData == null) return;

        string query = txtCrudSearch.Text.Trim();
        var filtered = crudSearchData.Clone();

        foreach (DataRow row in crudSearchData.Rows)
        {
            if (query.Length == 0 || row.ItemArray.Any(value =>
                value != null && value != DBNull.Value &&
                (value.ToString() ?? "").Contains(query, StringComparison.OrdinalIgnoreCase)))
            {
                filtered.ImportRow(row);
            }
        }

        crudIgnoreSelection = true;
        try
        {
            Style.FillGrid(gridCrud, filtered);
            gridCrud.ClearSelection();
            gridCrud.CurrentCell = null;
            ClearCrudFields(crudBtns);
            lblCrudCount.Text = $"Записей: {filtered.Rows.Count} из {crudSearchData.Rows.Count}";
        }
        finally
        {
            crudIgnoreSelection = false;
        }
    }

    void CrudOp(string op, string table, string pk)
    {
        var values = new Dictionary<string, object>();

        // Ищем поля ввода во всех вложенных панелях
        void FindTextBoxes(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox tb &&
                    tb.Name.StartsWith("col_") &&
                    !string.IsNullOrWhiteSpace(tb.Text))
                {
                    values[tb.Name[4..]] = tb.Text.Trim();
                }

                // Проверяем вложенные элементы
                if (c.HasChildren)
                    FindTextBoxes(c);
            }
        }

        FindTextBoxes(crudBtns);

        if (values.Count == 0)
        {
            MessageBox.Show("Заполните хотя бы одно поле");
            return;
        }

        try
        {
            if (op == "insert")
            {
                // ID создаётся автоматически
                values.Remove(pk);

                if (values.Count == 0)
                {
                    MessageBox.Show("Заполните данные записи");
                    return;
                }

                Database.InsertRow(table, values);
            }
            else if (op == "update" && values.ContainsKey(pk))
            {
                Database.UpdateRow(table, pk, values[pk], values);
            }
            else if (op == "delete" && values.ContainsKey(pk))
            {
                Database.DeleteRow(table, pk, values[pk]);
            }
            else
            {
                MessageBox.Show(
                    "Для изменения или удаления укажите ID записи");
                return;
            }

            Database.LogAction(user.Login, op, table);

            // Обновляем таблицу после операции
            ShowCrudTable(table);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }


    // пункт 7: система тестирования
    void PageTest()
    {
        if (!RequirePermission("run_tests"))
            return;
        Clear();

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(20),
            BackColor = Style.Bg
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        content.Controls.Add(layout);

        // Заголовок страницы
        var headerPanel = new Panel
        {
            Dock = DockStyle.Fill
        };

        var header = new Label
        {
            Text = "Система тестирования БД",
            Font = new Font("Segoe UI", 21, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(5, 0)
        };

        var subtitle = new Label
        {
            Text = "Проверка работоспособности системы и корректности данных",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(100, 116, 139),
            AutoSize = true,
            Location = new Point(7, 40)
        };

        headerPanel.Controls.AddRange(new Control[]
        {
        header, subtitle
        });

        layout.Controls.Add(headerPanel, 0, 0);

        // Карточки статистики
        var stats = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1
        };

        for (int i = 0; i < 3; i++)
            stats.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33f));

        Label totalValue;
        Label successValue;
        Label errorValue;

        Panel MakeCard(string title, Color color, out Label value)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 8, 12)
            };

            var line = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = color
            };

            var caption = new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            value = new Label
            {
                Text = "0",
                ForeColor = color,
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 38)
            };

            card.Controls.AddRange(new Control[]
            {
            line, caption, value
            });

            return card;
        }

        stats.Controls.Add(
            MakeCard("Всего тестов",
                Color.FromArgb(37, 99, 235), out totalValue), 0, 0);

        stats.Controls.Add(
            MakeCard("Пройдено",
                Color.FromArgb(22, 163, 74), out successValue), 1, 0);

        stats.Controls.Add(
            MakeCard("Ошибок",
                Color.FromArgb(220, 38, 38), out errorValue), 2, 0);

        layout.Controls.Add(stats, 0, 1);

        // Панель доступных тестов
        var testsPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 0, 12)
        };

        var testsTitle = new Label
        {
            Text = "Доступные тесты",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(15, 12)
        };

        testsPanel.Controls.Add(testsTitle);

        // Результаты тестирования
        var resultsPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(15),
            Margin = new Padding(0)
        };

        var resultsTitle = new Label
        {
            Text = "Результаты тестирования",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Style.Fg,
            Dock = DockStyle.Top,
            Height = 35
        };

        gridTest = Style.MkGrid();
        gridTest.Dock = DockStyle.Fill;
        gridTest.ReadOnly = true;
        gridTest.AllowUserToAddRows = false;
        gridTest.RowHeadersVisible = false;
        gridTest.AutoGenerateColumns = true;
        gridTest.BindingContext = new BindingContext();

        resultsPanel.Controls.Add(gridTest);
        resultsPanel.Controls.Add(resultsTitle);

        // Выполнение проверок
        void ExecuteTests(bool startup, bool validation)
        {
            var results = new List<(string, string)>();

            try
            {
                if (startup)
                    results.AddRange(Database.HealthCheck());

                if (validation)
                    results.AddRange(Database.ValidateData());
            }
            catch (Exception ex)
            {
                results.Add(("FAIL", ex.Message));
            }

            int success = results.Count(r => r.Item1 == "OK");
            int errors = results.Count - success;

            totalValue.Text = results.Count.ToString();
            successValue.Text = success.ToString();
            errorValue.Text = errors.ToString();

            var dt = new DataTable();

            dt.Columns.Add("Статус");
            dt.Columns.Add("Описание");

            foreach (var result in results)
            {
                dt.Rows.Add(
                    result.Item1 == "OK"
                        ? "ПРОЙДЕНО"
                        : "ОШИБКА",
                    result.Item2
                );
            }

            Style.FillGrid(gridTest, dt);

            if (gridTest.Columns.Count >= 2)
            {
                gridTest.Columns[0].FillWeight = 30;
                gridTest.Columns[1].FillWeight = 70;
            }
        }

        // Первый тест
        var test1 = new Label
        {
            Text = "Проверка запуска системы",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(15, 48)
        };

        var desc1 = new Label
        {
            Text = "Подключение к БД и доступность таблиц",
            ForeColor = Color.FromArgb(100, 116, 139),
            AutoSize = true,
            Location = new Point(15, 73)
        };

        var b1 = Style.MkButton(
            "Запустить",
            (s, e) => ExecuteTests(true, false),
            120
        );

        b1.SetBounds(0, 50, 120, 35);

        // Второй тест
        var test2 = new Label
        {
            Text = "Проверка валидности данных",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(15, 105)
        };

        var desc2 = new Label
        {
            Text = "Поиск нарушений и некорректных данных",
            ForeColor = Color.FromArgb(100, 116, 139),
            AutoSize = true,
            Location = new Point(15, 130)
        };

        var b2 = Style.MkButton(
            "Запустить",
            (s, e) => ExecuteTests(false, true),
            120
        );

        b2.SetBounds(0, 107, 120, 35);

        // Запуск всех тестов
        var all = Style.MkButton(
            "Запустить все тесты",
            (s, e) => ExecuteTests(true, true),
            220
        );

        all.SetBounds(15, 153, 220, 35);
        all.BackColor = Color.FromArgb(21, 128, 93);

        testsPanel.Controls.AddRange(new Control[]
        {
        test1, desc1, b1,
        test2, desc2, b2,
        all
        });

        void PositionButtons()
        {
            b1.Left = testsPanel.ClientSize.Width - 135;
            b2.Left = testsPanel.ClientSize.Width - 135;
        }

        testsPanel.Resize += (s, e) => PositionButtons();

        layout.Controls.Add(testsPanel, 0, 2);
        layout.Controls.Add(resultsPanel, 0, 3);

        PositionButtons();

        // Цвет результатов
        gridTest.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 0)
                return;

            string status = e.Value?.ToString() ?? "";

            if (status == "ПРОЙДЕНО")
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(22, 163, 74);
            }
            else if (status == "ОШИБКА")
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(220, 38, 38);
            }

            e.CellStyle.SelectionForeColor =
                e.CellStyle.ForeColor;
        };

        // Начальное состояние таблицы
        var empty = new DataTable();
        empty.Columns.Add("Статус");
        empty.Columns.Add("Описание");

        Style.FillGrid(gridTest, empty);
    }

    DataGridView? gridTest;

    void RunTest(bool startup)
    {
        var results = startup ? Database.HealthCheck() : Database.ValidateData();
        var dt = new DataTable();
        dt.Columns.Add("Результат"); dt.Columns.Add("Описание");
        foreach (var (s, m) in results) dt.Rows.Add(s == "OK" ? "ПРОЙДЕНО" : "ПРОВАЛ", m);
        Style.FillGrid(gridTest!, dt);
        Database.LogAction(user.Login, startup ? "test_startup" : "test_validate");
    }

    // журнал действий
    void PageAudit()
    {
        if (!RequirePermission("view_audit"))
            return;
        Clear();

        var blue = Color.FromArgb(37, 99, 235);
        var green = Color.FromArgb(21, 128, 61);
        var purple = Color.FromArgb(124, 58, 237);
        var red = Color.FromArgb(220, 38, 38);
        var orange = Color.FromArgb(217, 119, 6);
        var muted = Color.FromArgb(100, 116, 139);

        var source = Database.GetAuditLog();

        // Основной контейнер
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(20),
            BackColor = Style.Bg
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        content.Controls.Add(layout);

        // =========================
        // Заголовок страницы
        // =========================

        var headerPanel = new Panel
        {
            Dock = DockStyle.Fill
        };

        var header = new Label
        {
            Text = "Журнал действий",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(8, 5)
        };

        var subtitle = new Label
        {
            Text = "История операций и активности пользователей",
            Font = new Font("Segoe UI", 10),
            ForeColor = muted,
            AutoSize = true,
            Location = new Point(8, 42)
        };

        var refresh = Style.MkButton(
            "Обновить",
            (s, e) => PageAudit(),
            110
        );

        refresh.Size = new Size(110, 36);
        refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        headerPanel.Controls.AddRange(new Control[]
        {
        header, subtitle, refresh
        });

        void PositionRefresh()
        {
            refresh.Location = new Point(
                headerPanel.ClientSize.Width - refresh.Width - 5,
                10
            );
        }

        headerPanel.Resize += (s, e) => PositionRefresh();
        PositionRefresh();

        layout.Controls.Add(headerPanel, 0, 0);

        // =========================
        // Карточки статистики
        // =========================

        var stats = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0)
        };

        for (int i = 0; i < 3; i++)
        {
            stats.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33f));
        }

        Panel CreateCard(
            string title,
            string value,
            string icon,
            Color color)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(3, 3, 5, 10)
            };

            var accent = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = color
            };

            var name = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10),
                ForeColor = muted,
                AutoSize = true,
                Location = new Point(18, 15)
            };

            var number = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = color,
                AutoSize = true,
                Location = new Point(18, 40)
            };

            var symbol = new Label
            {
                Text = icon,
                Font = new Font("Segoe MDL2 Assets", 23),
                ForeColor = color,
                Size = new Size(40, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            card.Controls.AddRange(new Control[]
            {
            accent, name, number, symbol
            });

            card.Resize += (s, e) =>
            {
                symbol.Location = new Point(
                    card.ClientSize.Width - 50, 35);
            };

            symbol.Location = new Point(
                card.ClientSize.Width - 50, 35);

            return card;
        }

        int total = source.Rows.Count;

        int logins = source.Rows.Cast<DataRow>()
            .Count(r => r["action"].ToString() == "login");

        int usersCount = source.Rows.Cast<DataRow>()
            .Select(r => r["user"].ToString())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct()
            .Count();

        stats.Controls.Add(
            CreateCard("Действия в выборке", total.ToString(),
                "\uE81C", blue), 0, 0);

        stats.Controls.Add(
            CreateCard("Входы в систему", logins.ToString(),
                "\uE8D4", green), 1, 0);

        stats.Controls.Add(
            CreateCard("Активные пользователи", usersCount.ToString(),
                "\uE716", purple), 2, 0);

        layout.Controls.Add(stats, 0, 1);

        // =========================
        // Перевод названий действий
        // =========================

        string ActionName(string action)
        {
            return action switch
            {
                "login" => "Вход в систему",
                "logout" => "Выход из системы",
                "add_user" => "Добавление пользователя",
                "create_table" => "Создание таблицы",
                "insert" => "Добавление записи",
                "update" => "Изменение записи",
                "delete" => "Удаление записи",
                "health_check" => "Диагностика БД",
                "test_startup" => "Проверка запуска",
                "test_validation" => "Валидация данных",
                "view" => "Просмотр данных",
                "login_failed" => "Неудачная попытка входа",
                "account_locked" => "Блокировка аккаунта",
                "password_changed" => "Смена пароля",
                _ => action
            };
        }

        // =========================
        // Панель фильтрации
        // =========================

        var filters = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 0, 12)
        };

        var filterTitle = new Label
        {
            Text = "Фильтрация журнала",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(15, 10)
        };

        var lblUser = new Label
        {
            Text = "Пользователь",
            ForeColor = muted,
            AutoSize = true,
            Location = new Point(15, 42)
        };

        var lblAction = new Label
        {
            Text = "Тип действия",
            ForeColor = muted,
            AutoSize = true,
            Location = new Point(250, 42)
        };

        var cmbUser = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10)
        };

        cmbUser.SetBounds(15, 62, 220, 28);
        cmbUser.Items.Add("Все пользователи");

        foreach (var name in source.Rows.Cast<DataRow>()
            .Select(r => r["user"].ToString() ?? "")
            .Where(x => x != "")
            .Distinct()
            .OrderBy(x => x))
        {
            cmbUser.Items.Add(name);
        }

        cmbUser.SelectedIndex = 0;

        var cmbAction = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10)
        };

        cmbAction.SetBounds(250, 62, 250, 28);
        cmbAction.Items.Add("Все действия");

        var actions = source.Rows.Cast<DataRow>()
            .Select(r => r["action"].ToString() ?? "")
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        foreach (var action in actions)
            cmbAction.Items.Add(ActionName(action));

        cmbAction.SelectedIndex = 0;

        // =========================
        // Таблица журнала
        // =========================

        var history = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(15),
            Margin = new Padding(0)
        };

        var historyHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 40
        };

        var historyTitle = new Label
        {
            Text = "История операций",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Style.Fg,
            AutoSize = true,
            Location = new Point(0, 3)
        };

        var countLabel = new Label
        {
            ForeColor = muted,
            Font = new Font("Segoe UI", 9),
            Dock = DockStyle.Right,
            Width = 180,
            TextAlign = ContentAlignment.MiddleRight
        };

        historyHeader.Controls.AddRange(new Control[]
        {
        historyTitle, countLabel
        });

        var grid = Style.MkGrid();

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.RowHeadersVisible = false;
        grid.AutoGenerateColumns = true;
        grid.BindingContext = new BindingContext();

        grid.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        history.Controls.Add(grid);
        history.Controls.Add(historyHeader);

        layout.Controls.Add(history, 0, 3);

        // =========================
        // Цветовое выделение
        // =========================

        grid.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 1)
                return;

            string value = e.Value?.ToString() ?? "";

            e.CellStyle.ForeColor = value switch
            {
                "Вход в систему" => green,
                "Выход из системы" => muted,
                "Добавление пользователя" => orange,
                "Создание таблицы" => blue,
                "Добавление записи" => green,
                "Изменение записи" => orange,
                "Удаление записи" => red,
                "Диагностика БД" => blue,
                "Проверка запуска" => purple,
                "Валидация данных" => purple,
                "Неудачная попытка входа" => orange,
                "Блокировка аккаунта" => red,
                "Смена пароля" => green,
                _ => Style.Fg
            };

            e.CellStyle.SelectionForeColor =
                e.CellStyle.ForeColor;
        };

        // =========================
        // Применение фильтров
        // =========================

        void ApplyFilters()
        {
            var dt = new DataTable();

            dt.Columns.Add("Пользователь");
            dt.Columns.Add("Действие");
            dt.Columns.Add("Объект");
            dt.Columns.Add("Дата и время");

            foreach (DataRow row in source.Rows)
            {
                string username = row["user"].ToString() ?? "";
                string action = row["action"].ToString() ?? "";
                string target = row["target"].ToString() ?? "";
                string date = row["created_at"].ToString() ?? "";

                if (cmbUser.SelectedIndex > 0 &&
                    username != cmbUser.SelectedItem?.ToString())
                    continue;

                if (cmbAction.SelectedIndex > 0 &&
                    action != actions[cmbAction.SelectedIndex - 1])
                    continue;

                if (DateTime.TryParse(date, out var parsed))
                    date = parsed.ToString("dd.MM.yyyy HH:mm:ss");

                dt.Rows.Add(
                    username,
                    ActionName(action),
                    string.IsNullOrWhiteSpace(target) ? "—" : target,
                    date
                );
            }

            Style.FillGrid(grid, dt);

            countLabel.Text = $"Найдено: {dt.Rows.Count} записей";

            if (grid.Columns.Count >= 4)
            {
                grid.Columns[0].FillWeight = 85;
                grid.Columns[1].FillWeight = 130;
                grid.Columns[2].FillWeight = 85;
                grid.Columns[3].FillWeight = 110;
            }

            grid.ClearSelection();
        }

        var apply = Style.MkButton(
            "Применить фильтры",
            (s, e) => ApplyFilters(),
            180
        );

        apply.SetBounds(15, 98, 180, 30);

        var reset = Style.MkButton(
            "Сбросить",
            (s, e) =>
            {
                cmbUser.SelectedIndex = 0;
                cmbAction.SelectedIndex = 0;
                ApplyFilters();
            },
            110
        );

        reset.SetBounds(205, 98, 110, 30);
        reset.BackColor = Color.FromArgb(226, 232, 240);
        reset.ForeColor = Style.Fg;

        filters.Controls.AddRange(new Control[]
        {
        filterTitle,
        lblUser,
        lblAction,
        cmbUser,
        cmbAction,
        apply,
        reset
        });

        layout.Controls.Add(filters, 0, 2);

        ApplyFilters();
    }
}

static class Program
{
    [STAThread]
    static void Main()
    {
        Database.Init();

        if (Database.GetTables().Contains("games") &&
            Database.GetTables().Contains("genres"))
        {
            Database.FixGamesForeignKey();
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        while (true)
        {
            // Открываем окно авторизации
            using var login = new LoginForm();

            if (login.ShowDialog() != DialogResult.OK || login.User == null)
                break;

            // Открываем главное окно
            using var main = new MainForm(login.User);

            Application.Run(main);

            // Если пользователь просто закрыл окно,
            // завершаем работу программы
            if (!main.LogoutRequested)
                break;
        }
    }
}
