using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CurrencyConverter.Models;

namespace CurrencyConverter.UI
{
    internal sealed class RateChart : Control
    {
        private string code;
        private DateTime start;
        private DateTime end;
        private RateSeries series;
        private readonly ToolTip tip = new ToolTip();
        private readonly List<KeyValuePair<PointF, RatePoint>> markers = new List<KeyValuePair<PointF, RatePoint>>();
        private RatePoint hover;

        public RateChart()
        {
            BackColor = Theme.Canvas;
            RightToLeft = RightToLeft.No;
            AccessibleName = "رسم أسعار العملة حسب التاريخ";
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        public void SetSeries(string code, DateTime start, DateTime end, RateSeries series)
        {
            this.code = code;
            this.start = start;
            this.end = end;
            this.series = series;
            hover = null;
            tip.SetToolTip(this, null);
            AccessibleDescription = series == null ? "لم تُحدد بيانات للرسم بعد." : "عدد النقاط: " + series.Points.Count;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            markers.Clear();
            if (series == null || series.Points.Count == 0 || Width < 180 || Height < 110)
            {
                string empty = series == null ? "سيظهر الرسم هنا" : "لا توجد نقاط لعرضها";
                TextRenderer.DrawText(g, empty, Theme.Font(12, true), ClientRectangle, Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.RightToLeft);
                return;
            }
            decimal min = series.Minimum.Value;
            decimal max = series.Maximum.Value;
            decimal spread = max - min;
            var plot = Rectangle.FromLTRB(90, 32, Width - 52, Height - 36);
            int span = (end - start).Days;
            using (var grid = new Pen(Theme.Line))
            using (var axis = new Pen(Theme.Muted))
            using (var line = new Pen(Theme.Teal, 2.3f))
            using (var dots = new SolidBrush(Theme.Teal))
            {
                TextRenderer.DrawText(g, code + " / 1 USD", Theme.Font(10, true), new Point(plot.Left, 8), Theme.Teal);
                int levels = spread == 0 ? 0 : 4;
                for (int i = 0; i <= levels; i++)
                {
                    decimal fraction = levels == 0 ? 0.5m : (decimal)i / levels;
                    int y = plot.Bottom - (int)(plot.Height * fraction);
                    g.DrawLine(grid, plot.Left, y, plot.Right, y);
                    decimal value = min + spread * fraction;
                    string label = Theme.Number(value, value < 0.0001m || value >= 100000m ? "0.###E+0" : "F4");
                    TextRenderer.DrawText(g, label, Theme.Font(9), new Rectangle(0, y - 9, plot.Left - 6, 18),
                        Theme.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
                g.DrawLine(axis, plot.Left, plot.Top, plot.Left, plot.Bottom);
                g.DrawLine(axis, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
                DrawDates(g, plot, span);
                RatePoint last = null;
                PointF previous = PointF.Empty;
                foreach (RatePoint point in series.Points)
                {
                    float x = plot.Left + (span == 0 ? plot.Width / 2f : (float)(point.Date - start).Days / span * plot.Width);
                    float y = plot.Bottom - (spread == 0 ? plot.Height / 2f : (float)((point.Rate - min) / spread) * plot.Height);
                    var position = new PointF(x, y);
                    // لا نصل نقطتين إذا كانت بيانات أحد الأيام بينهما مفقودة.
                    if (last != null && (point.Date - last.Date).Days == 1) g.DrawLine(line, previous, position);
                    markers.Add(new KeyValuePair<PointF, RatePoint>(position, point));
                    previous = position;
                    last = point;
                }
                foreach (var marker in markers) g.FillEllipse(dots, marker.Key.X - 4, marker.Key.Y - 4, 8, 8);
            }
        }

        private void DrawDates(Graphics g, Rectangle plot, int span)
        {
            int intervals = Math.Min(span, Math.Max(1, plot.Width / 108));
            for (int i = 0; i <= intervals; i++)
            {
                int day = intervals == 0 ? 0 : (int)Math.Round((double)i * span / intervals);
                int x = plot.Left + (span == 0 ? plot.Width / 2 : (int)((double)day * plot.Width / span));
                TextRenderer.DrawText(g, Theme.Date(start.AddDays(day)), Theme.Font(9),
                    new Rectangle(x - 50, plot.Bottom + 8, 100, 20), Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            RatePoint point = null;
            foreach (var marker in markers)
                if (Math.Abs(e.X - marker.Key.X) <= 6 && Math.Abs(e.Y - marker.Key.Y) <= 6)
                {
                    point = marker.Value;
                    break;
                }
            if (point == hover) return;
            hover = point;
            tip.SetToolTip(this, point == null ? null : Theme.Date(point.Date) + "    " + Theme.Number(point.Rate, "F4") + " " + code);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) tip.Dispose();
            base.Dispose(disposing);
        }
    }
}
