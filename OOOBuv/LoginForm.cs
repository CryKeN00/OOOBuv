using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using OOOBuv.Models;

namespace OOOBuv
{
    public partial class LoginForm : Form
    {
        private static User _currentUser;

        public static User CurrentUser
        {
            get { return _currentUser; }
            set { _currentUser = value; }
        }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Введите логин и пароль", "Ошибка", MessageType.Warning);
                return;
            }

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Users WHERE Login = @login AND Password = @password";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@password", password);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            CurrentUser = new User
                            {
                                Id = reader.GetInt32(0),
                                Role = reader.GetString(1),
                                FullName = reader.GetString(2),
                                Login = reader.GetString(3),
                                Password = reader.GetString(4)
                            };

                            MainForm mainForm = new MainForm();
                            mainForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            ShowMessage("Неверный логин или пароль", "Ошибка", MessageType.Error);
                        }
                    }
                }
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            CurrentUser = null;
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ShowMessage(string text, string title, MessageType type)
        {
            using (var msgForm = new CustomMessageBox(text, title, type))
            {
                msgForm.ShowDialog();
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }

    public enum MessageType { Info, Warning, Error }
}