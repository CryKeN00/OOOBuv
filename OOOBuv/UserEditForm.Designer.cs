namespace OOOBuv
{
    partial class UserEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtFullName;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private Button btnGeneratePassword;
        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtFullName = new TextBox();
            this.txtLogin = new TextBox();
            this.txtPassword = new TextBox();
            this.cmbRole = new ComboBox();
            this.btnGeneratePassword = new Button();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // УВЕЛИЧИВАЕМ РАЗМЕР ОКНА
            this.ClientSize = new Size(600, 450);
            this.MinimumSize = new Size(600, 450);
            this.Text = "Редактирование пользователя";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9F);

            int leftCol = 20;
            int labelWidth = 100;
            int controlWidth = 350; // УВЕЛИЧИВАЕМ
            int rowHeight = 40; // УВЕЛИЧИВАЕМ
            int currentRow = 20;

            // ФИО
            Label lblFullName = new Label();
            lblFullName.Text = "ФИО:";
            lblFullName.Location = new Point(leftCol, currentRow);
            lblFullName.Size = new Size(labelWidth, 25);

            this.txtFullName.Location = new Point(leftCol + labelWidth, currentRow);
            this.txtFullName.Size = new Size(controlWidth, 27);

            currentRow = currentRow + rowHeight;

            // Логин
            Label lblLogin = new Label();
            lblLogin.Text = "Логин:";
            lblLogin.Location = new Point(leftCol, currentRow);
            lblLogin.Size = new Size(labelWidth, 25);

            this.txtLogin.Location = new Point(leftCol + labelWidth, currentRow);
            this.txtLogin.Size = new Size(controlWidth, 27);

            currentRow = currentRow + rowHeight;

            // Пароль
            Label lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.Location = new Point(leftCol, currentRow);
            lblPassword.Size = new Size(labelWidth, 25);

            this.txtPassword.Location = new Point(leftCol + labelWidth, currentRow);
            this.txtPassword.Size = new Size(controlWidth, 27);

            currentRow = currentRow + rowHeight;

            // Кнопка генерации
            this.btnGeneratePassword.Text = "Сгенерировать пароль";
            this.btnGeneratePassword.Location = new Point(leftCol + labelWidth, currentRow);
            this.btnGeneratePassword.Size = new Size(controlWidth, 35); // УВЕЛИЧИВАЕМ

            currentRow = currentRow + rowHeight;

            // Роль
            Label lblRole = new Label();
            lblRole.Text = "Роль:";
            lblRole.Location = new Point(leftCol, currentRow);
            lblRole.Size = new Size(labelWidth, 25);

            this.cmbRole.Items.AddRange(new object[] { "Администратор", "Менеджер", "Авторизированный клиент" });
            this.cmbRole.Location = new Point(leftCol + labelWidth, currentRow);
            this.cmbRole.Size = new Size(controlWidth, 28);
            this.cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;

            currentRow = currentRow + (rowHeight * 2);

            // Кнопки - УВЕЛИЧИВАЕМ И СМЕЩАЕМ
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new Point(leftCol + 100, currentRow);
            this.btnSave.Size = new Size(160, 45); // УВЕЛИЧИВАЕМ
            this.btnSave.BackColor = Color.FromArgb(46, 204, 113);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new Point(leftCol + 280, currentRow);
            this.btnCancel.Size = new Size(160, 45); // УВЕЛИЧИВАЕМ
            this.btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            this.Controls.Add(lblFullName);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(lblLogin);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnGeneratePassword);
            this.Controls.Add(lblRole);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}