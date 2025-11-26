using System;
using System.Drawing;
using System.Windows.Forms;

namespace ExtrusionResearch
{
    public partial class LoginForm : Form
    {
        public UserRole LoggedInRole { get; private set; } = UserRole.None;
        public string Username { get; private set; } = "";

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Настройка формы
            this.Text = "Авторизация - Исследование экструзии";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            // Создаем элементы управления
            CreateControls();
            
            this.ResumeLayout(false);
        }

        private void CreateControls()
        {
            int yPos = 30;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "АВТОРИЗАЦИЯ В СИСТЕМЕ";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(80, yPos);
            lblTitle.Size = new Size(250, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);
            yPos += 50;

            // Иконка (символическая)
            Panel iconPanel = new Panel();
            iconPanel.BackColor = Color.LightBlue;
            iconPanel.Location = new Point(175, yPos);
            iconPanel.Size = new Size(50, 50);
            iconPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(iconPanel);
            yPos += 70;

            // Поле логина
            Label lblUsername = new Label();
            lblUsername.Text = "Логин:";
            lblUsername.Font = new Font("Arial", 10, FontStyle.Bold);
            lblUsername.Location = new Point(50, yPos);
            lblUsername.Size = new Size(100, 20);
            this.Controls.Add(lblUsername);

            txtUsername = new TextBox();
            txtUsername.Location = new Point(150, yPos);
            txtUsername.Size = new Size(200, 25);
            txtUsername.Font = new Font("Arial", 10);
            txtUsername.Text = "исследователь";
            this.Controls.Add(txtUsername);
            yPos += 35;

            // Поле пароля
            Label lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.Font = new Font("Arial", 10, FontStyle.Bold);
            lblPassword.Location = new Point(50, yPos);
            lblPassword.Size = new Size(100, 20);
            this.Controls.Add(lblPassword);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(150, yPos);
            txtPassword.Size = new Size(200, 25);
            txtPassword.Font = new Font("Arial", 10);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.KeyPress += TxtPassword_KeyPress;
            this.Controls.Add(txtPassword);
            yPos += 50;

            // Кнопка входа
            btnLogin = new Button();
            btnLogin.Text = "ВОЙТИ В СИСТЕМУ";
            btnLogin.Location = new Point(125, yPos);
            btnLogin.Size = new Size(150, 35);
            btnLogin.BackColor = Color.DodgerBlue;
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Arial", 10, FontStyle.Bold);
            btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(btnLogin);
            yPos += 60;

            // Подсказка
            Label lblHint = new Label();
            lblHint.Text = "Доступные пользователи:\n• исследователь / 123\n• администратор / admin";
            lblHint.Location = new Point(50, yPos);
            lblHint.Size = new Size(300, 50);
            lblHint.Font = new Font("Arial", 9);
            lblHint.ForeColor = Color.Gray;
            this.Controls.Add(lblHint);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            Authenticate(txtUsername.Text, txtPassword.Text);
        }

        private void TxtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                Authenticate(txtUsername.Text, txtPassword.Text);
            }
        }

        private void Authenticate(string username, string password)
        {
            string normalizedUsername = username.ToLower().Trim();

            if (normalizedUsername == "исследователь" && password == "123")
            {
                LoggedInRole = UserRole.Researcher;
                Username = "Исследователь";
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else if (normalizedUsername == "администратор" && password == "admin")
            {
                LoggedInRole = UserRole.Administrator;
                Username = "Администратор";
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!\n\nПроверьте учетные данные и попробуйте снова.", 
                              "Ошибка авторизации", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.SelectAll();
                txtPassword.Focus();
            }
        }
    }
}