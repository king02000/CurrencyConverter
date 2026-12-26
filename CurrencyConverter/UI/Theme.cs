using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace CurrencyConverter.UI
{
    internal static class Theme
    {
        public static readonly Color Canvas = Color.FromArgb(242, 246, 249);
        public static readonly Color Navy = Color.FromArgb(19, 36, 56);
        public static readonly Color NavyLight = Color.FromArgb(29, 56, 75);
        public static readonly Color Text = Color.FromArgb(23, 43, 61);
        public static readonly Color Muted = Color.FromArgb(80, 101, 118);
        public static readonly Color Teal = Color.FromArgb(0, 102, 96);
        public static readonly Color Mint = Color.FromArgb(223, 246, 241);
        public static readonly Color Line = Color.FromArgb(221, 231, 238);
        public static readonly Color Warning = Color.FromArgb(156, 61, 39);
        private static readonly string FontName = Environment.OSVersion.Platform == PlatformID.Win32NT ? "Segoe UI" : "DejaVu Sans";
        private static readonly Font[] Fonts = new Font[60];

        public static Font Font(int size, bool bold = false)
        {
            int index = size * 2 + (bold ? 1 : 0);
            return Fonts[index] ?? (Fonts[index] = new Font(FontName, size, bold ? FontStyle.Bold : FontStyle.Regular));
        }

        public static Label Label(string text, int size = 11, bool bold = false, Color? color = null)
        {
            return new Label
            {
                Text = text, Font = Font(size, bold), ForeColor = color ?? Text,
                RightToLeft = RightToLeft.Yes, TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill,
                UseCompatibleTextRendering = true,
                AutoEllipsis = true, Margin = Padding.Empty, BackColor = Color.Transparent
            };
        }

        public static Button Button(string text, bool primary = false)
        {
            var button = new Button
            {
                Text = text, Font = Font(11, true), FlatStyle = FlatStyle.Flat,
                RightToLeft = RightToLeft.Yes, BackColor = primary ? Teal : Color.White,
                ForeColor = primary ? Color.White : Text, Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false, AutoEllipsis = true, Margin = Padding.Empty,
                UseCompatibleTextRendering = true
            };
            button.FlatAppearance.BorderColor = primary ? Teal : Line;
            button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(0, 80, 75) : Mint;
            return button;
        }

        public static TableLayoutPanel Table(int columns, int rows)
        {
            return new TableLayoutPanel
            {
                ColumnCount = columns, RowCount = rows, Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.No, Margin = Padding.Empty, Padding = Padding.Empty,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };
        }

        public static void Rows(TableLayoutPanel table, params int[] heights)
        {
            foreach (int height in heights)
                table.RowStyles.Add(height < 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, height));
        }

        public static TableLayoutPanel Card(int columns, int rows)
        {
            var card = Table(columns, rows);
            card.BackColor = Color.White;
            card.Padding = new Padding(22, 16, 22, 16);
            card.Paint += (sender, e) => e.Graphics.DrawRectangle(Pens.Gainsboro, 0, 0, card.Width - 1, card.Height - 1);
            return card;
        }

        public static FlowLayoutPanel Actions()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, RightToLeft = RightToLeft.No,
                WrapContents = false, Margin = Padding.Empty, Padding = Padding.Empty,
                BackColor = Color.Transparent
            };
        }

        public static void AddAction(FlowLayoutPanel bar, Button button, int width)
        {
            button.Width = width;
            button.Height = 37;
            button.Margin = new Padding(8, 0, 0, 0);
            bar.Controls.Add(button);
        }

        public static void Field(TableLayoutPanel table, int column, int row, string name, Control input)
        {
            var label = Label(name, 11, true);
            label.Margin = new Padding(8, 0, 8, 0);
            input.AccessibleName = name;
            input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            input.Margin = new Padding(8, 0, 8, 0);
            table.Controls.Add(label, column, row);
            table.Controls.Add(input, column, row + 1);
        }

        public static ComboBox Combo()
        {
            return new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList, IntegralHeight = false, DropDownHeight = 230,
                Font = Font(12), BackColor = Color.White, ForeColor = Text, RightToLeft = RightToLeft.Yes
            };
        }

        public static TextBox TextBox(bool readOnly = false)
        {
            return new TextBox
            {
                Font = Font(14), ForeColor = Text, BackColor = readOnly ? Mint : Color.White,
                BorderStyle = BorderStyle.FixedSingle, RightToLeft = RightToLeft.No, TextAlign = HorizontalAlignment.Right,
                ReadOnly = readOnly
            };
        }

        public static DataGridView Grid(params string[] titles)
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, Margin = Padding.Empty, RightToLeft = RightToLeft.Yes, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                AllowUserToOrderColumns = false, MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 37, GridColor = Line
            };
            grid.RowTemplate.Height = 29;
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = NavyLight, ForeColor = Color.White, Font = Font(11, true), Alignment = DataGridViewContentAlignment.MiddleCenter,
                SelectionBackColor = NavyLight, SelectionForeColor = Color.White
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                ForeColor = Text, BackColor = Color.White, Font = Font(11), Alignment = DataGridViewContentAlignment.MiddleCenter,
                SelectionBackColor = Mint, SelectionForeColor = Teal
            };
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 251);
            foreach (string title in titles)
                grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = title, SortMode = DataGridViewColumnSortMode.NotSortable });
            return grid;
        }

        public static string Date(DateTime date) { return date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture); }
        public static string Number(decimal number, string format) { return number.ToString(format, CultureInfo.InvariantCulture); }
    }

    internal abstract class AppPage : UserControl
    {
        protected AppPage(string title, string subtitle)
        {
            RightToLeft = RightToLeft.Yes;
            Dock = DockStyle.Fill;
            BackColor = Theme.Canvas;
            var layout = Theme.Table(1, 4);
            layout.Padding = new Padding(27, 15, 27, 23);
            Theme.Rows(layout, 45, 28, 15, -1);
            layout.Controls.Add(Theme.Label(title, 23, true), 0, 0);
            layout.Controls.Add(Theme.Label(subtitle, 10, false, Theme.Muted), 0, 1);
            Body = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.No, Margin = Padding.Empty };
            layout.Controls.Add(Body, 0, 3);
            Controls.Add(layout);
        }

        protected Panel Body { get; private set; }
        public virtual void OnOpened() { }

        protected void Put(Control control) { Body.Controls.Add(control); }

        protected void Notice(string text)
        {
            MessageBox.Show(this, text, "نظام تحويل العملات", MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }

    internal sealed class BrandPanel : Panel
    {
        public BrandPanel() { DoubleBuffered = true; BackColor = Theme.Navy; }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Width < 1 || Height < 1) return;
            using (var fill = new LinearGradientBrush(ClientRectangle, Theme.Navy, Theme.NavyLight, 40))
                e.Graphics.FillRectangle(fill, ClientRectangle);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var ring = new Pen(Color.FromArgb(44, 169, 158, 146), 1.3f))
                for (int i = 0; i < 5; i++)
                    e.Graphics.DrawEllipse(ring, -102 - 19 * i, Height - 124 - i * 13, 266 + i * 38, 266 + i * 38);
        }
    }
}
