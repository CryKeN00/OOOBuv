using System;
using System.Drawing;
using System.Windows.Forms;

namespace OOOBuv
{
    public class CustomMessageBox : Form
    {
        public CustomMessageBox(string text, string title, MessageType type)
        {
            InitializeComponent(text, title, type);
        }

        private void InitializeComponent(string text, string title, MessageType type)
        {
            this.Text = title;
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(45, 45, 48);

            // Панель для заголовка
            Panel titlePanel = new Panel
            {
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(30, 30, 34)
            };

            Label titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 10),
                AutoSize = true
            };
            titlePanel.Controls.Add(titleLabel);

            // Иконка
            Label iconLabel = new Label
            {
                Font = new Font("Segoe UI", 20F),
                ForeColor = GetIconColor(type),
                Text = GetIconText(type),
                Location = new Point(30, 60),
                AutoSize = true
            };

            // Текст сообщения
            Label messageLabel = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.White,
                Location = new Point(80, 65),
                MaximumSize = new Size(280, 60),
                AutoSize = true
            };

            // Кнопка OK
            Button btnOK = new Button
            {
                Text = "OK",
                Font = new Font("Segoe UI", 10F),
                BackColor = GetButtonColor(type),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(100, 35),
                Location = new Point(150, 120)
            };
            btnOK.Click += (s, e) => this.Close();

            this.Controls.Add(titlePanel);
            this.Controls.Add(iconLabel);
            this.Controls.Add(messageLabel);
            this.Controls.Add(btnOK);
        }

        private Color GetIconColor(MessageType type)
        {
            switch (type)
            {
                case MessageType.Error: return Color.FromArgb(231, 76, 60);
                case MessageType.Warning: return Color.FromArgb(241, 196, 15);
                default: return Color.FromArgb(52, 152, 219);
            }
        }

        private string GetIconText(MessageType type)
        {
            switch (type)
            {
                case MessageType.Error: return "❌";
                case MessageType.Warning: return "⚠️";
                default: return "ℹ️";
            }
        }

        private Color GetButtonColor(MessageType type)
        {
            switch (type)
            {
                case MessageType.Error: return Color.FromArgb(192, 57, 43);
                case MessageType.Warning: return Color.FromArgb(243, 156, 18);
                default: return Color.FromArgb(52, 152, 219);
            }
        }
    }
}