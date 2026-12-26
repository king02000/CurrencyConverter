using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.UI
{
    internal sealed class LoginForm : Form
    {
        private readonly TextBox username = Theme.TextBox();
        private readonly TextBox password = Theme.TextBox();
        private readonly Label error = Theme.Label("", 10, true, Theme.Warning);

        public LoginForm()
        {
            Text = "Currency Converter Application";
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(730, 436);
            BackColor = Color.White;

            var split = Theme.Table(2, 1);
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            split.Controls.Add(BuildBrand(), 0, 0);
            split.Controls.Add(BuildFields(), 1, 0);
            Controls.Add(split);
            Shown += (sender, e) => ActiveControl = username;
        }

        private static Control BuildBrand()
        {
            var brand = new BrandPanel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            var layout = Theme.Table(1, 5);
            Theme.Rows(layout, 79, 47, 58, 59, -1);
            layout.Padding = new Padding(28, 14, 28, 14);
            layout.BackColor = Color.Transparent;
            layout.Controls.Add(Theme.Label("●    محوّل العملات", 11, true, Color.FromArgb(150, 229, 210)), 0, 0);
            layout.Controls.Add(Theme.Label("أسعار وتحويلات", 21, true, Color.White), 0, 1);
            layout.Controls.Add(Theme.Label("في مكان واحد", 21, true, Color.White), 0, 2);
            layout.Controls.Add(Theme.Label("يعمل دون اتصال بالإنترنت", 11, false, Color.FromArgb(184, 210, 224)), 0, 3);
            brand.Controls.Add(layout);
            return brand;
        }

        private Control BuildFields()
        {
            var layout = Theme.Table(1, 10);
            layout.Padding = new Padding(32, 35, 32, 20);
            Theme.Rows(layout, 42, 30, 14, 28, 42, 28, 42, 10, 45, -1);
            layout.Controls.Add(Theme.Label("نظام تحويل العملات", 22, true), 0, 0);
            layout.Controls.Add(Theme.Label("سجّل الدخول لبدء جلسة جديدة", 10, false, Theme.Muted), 0, 1);
            layout.Controls.Add(Theme.Label("اسم المستخدم", 11, true), 0, 3);
            layout.Controls.Add(Theme.Label("كلمة المرور", 11, true), 0, 5);

            username.AccessibleName = "اسم المستخدم";
            username.MaxLength = 80;
            password.AccessibleName = "كلمة المرور";
            password.MaxLength = 80;
            password.UseSystemPasswordChar = true;
            username.Anchor = password.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            var userBox = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            userBox.Controls.Add(username);
            var placeholder = Theme.Label("Admin", 12, false, Theme.Muted);
            placeholder.RightToLeft = RightToLeft.No;
            placeholder.Dock = DockStyle.None;
            placeholder.Cursor = Cursors.IBeam;
            placeholder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            userBox.Controls.Add(placeholder);
            placeholder.BringToFront();
            userBox.Resize += (sender, e) =>
            {
                username.SetBounds(0, (userBox.Height - username.Height) / 2, userBox.Width, username.Height);
                placeholder.SetBounds(userBox.Width - 82, username.Top + 2, 77, username.Height - 4);
            };
            username.TextChanged += (sender, e) => placeholder.Visible = username.TextLength == 0;
            username.Leave += (sender, e) => placeholder.Visible = username.TextLength == 0;
            placeholder.Click += (sender, e) => username.Focus();
            layout.Controls.Add(userBox, 0, 4);
            layout.Controls.Add(password, 0, 6);
            var submit = Theme.Button("تسجيل الدخول", true);
            submit.Dock = DockStyle.Fill;
            submit.Click += SignIn;
            layout.Controls.Add(submit, 0, 8);
            layout.Controls.Add(error, 0, 9);
            AcceptButton = submit;
            return layout;
        }

        private void SignIn(object sender, EventArgs e)
        {
            if (username.Text.Trim() == "Admin" && password.Text == "123")
            {
                DialogResult = DialogResult.OK;
                return;
            }
            error.Text = "اسم المستخدم أو كلمة المرور غير صحيحة.";
            password.Clear();
            password.Focus();
        }
    }
}
