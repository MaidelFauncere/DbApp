
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DbApp;

class ChangePasswordForm : Form
{
    readonly DbUser user;

    readonly TextBox txtCurrent = Style.MkTextBox();
    readonly TextBox txtNew = Style.MkTextBox();
    readonly TextBox txtConfirm = Style.MkTextBox();

    readonly Label errorLabel = new();
    readonly Label strengthLabel = new();

    readonly Panel[] strengthBars = new Panel[4];

    public ChangePasswordForm(DbUser u)
    {
        user = u;

        Text = "DbApp — Смена пароля";
        ClientSize = new Size(480, 550);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Style.Bg;

        // Заголовок
        var icon = new Label
        {
            Text = "\uE72E",
            Font = new Font("Segoe MDL2 Assets", 26),
            ForeColor = Style.Btn,
            Location = new Point(28, 24),
            Size = new Size(48, 48)
        };

        var heading = new Label
        {
            Text = "Смена пароля",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Style.Fg,
            Location = new Point(82, 22),
            AutoSize = true
        };

        var subtitle = new Label
        {
            Text = $"Аккаунт: {user.Login}",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(85, 65),
            AutoSize = true
        };

        // Текущий пароль
        var lblCurrent = Style.MkLabel("Текущий пароль");
        lblCurrent.SetBounds(30, 110, 420, 22);

        txtCurrent.SetBounds(30, 140, 420, 32);
        txtCurrent.PlaceholderText = "Введите текущий пароль";
        txtCurrent.UseSystemPasswordChar = true;
        txtCurrent.Font = new Font("Segoe UI", 12);
        txtCurrent.TabIndex = 0;

        // Новый пароль
        var lblNew = Style.MkLabel("Новый пароль");
        lblNew.SetBounds(30, 190, 420, 22);

        txtNew.SetBounds(30, 220, 420, 32);
        txtNew.PlaceholderText = "Минимум 8 символов";
        txtNew.UseSystemPasswordChar = true;
        txtNew.Font = new Font("Segoe UI", 12);
        txtNew.TabIndex = 1;

        // Индикатор надёжности
        for (int i = 0; i < 4; i++)
        {
            strengthBars[i] = new Panel
            {
                Location = new Point(30 + i * 106, 264),
                Size = new Size(102, 6),
                BackColor = Color.FromArgb(203, 213, 225)
            };

            Controls.Add(strengthBars[i]);
        }

        strengthLabel.SetBounds(30, 276, 420, 22);
        strengthLabel.Font = new Font("Segoe UI", 9);
        strengthLabel.ForeColor =
            Color.FromArgb(100, 116, 139);

        strengthLabel.Text = "Введите новый пароль";

        txtNew.TextChanged += (s, e) =>
        {
            UpdateStrength();
            errorLabel.Visible = false;
        };

        // Подтверждение пароля
        var lblConfirm =
            Style.MkLabel("Подтверждение пароля");

        lblConfirm.SetBounds(30, 315, 420, 22);

        txtConfirm.SetBounds(30, 345, 420, 32);
        txtConfirm.PlaceholderText = "Повторите новый пароль";
        txtConfirm.UseSystemPasswordChar = true;
        txtConfirm.Font = new Font("Segoe UI", 12);
        txtConfirm.TabIndex = 2;

        // Показать пароли
        var showPasswords = new CheckBox
        {
            Text = "Показать пароли",
            Font = new Font("Segoe UI", 10),
            ForeColor = Style.Fg,
            Location = new Point(30, 390),
            AutoSize = true,
            Cursor = Cursors.Hand,
            TabIndex = 3
        };

        showPasswords.CheckedChanged += (s, e) =>
        {
            bool hide = !showPasswords.Checked;

            txtCurrent.UseSystemPasswordChar = hide;
            txtNew.UseSystemPasswordChar = hide;
            txtConfirm.UseSystemPasswordChar = hide;
        };

        // Сообщение об ошибке
        errorLabel.SetBounds(30, 420, 420, 48);
        errorLabel.Font = new Font("Segoe UI", 10);
        errorLabel.ForeColor = Color.FromArgb(185, 28, 28);
        errorLabel.Visible = false;

        txtCurrent.TextChanged += (s, e) =>
            errorLabel.Visible = false;

        txtConfirm.TextChanged += (s, e) =>
            errorLabel.Visible = false;

        // Кнопка отмены
        var cancel = Style.MkButton(
            "Отмена",
            (s, e) => Close(),
            130
        );

        cancel.SetBounds(30, 485, 130, 42);
        cancel.BackColor = Color.FromArgb(226, 232, 240);
        cancel.ForeColor = Style.Fg;
        cancel.DialogResult = DialogResult.Cancel;

        // Кнопка сохранения
        var save = Style.MkButton(
            "Сохранить пароль",
            (s, e) => SavePassword(),
            275
        );

        save.SetBounds(175, 485, 275, 42);
        save.BackColor = Style.Btn;
        save.ForeColor = Color.White;
        save.Font = new Font(
            "Segoe UI", 11, FontStyle.Bold
        );

        Controls.AddRange(new Control[]
        {
            icon,
            heading,
            subtitle,
            lblCurrent,
            txtCurrent,
            lblNew,
            txtNew,
            strengthLabel,
            lblConfirm,
            txtConfirm,
            showPasswords,
            errorLabel,
            cancel,
            save
        });

        AcceptButton = save;
        CancelButton = cancel;

        Shown += (s, e) => txtCurrent.Focus();
    }

