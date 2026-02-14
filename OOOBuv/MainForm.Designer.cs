namespace OOOBuv
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelMenu;
        private Panel panelHeader;
        private Panel panelContent;
        private Panel panelUser;
        private Button btnProducts;
        private Button btnMyOrders;     
        private Button btnOrders;
        private Button btnUsers;
        private Button btnExit;
        private Button btnLogout;
        private Label lblTitle;
        private Label lblUser;
        private Label lblRole;
        private PictureBox pictureBoxAvatar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelMenu = new Panel();
            panelUser = new Panel();
            pictureBoxAvatar = new PictureBox();
            lblUser = new Label();
            lblRole = new Label();
            btnProducts = new Button();
            btnMyOrders = new Button();
            btnOrders = new Button();
            btnUsers = new Button();
            btnLogout = new Button();
            btnExit = new Button();
            panelHeader = new Panel();
            lblTitle = new Label();
            panelContent = new Panel();
            panelMenu.SuspendLayout();
            panelUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(44, 62, 80);
            panelMenu.Controls.Add(panelUser);
            panelMenu.Controls.Add(btnProducts);
            panelMenu.Controls.Add(btnMyOrders);
            panelMenu.Controls.Add(btnOrders);
            panelMenu.Controls.Add(btnUsers);
            panelMenu.Controls.Add(btnLogout);
            panelMenu.Controls.Add(btnExit);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Padding = new Padding(10, 20, 10, 10);
            panelMenu.Size = new Size(250, 800);
            panelMenu.TabIndex = 2;
            // 
            // panelUser
            // 
            panelUser.BackColor = Color.FromArgb(52, 73, 94);
            panelUser.BorderStyle = BorderStyle.FixedSingle;
            panelUser.Controls.Add(pictureBoxAvatar);
            panelUser.Controls.Add(lblUser);
            panelUser.Controls.Add(lblRole);
            panelUser.Location = new Point(10, 20);
            panelUser.Name = "panelUser";
            panelUser.Size = new Size(230, 80);
            panelUser.TabIndex = 0;
            // 
            // pictureBoxAvatar
            // 
            pictureBoxAvatar.BackColor = Color.FromArgb(189, 195, 199);
            pictureBoxAvatar.Location = new Point(15, 15);
            pictureBoxAvatar.Name = "pictureBoxAvatar";
            pictureBoxAvatar.Size = new Size(50, 50);
            pictureBoxAvatar.TabIndex = 0;
            pictureBoxAvatar.TabStop = false;
            // 
            // lblUser
            // 
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUser.ForeColor = Color.White;
            lblUser.Location = new Point(80, 20);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(140, 20);
            lblUser.TabIndex = 1;
            lblUser.Text = "Пользователь";
            // 
            // lblRole
            // 
            lblRole.Font = new Font("Segoe UI", 8F);
            lblRole.ForeColor = Color.FromArgb(189, 195, 199);
            lblRole.Location = new Point(80, 45);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(140, 20);
            lblRole.TabIndex = 2;
            lblRole.Text = "Роль";
            // 
            // btnProducts
            // 
            btnProducts.Location = new Point(0, 0);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(75, 23);
            btnProducts.TabIndex = 1;
            // 
            // btnMyOrders
            // 
            btnMyOrders.Location = new Point(0, 0);
            btnMyOrders.Name = "btnMyOrders";
            btnMyOrders.Size = new Size(75, 23);
            btnMyOrders.TabIndex = 2;
            // 
            // btnOrders
            // 
            btnOrders.Location = new Point(0, 0);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(75, 23);
            btnOrders.TabIndex = 3;
            // 
            // btnUsers
            // 
            btnUsers.Location = new Point(0, 0);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(75, 23);
            btnUsers.TabIndex = 4;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(0, 0);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(75, 23);
            btnLogout.TabIndex = 5;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(0, 0);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 6;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.BorderStyle = BorderStyle.FixedSingle;
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(250, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1150, 60);
            panelHeader.TabIndex = 1;
            panelHeader.Paint += panelHeader_Paint;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(30, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Добро пожаловать";
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.White;
            panelContent.BorderStyle = BorderStyle.FixedSingle;
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(250, 60);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1150, 740);
            panelContent.TabIndex = 0;
            // 
            // MainForm
            // 
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(1400, 800);
            Controls.Add(panelContent);
            Controls.Add(panelHeader);
            Controls.Add(panelMenu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ООО Обувь - Магазин обуви";
            Load += MainForm_Load;
            panelMenu.ResumeLayout(false);
            panelUser.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar).EndInit();
            panelHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Button CreateMenuButton(string text, int y, Color? backColor = null)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(10, y);
            btn.Size = new Size(230, 45);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 11F);
            btn.ForeColor = Color.White;
            btn.BackColor = backColor ?? Color.FromArgb(52, 152, 219);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
            btn.Click += (s, e) => {
                if (btn == btnProducts) btnProducts_Click(s, e);
                else if (btn == btnMyOrders) btnMyOrders_Click(s, e);
                else if (btn == btnOrders) btnOrders_Click(s, e);
                else if (btn == btnUsers) btnUsers_Click(s, e);
                else if (btn == btnLogout) btnLogout_Click(s, e);
                else if (btn == btnExit) btnExit_Click(s, e);
            };
            return btn;
        }
    }
}