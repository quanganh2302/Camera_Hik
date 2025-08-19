using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Dynamic_Camera_Monitor.DSM_CustomUI
{
    internal class DSM_TabControl : TabControl
    {
        private Color clr_txt = Color.Black;
        private Color clr_txt_sel = Color.Red;               // text color for selected tab
        private Color clr_tab = Color.LightBlue;             // background color of tab
        private Color clr_tab_sel = Color.LightGreen;        // background of selected tab
        private Color clr_tab_mouse = Color.LightCoral;      // background when mouse is over
        private Color clr_tab_unLine = Color.DarkGray;       // underline color of selected tab
        private Color clr_tab_border = Color.DarkGray;      // border color of tab (not used in this example)
        private Color clr_cl_area = Color.LightGray;         // control background
        private Color clr_client = Color.White;              // tab content area background

        private int? _mouseTabIndex = null;
        private int? _mouseTabIndexSave = null;
        private ToolTip tabToolTip = new ToolTip();
        private int? _lastToolTipTabIndex = null;

        [Category("DSM properties")]
        public Color ColorClientArea
        {
            get => clr_cl_area;
            set
            {
                clr_cl_area = value;
                Invalidate();
            }
        }
        [Category("DSM properties")]
        public Color ColorClient
        {
            get => clr_client;
            set
            {
                clr_client = value;
                Invalidate();
            }
        }
        [Category("DSM properties")]
        public Color ColorText
        {
            get => clr_txt;
            set
            {
                clr_txt = value;
                Invalidate();
            }
        }
        [Category("DSM properties")]
        public Color ColorTextSelected
        {
            get => clr_txt_sel;
            set
            {
                clr_txt_sel = value;
                Invalidate();
            }
        }
        [Category("DSM properties")]
        public Color ColorTab
        {
            get => clr_tab;
            set
            {
                clr_tab = value;
                Invalidate();
            }
        }
        [Category("DSM properties")]
        public Color ColorTabSelected
        {
            get => clr_tab_sel;
            set
            {
                clr_tab_sel = value;
                Invalidate();
            }
        }
        [Category("DSM properties")]
        public Color ColorTabMouseOver
        {
            get => clr_tab_mouse;
            set
            {
                clr_tab_mouse = value;
                Invalidate();
            }
        }
        [Category("DSM properties")]
        public Color ColorTabUnselectedLine
        {
            get => clr_tab_unLine;
            set
            {
                clr_tab_unLine = value;
                Invalidate();
            }
        }
        [Category("DSM properties")]
        public Color ColorTabBorder
        {
            get => clr_tab_border;
            set
            {
                clr_tab_border = value;
                Invalidate();
            }
        }
        //[Category("DSM properties")]
        //public int BorderSize
        //{
        //    get => borderSize;
        //    set
        //    {
        //        borderSize = value;
        //        Invalidate();
        //    }
        //}
        public DSM_TabControl()
        {
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);

            DrawMode = TabDrawMode.OwnerDrawFixed;
            ItemSize = new Size(120, 24);

            tabToolTip.ShowAlways = true;
            tabToolTip.InitialDelay = 300;
            tabToolTip.ReshowDelay = 100;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            DrawControl(e.Graphics);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            bool found = false;

            for (int i = 0; i < TabPages.Count; i++)
            {
                Rectangle tabRect = GetTabRect(i);
                if (tabRect.Contains(e.Location))
                {
                    found = true;
                    _mouseTabIndex = i;

                    if (_lastToolTipTabIndex != i)
                    {
                        _lastToolTipTabIndex = i;
                        string tooltipText = TabPages[i].ToolTipText;
                        if (string.IsNullOrEmpty(tooltipText))
                            tooltipText = TabPages[i].Text;

                        tabToolTip.SetToolTip(this, tooltipText);
                    }

                    Invalidate();
                    break;
                }
            }

            if (!found)
            {
                _mouseTabIndex = null;
                _lastToolTipTabIndex = null;
                tabToolTip.SetToolTip(this, "");
                Invalidate();
            }
        }


        private void DrawControl(Graphics g)
        {
            if (!Visible) return;

            using (Brush br = new SolidBrush(clr_cl_area))
            {
                g.FillRectangle(br, ClientRectangle);
            }

            using (Brush brTab = new SolidBrush(clr_client))
            {
                g.FillRectangle(brTab, DisplayRectangle);
            }

            for (int i = 0; i < TabCount; i++)
                DrawTab(g, TabPages[i], i, false);

            if (_mouseTabIndex != null && _mouseTabIndex != _mouseTabIndexSave && _mouseTabIndex != SelectedIndex)
                DrawTab(g, TabPages[(int)_mouseTabIndex], (int)_mouseTabIndex, true);

            _mouseTabIndexSave = _mouseTabIndex;
        }

        private void DrawTab(Graphics g, TabPage tabPage, int nIndex, bool mouseOverTab)
        {
            Rectangle recBounds = GetTabRect(nIndex);

            // Background fill
            Color fillColor;
            if (SelectedIndex == nIndex)
                fillColor = clr_tab_sel;
            else if (mouseOverTab)
                fillColor = clr_tab_mouse;
            else
                fillColor = clr_tab;

            using (Brush fillBrush = new SolidBrush(fillColor))
            {
                g.FillRectangle(fillBrush, recBounds);
            }
            using (Pen borderPen = new Pen(clr_tab_border))
            {
                g.DrawRectangle(borderPen, recBounds);
            }

            // Underline if selected
            if (SelectedIndex == nIndex)
            {
                using (Pen underlinePen = new Pen(clr_tab_unLine, 1))
                {
                    int underlineY = recBounds.Bottom;
                    g.DrawLine(underlinePen, recBounds.Left + 1 , underlineY, recBounds.Right - 1, underlineY);
                }
            }

            DrawText(g, recBounds, tabPage.Text, SelectedIndex == nIndex);
        }

        private void DrawText(Graphics g, Rectangle bounds, string text, bool isSelected)
        {
            using (StringFormat strFormat = new StringFormat())
            {
                strFormat.Alignment = StringAlignment.Center;
                strFormat.LineAlignment = StringAlignment.Center;

                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                using (Font fnt = new Font("Arial", 8.25F))
                using (Brush br = new SolidBrush(isSelected ? clr_txt_sel : clr_txt))
                {
                    g.DrawString(text, fnt, br, bounds, strFormat);
                }
            }
        }

        private void DrawTabBounds(Graphics g, Rectangle bounds)
        {
            g.DrawRectangle(Pens.DarkGray, bounds);
        }
    }
}