    // Индикатор надёжности пароля
    void UpdateStrength()
    {
        string password = txtNew.Text;

        int score = 0;

        if (password.Length >= 8)
            score++;

        if (password.Length >= 12)
            score++;

        if (password.Any(char.IsUpper) &&
            password.Any(char.IsLower))
            score++;

        if (password.Any(char.IsDigit) &&
            password.Any(c => !char.IsLetterOrDigit(c)))
            score++;

        if (password.Length < 8)
            score = password.Length > 0 ? 1 : 0;

        Color color = score switch
        {
            1 => Color.FromArgb(220, 38, 38),
            2 => Color.FromArgb(234, 88, 12),
            3 => Color.FromArgb(202, 138, 4),
            4 => Color.FromArgb(22, 163, 74),
            _ => Color.FromArgb(203, 213, 225)
        };

        for (int i = 0; i < 4; i++)
        {
            strengthBars[i].BackColor = i < score
                ? color
                : Color.FromArgb(203, 213, 225);
        }

        strengthLabel.ForeColor = color;

        strengthLabel.Text = score switch
        {
            1 => "Слабый пароль",
            2 => "Средний пароль",
            3 => "Хороший пароль",
            4 => "Высокая оценка сложности",
            _ => "Введите новый пароль"
        };
    }

    // Сохранение нового пароля
    void SavePassword()
    {
        errorLabel.Visible = false;

        if (string.IsNullOrEmpty(txtCurrent.Text))
        {
            ShowError("Введите текущий пароль.");
            return;
        }

        if (txtNew.Text.Length < 8)
        {
            ShowError("Минимальная длина пароля — 8 символов.");
            return;
        }

        if (txtNew.Text != txtConfirm.Text)
        {
            ShowError("Новые пароли не совпадают.");
            return;
        }

        try
        {
            bool changed = Database.ChangePassword(
                user.Id,
                txtCurrent.Text,
                txtNew.Text,
                out string error
            );

            if (!changed)
            {
                ShowError(error);
                return;
            }
        }
        catch (Exception)
        {
            ShowError("Не удалось изменить пароль.");
            return;
        }

        try
        {
            Database.LogAction(
                user.Login,
                "password_changed"
            );
        }
        catch (Exception)
        {
            MessageBox.Show(
                this,
                "Пароль изменён, но событие не записано в журнал.",
                "Предупреждение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        MessageBox.Show(
            this,
            "Пароль успешно изменён!",
            "Безопасность",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );

        DialogResult = DialogResult.OK;
        Close();
    }

    void ShowError(string message)
    {
        errorLabel.Text = message;
        errorLabel.Visible = true;
    }
}
