using System;
using System.Windows.Forms;

namespace ExtrusionResearch
{
    internal static class Program
    {
        public static UserRole CurrentUserRole { get; private set; }
        public static string CurrentUsername { get; private set; }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Показываем форму авторизации
            using (LoginForm loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Сохраняем данные пользователя
                    CurrentUserRole = loginForm.LoggedInRole;
                    CurrentUsername = loginForm.Username;

                    // Запускаем главную форму
                    Application.Run(new MainForm());
                }
            }
        }
    }

    public enum UserRole
    {
        None = 0,
        Researcher = 1,
        Administrator = 2
    }
}