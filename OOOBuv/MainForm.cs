using System;
using System.Drawing;
using System.Windows.Forms;
using OOOBuv;
using OOOBuv.Models;

namespace OOOBuv
{
    public partial class MainForm : Form
    {
        private Form currentForm;
        private bool isAdmin, isManager, isClient;

        public MainForm()
        {
            InitializeComponent();
            ConfigureUI();
            LoadUserInfo();

            // По умолчанию открываем товары
            OpenForm(new ProductsForm());
        }

        private void ConfigureUI()
        {
            isAdmin = LoginForm.CurrentUser?.Role == "Администратор";
            isManager = isAdmin || LoginForm.CurrentUser?.Role == "Менеджер";
            isClient = LoginForm.CurrentUser?.Role == "Авторизированный клиент";

            // Настраиваем видимость пунктов меню
            btnOrders.Visible = isManager;
            btnUsers.Visible = isAdmin;
            btnMyOrders.Visible = isClient; // Только для клиентов
        }

        private void LoadUserInfo()
        {
            if (LoginForm.CurrentUser != null)
            {
                lblUser.Text = LoginForm.CurrentUser.FullName;
                lblRole.Text = LoginForm.CurrentUser.Role;
            }
            else
            {
                lblUser.Text = "Гость";
                lblRole.Text = "Неавторизованный";
                btnMyOrders.Visible = false; // Гости не видят мои заказы
            }
        }

        private void OpenForm(Form form)
        {
            if (currentForm != null)
                currentForm.Close();

            currentForm = form;
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContent.Controls.Add(form);
            form.Show();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            OpenForm(new ProductsForm());
            lblTitle.Text = "Каталог товаров";
        }

        private void btnMyOrders_Click(object sender, EventArgs e)
        {
            OpenForm(new MyOrdersForm());
            lblTitle.Text = "Мои заказы";
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            OpenForm(new OrdersForm());
            lblTitle.Text = "Управление заказами";
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            OpenForm(new UsersForm());
            lblTitle.Text = "Управление пользователями";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Выйти из приложения?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm.CurrentUser = null;
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}