using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.UI
{
    internal sealed class HomePage : AppPage
    {
        private readonly ICurrencyService service;
        private readonly Label data = Theme.Label("", 12, true, Theme.Teal);

        public HomePage(ICurrencyService service) : base("الرئيسية", "لوحة متابعة أسعار الصرف والتحويلات اليومية")
        {
            this.service = service;
            var stack = Theme.Table(1, 6);
            Theme.Rows(stack, 150, 15, 123, 15, 123, -1);
            var hero = new BrandPanel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            var intro = Theme.Table(1, 3);
            intro.Padding = new Padding(25, 12, 24, 12);
            intro.BackColor = Color.Transparent;
            Theme.Rows(intro, 31, 54, 33);
            intro.Controls.Add(Theme.Label("لوحة العمل", 10, true, Color.FromArgb(137, 222, 209)), 0, 0);
            intro.Controls.Add(Theme.Label("أهلاً بك، Admin", 22, true, Color.White), 0, 1);
            intro.Controls.Add(data, 0, 2);
            hero.Controls.Add(intro);
            stack.Controls.Add(hero, 0, 0);
            stack.Controls.Add(Tiles("أسعار العملات", "اختر تاريخاً لعرض الأسعار أو استورد ملفات JSON جديدة.",
                "تحويل العملات", "حوّل بين عملتين باستخدام أحدث أسعار متاحة."), 0, 2);
            stack.Controls.Add(Tiles("المفضلة", "احفظ أزواج العملات التي تستخدمها كثيراً في هذه الجلسة.",
                "التحليل التاريخي", "قارن أسعار عملة واحدة خلال فترة وحدّد أدنى وأعلى سعر."), 0, 4);
            data.ForeColor = Color.FromArgb(214, 233, 240);
            Put(stack);
        }

        public override void OnOpened()
        {
            var latest = service.Latest;
            data.Text = latest == null ? "لا توجد أسعار محفوظة. استورد ملفات JSON من قسم أسعار العملات."
                : "أحدث بيانات  " + Theme.Date(latest.Date) + "   |   عدد العملات: " + latest.Rates.Count;
        }

        private static Control Tiles(string right, string rightDetail, string left, string leftDetail)
        {
            var row = Theme.Table(3, 1);
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 15));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            row.Controls.Add(Tile(left, leftDetail), 0, 0);
            row.Controls.Add(Tile(right, rightDetail), 2, 0);
            return row;
        }

        private static Control Tile(string title, string detail)
        {
            var card = Theme.Card(1, 2);
            Theme.Rows(card, 34, -1);
            card.Controls.Add(Theme.Label(title, 15, true, Theme.Teal), 0, 0);
            var label = Theme.Label(detail, 10, false, Theme.Muted);
            label.AutoEllipsis = false;
            card.Controls.Add(label, 0, 1);
            return card;
        }
    }
}
