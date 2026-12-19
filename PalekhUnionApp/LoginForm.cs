using System;
using System.Drawing;
using System.Windows.Forms;

namespace PalekhUnionApp
{
    public class LoginForm : Form
    {
        private readonly DataBase _db = new DataBase();
        private TextBox txtLogin;
        private Button btnLogin;

        public LoginForm()
        {
            Text = "Авторизация — Палехский Союз Художников";
            Size = new Size(420, 240);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Font = new Font("Calibri", 11);
            BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "Палехское отделение ВТОО\n«Союз художников России»",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Calibri", 13, FontStyle.Bold),
                Bounds = new Rectangle(20, 20, 365, 50)
            };

            var lblPrompt = new Label
            {
                Text = "Введите логин:",
                Bounds = new Rectangle(60, 82, 300, 22)
            };

            txtLogin = new TextBox
            {
                Bounds = new Rectangle(60, 108, 285, 28),
                Text = "admin1"
            };

            btnLogin = new Button
            {
                Text = "Войти",
                Bounds = new Rectangle(135, 148, 135, 34),
                BackColor = Color.FromArgb(62, 125, 88),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += BtnLogin_Click;
            AcceptButton = btnLogin;

            Controls.AddRange(new Control[] { lblTitle, lblPrompt, txtLogin, btnLogin });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Пожалуйста, введите логин!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var user = _db.Authenticate(login);
                if (user != null)
                {
                    var main = new MainForm(user, this);
                    main.Show();
                    Hide();
                }
                else
                {
                    MessageBox.Show("Пользователь с таким логином не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLogin.Clear();
                    txtLogin.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
