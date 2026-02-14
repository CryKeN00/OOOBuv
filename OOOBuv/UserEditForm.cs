using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using OOOBuv.Models;

namespace OOOBuv
{
    public partial class UserEditForm : Form
    {
        private User user;

        public UserEditForm(User user = null)
        {
            InitializeComponent();
            this.user = user;

            if (user != null)
            {
                this.Text = "Редактирование пользователя";
                LoadUserData();
            }
            else
            {
                this.Text = "Добавление пользователя";
                GeneratePassword();
            }
        }

        private void LoadUserData()
        {
            txtFullName.Text = user.FullName;
            txtLogin.Text = user.Login;
            txtPassword.Text = user.Password;
            cmbRole.SelectedItem = user.Role;
        }

        private void GeneratePassword()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random random = new Random();
            char[] password = new char[6];
            for (int i = 0; i < 6; i++)
            {
                password[i] = chars[random.Next(chars.Length)];
            }
            txtPassword.Text = new string(password);
        }

        private void btnGeneratePassword_Click(object sender, EventArgs e)
        {
            GeneratePassword();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    if (user == null)
                    {
                        string checkQuery = "SELECT COUNT(*) FROM Users WHERE Login = @login";
                        using (var checkCmd = new SQLiteCommand(checkQuery, connection))
                        {
                            checkCmd.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (count > 0)
                            {
                                MessageBox.Show("Логин уже существует", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        string query = @"INSERT INTO Users (Role, FullName, Login, Password) 
                            VALUES (@role, @fullName, @login, @password)";

                        using (var cmd = new SQLiteCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@fullName", txtFullName.Text.Trim());
                            cmd.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
                            cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string checkQuery = "SELECT COUNT(*) FROM Users WHERE Login = @login AND Id != @id";
                        using (var checkCmd = new SQLiteCommand(checkQuery, connection))
                        {
                            checkCmd.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
                            checkCmd.Parameters.AddWithValue("@id", user.Id);
                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (count > 0)
                            {
                                MessageBox.Show("Логин уже существует", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        string query = @"UPDATE Users SET 
                            Role = @role,
                            FullName = @fullName,
                            Login = @login,
                            Password = @password
                            WHERE Id = @id";

                        using (var cmd = new SQLiteCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@id", user.Id);
                            cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@fullName", txtFullName.Text.Trim());
                            cmd.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
                            cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}