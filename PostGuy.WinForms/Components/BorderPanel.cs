using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostGuy.WinForms.Components
{
    public class BorderPanel : Panel
    {
        //public bool DrawTop { get; set; } = true;
        //public bool DrawLeft { get; set; } = true;
        //public bool DrawRight { get; set; } = true;
        public bool DrawBottom { get; set; } = false; // 下边隐藏

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            var pen = new Pen(Color.Blue, 1);
            //if (DrawTop)
            //    g.DrawLine(pen, 0, 0, Width, 0);
            //if (DrawLeft)
            //    g.DrawLine(pen, 0, 0, 0, Height);
            //if (DrawRight)
            //    g.DrawLine(pen, Width - 1, 0, Width - 1, Height);
            if (DrawBottom)
                g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
        }
    }
}
