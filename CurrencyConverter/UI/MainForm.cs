using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.UI
{
    internal sealed class MainForm : Form
    {
        private readonly TableLayoutPanel layout = Theme.Table(2, 2);
        private readonly Panel content = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        private readonly Label menuTitle = Theme.Label("القائمة", 15, true, Color.White);
        private readonly Label footer = Theme.Label("الأسعار محفوظة محلياً", 9, false, Color.FromArgb(178, 204, 215));
        private readonly SessionFavorites favorites;
        private readonly List<NavigationItem> navigation = new List<NavigationItem>();
        private readonly ConversionPage conversion;
        private NavigationItem selected;
        private bool collapsed;

        public MainForm(ICurrencyService service, SessionFavorites favorites, ImportReport startup)
        {
            this.favorites = favorites;
            Text = "نظام تحويل العملات";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Dpi;
            MinimumSize = new Size(960, 670);
            ClientSize = new Size(1100, 720);
            BackColor = Theme.Canvas;

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 218));
            Theme.Rows(layout, 59, -1);
            layout.Controls.Add(BuildBar(), 0, 0);
            layout.SetColumnSpan(layout.GetControlFromPosition(0, 0), 2);
            layout.Controls.Add(content, 0, 1);
            conversion = new ConversionPage(service, favorites);
            AddPage("الرئيسية", "⌂", new HomePage(service));
            AddPage("أسعار العملات", "$", new RatesPage(service, startup));
            AddPage("تحويل العملات", "⇄", conversion);
            AddPage("المفضلة", "★", new FavoritesPage(favorites, UsePair));
            AddPage("التحليل التاريخي", "↗", new HistoryPage(service));
            layout.Controls.Add(BuildMenu(), 1, 1);
            Controls.Add(layout);
            Open(navigation[0]);
            FormClosed += (sender, e) => this.favorites.Clear();
        }

        public bool SignedOut { get; private set; }

        private Control BuildBar()
        {
            var bar = Theme.Table(2, 1);
            bar.BackColor = Color.White;
            bar.Padding = new Padding(26, 0, 28, 0);
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            var tag = Theme.Label("●   وضع العمل دون اتصال", 10, true, Theme.Teal);
            tag.TextAlign = ContentAlignment.MiddleLeft;
            bar.Controls.Add(tag, 0, 0);
            bar.Controls.Add(Theme.Label("نظام تحويل العملات", 15, true), 1, 0);
            return bar;
        }

        private Control BuildMenu()
        {
            var menu = Theme.Table(2, 10);
            menu.Padding = new Padding(12, 12, 12, 15);
            menu.BackColor = Theme.Navy;
            menu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40));
            menu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Theme.Rows(menu, 45, 10, 49, 49, 49, 49, 49, -1, 52, 29);
            var toggle = SideButton("☰");
            toggle.AccessibleName = "طي أو توسيع القائمة";
            toggle.TextAlign = ContentAlignment.MiddleCenter;
            toggle.Click += (sender, e) => ToggleMenu();
            menu.Controls.Add(toggle, 0, 0);
            menu.Controls.Add(menuTitle, 1, 0);
            for (int i = 0; i < navigation.Count; i++)
            {
                menu.Controls.Add(navigation[i].Button, 0, i + 2);
                menu.SetColumnSpan(navigation[i].Button, 2);
            }
            var logout = SideButton("تسجيل الخروج");
            logout.ForeColor = Color.FromArgb(255, 198, 174);
            logout.AccessibleName = "تسجيل الخروج";
            logout.Click += (sender, e) => { SignedOut = true; Close(); };
            menu.Controls.Add(logout, 0, 8);
            menu.SetColumnSpan(logout, 2);
            menu.Controls.Add(footer, 0, 9);
            menu.SetColumnSpan(footer, 2);
            toggle.AccessibleDescription = "يعرض رموز الأقسام فقط في الوضع المطوي";
            return menu;
        }

        private void AddPage(string title, string icon, AppPage page)
        {
            var item = new NavigationItem { Title = title, Icon = icon, Page = page, Button = SideButton(title) };
            item.Button.AccessibleName = title;
            item.Button.Click += (sender, e) => Open(item);
            navigation.Add(item);
        }

        private static Button SideButton(string text)
        {
            var button = Theme.Button(text);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0, 2, 0, 2);
            button.TextAlign = ContentAlignment.MiddleRight;
            button.BackColor = Theme.Navy;
            button.ForeColor = Color.FromArgb(220, 234, 240);
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Theme.NavyLight;
            return button;
        }

        private void ToggleMenu()
        {
            collapsed = !collapsed;
            layout.ColumnStyles[1].Width = collapsed ? 66 : 218;
            menuTitle.Visible = footer.Visible = !collapsed;
            foreach (NavigationItem item in navigation)
            {
                item.Button.Text = collapsed ? item.Icon : item.Title;
                item.Button.TextAlign = collapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleRight;
            }
            var menu = (TableLayoutPanel)layout.GetControlFromPosition(1, 1);
            var logout = (Button)menu.GetControlFromPosition(0, 8);
            logout.Text = collapsed ? "↪" : "تسجيل الخروج";
            logout.TextAlign = collapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleRight;
        }

        private void Open(NavigationItem item)
        {
            if (selected != item)
            {
                if (selected != null) selected.Button.BackColor = Theme.Navy;
                content.Controls.Clear();
                content.Controls.Add(item.Page);
                selected = item;
                item.Button.BackColor = Theme.Teal;
            }
            item.Page.OnOpened();
        }

        private void UsePair(string from, string to)
        {
            Open(navigation.First(item => item.Page == conversion));
            conversion.SelectPair(from, to);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                foreach (NavigationItem item in navigation) item.Page.Dispose();
            base.Dispose(disposing);
        }

        private sealed class NavigationItem
        {
            public string Title;
            public string Icon;
            public Button Button;
            public AppPage Page;
        }
    }
}
