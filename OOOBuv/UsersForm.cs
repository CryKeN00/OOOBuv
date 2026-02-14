using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OOOBuv;
using OOOBuv.Models;

namespace OOOBuv
{
    public partial class UsersForm : Form
    {
        private List<User> users = new List<User>();
        private DataTable usersTable;
        private bool isAdmin => LoginForm.CurrentUser?.Role == "Администратор";

        public UsersForm()
        {
            InitializeComponent();
            ConfigureAccess();
            LoadUsers();
            SetupDataGridView();
        }

        private void ConfigureAccess()
        {
            if (!isAdmin)
            {
                panelActions.Visible = false;
            }
        }

        private void SetupDataGridView()
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();

            // Колонка с ФИО
            DataGridViewTextBoxColumn colFullName = new DataGridViewTextBoxColumn
            {
                HeaderText = "ФИО",
                DataPropertyName = "FullName",
                Width = 250,
                Name = "colFullName",
                ReadOnly = true
            };
            dgvUsers.Columns.Add(colFullName);

            // Колонка с ролью
            DataGridViewTextBoxColumn colRole = new DataGridViewTextBoxColumn
            {
                HeaderText = "Роль",
                DataPropertyName = "Role",
                Width = 150,
                Name = "colRole",
                ReadOnly = true
            };
            dgvUsers.Columns.Add(colRole);

            // Колонка с логином
            DataGridViewTextBoxColumn colLogin = new DataGridViewTextBoxColumn
            {
                HeaderText = "Логин",
                DataPropertyName = "Login",
                Width = 200,
                Name = "colLogin",
                ReadOnly = true
            };
            dgvUsers.Columns.Add(colLogin);

            // Колонка с паролем
            DataGridViewTextBoxColumn colPassword = new DataGridViewTextBoxColumn
            {
                HeaderText = "Пароль",
                DataPropertyName = "Password",
                Width = 100,
                Name = "colPassword",
                ReadOnly = true
            };
            dgvUsers.Columns.Add(colPassword);

            // Настройка внешнего вида
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvUsers.ColumnHeadersHeight = 40;
            dgvUsers.RowTemplate.Height = 35;
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 241);
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (isAdmin)
            {
                dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;
            }

