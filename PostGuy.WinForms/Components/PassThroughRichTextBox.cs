namespace PostGuy.WinForms;

public class PassThroughRichTextBox : RichTextBox
{
    private const int WM_MOUSEWHEEL = 0x020A;
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_MOUSEWHEEL && Parent != null)
        {
            var container = (ScrollableControl?)Parent;
            while (container != null && !container.AutoScroll)
                container = container.Parent as ScrollableControl;
            if (container != null)
            {
                var pt = PointToScreen(new Point(m.LParam.ToInt32()));
                var containerPt = container.PointToClient(pt);
                var m2 = Message.Create(container.Handle, m.Msg, m.WParam,
                    (IntPtr)((containerPt.Y << 16) | (containerPt.X & 0xFFFF)));
                base.WndProc(ref m2);
                return;
            }
        }
        base.WndProc(ref m);
    }
}