            dgvUsers.DataBindingComplete += DgvUsers_DataBindingComplete;
        }

        private void DgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Форматируем строки в зависимости от роли
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                if (row.Cells["colRole"].Value != null)
                {
                    string role = row.Cells["colRole"].Value.ToString();
                    if (role == "Администратор")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        row.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    }
                    else if (role == "Менеджер")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(200, 230, 255);
                        row.DefaultCellStyle.ForeColor = Color.DarkBlue;
                    }
                    else if (role == "Авторизированный клиент")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                        row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                    }
                }
            }
        }

        private void DgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (isAdmin)
            {
                btnEdit.Enabled = dgvUsers.SelectedRows.Count > 0;

                // Нельзя удалить самого себя
                if (dgvUsers.SelectedRows.Count > 0)
                {
                    string login = dgvUsers.SelectedRows[0].Cells["colLogin"].Value?.ToString();
                    btnDelete.Enabled = isAdmin && login != LoginForm.CurrentUser?.Login;
                }
                else
                {
                    btnDelete.Enabled = false;
                }
            }
        }

        private void LoadUsers()
        {
            users.Clear();

            // Создаем DataTable с правильными именами колонок
            usersTable = new DataTable();
            usersTable.Columns.Add("FullName", typeof(string));
            usersTable.Columns.Add("Role", typeof(string));
            usersTable.Columns.Add("Login", typeof(string));
            usersTable.Columns.Add("Password", typeof(string));

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Users ORDER BY Role, FullName";
                using (var command = new SQLiteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var user = new User
                            {
                                Id = reader.GetInt32(0),
                                Role = reader.GetString(1),
                                FullName = reader.GetString(2),
                                Login = reader.GetString(3),
                                Password = reader.GetString(4)
                            };
                            users.Add(user);

                            DataRow row = usersTable.NewRow();
                            row["FullName"] = user.FullName;
                            row["Role"] = user.Role;
                            row["Login"] = user.Login;
                            row["Password"] = user.Password;

                            usersTable.Rows.Add(row);
                        }
                    }
                }
            }

            dgvUsers.DataSource = usersTable;
            UpdateStatusBar();
            UpdateRoleFilter();
        }

        private void UpdateStatusBar()
        {
            int total = users.Count;
            int admins = users.Count(u => u.Role == "Администратор");
            int managers = users.Count(u => u.Role == "Менеджер");
            int clients = users.Count(u => u.Role == "Авторизированный клиент");

            lblStatus.Text = $"Всего: {total} | Админы: {admins} | Менеджеры: {managers} | Клиенты: {clients}";
        }

        private void UpdateRoleFilter()
        {
            string currentSelection = cmbRoleFilter.SelectedItem?.ToString();

            cmbRoleFilter.Items.Clear();
            cmbRoleFilter.Items.Add("Все");

            var roles = users.Select(u => u.Role).Distinct().OrderBy(r => r).ToList();
            foreach (var role in roles)
            {
                cmbRoleFilter.Items.Add(role);
            }

            if (!string.IsNullOrEmpty(currentSelection) && cmbRoleFilter.Items.Contains(currentSelection))
            {
                cmbRoleFilter.SelectedItem = currentSelection;
            }
            else
            {
                cmbRoleFilter.SelectedIndex = 0;
            }
        }

        private void FilterUsers()
        {
            if (usersTable == null) return;

            string filter = "";

            // Поиск по тексту
            string search = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                filter = $"FullName LIKE '%{search}%' OR Login LIKE '%{search}%'";
            }

            // Фильтр по роли
            if (cmbRoleFilter.SelectedItem != null && cmbRoleFilter.SelectedItem.ToString() != "Все")
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"Role = '{cmbRoleFilter.SelectedItem}'";
            }

            try
            {
                usersTable.DefaultView.RowFilter = filter;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка фильтрации: {ex.Message}");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterUsers();
        }

        private void cmbRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterUsers();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new UserEditForm(null))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                    MessageBox.Show("Пользователь успешно добавлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                string login = dgvUsers.SelectedRows[0].Cells["colLogin"].Value?.ToString();
                if (!string.IsNullOrEmpty(login))
                {
                    var user = users.FirstOrDefault(u => u.Login == login);
                    if (user != null)
                    {
                        using (var form = new UserEditForm(user))
                        {
                            if (form.ShowDialog() == DialogResult.OK)
                            {
                                LoadUsers();
                                MessageBox.Show("Пользователь успешно обновлен!", "Успех",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0 && isAdmin)
            {
                string login = dgvUsers.SelectedRows[0].Cells["colLogin"].Value?.ToString();

                // Проверяем, не пытается ли пользователь удалить самого себя
                if (login == LoginForm.CurrentUser?.Login)
                {
                    MessageBox.Show("Вы не можете удалить самого себя!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var user = users.FirstOrDefault(u => u.Login == login);
                if (user != null)
                {
                    var result = MessageBox.Show($"Удалить пользователя {user.FullName}?",
                        "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        DeleteUser(user);
                    }
                }
            }
        }

        private void DeleteUser(User user)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // Проверяем, есть ли у пользователя заказы
                    string checkOrders = "SELECT COUNT(*) FROM Orders WHERE ClientFullName = @name";
                    using (var cmd = new SQLiteCommand(checkOrders, connection))
                    {
                        cmd.Parameters.AddWithValue("@name", user.FullName);
                        int orderCount = Convert.ToInt32(cmd.ExecuteScalar());
                        if (orderCount > 0)
                        {
                            MessageBox.Show("Невозможно удалить пользователя, у него есть заказы!",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string query = "DELETE FROM Users WHERE Id = @id";
                    using (var cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", user.Id);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadUsers();
                MessageBox.Show("Пользователь успешно удален!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
            txtSearch.Clear();
            cmbRoleFilter.SelectedIndex = 0;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbRoleFilter.SelectedIndex = 0;
        }
    }
}