using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace Dynamic_Camera_Monitor.DSM_CustomUI
{
    public class DSM_Button : Button
    {
        //Fields
        private int borderSize = 1;
        private int borderRadius = 1;
        private Color borderColor = Color.Transparent;
        private string textContent = "";

        [Category("DSM properties")]
        public int BorderSize
        {
            get => borderSize;
            set
            {
                borderSize = value;
                this.Invalidate();
            }
        }

        [Category("DSM properties")]
        public int BorderRadius
        {
            get => borderRadius;
            set
            {
                if (value < this.Height)
                    borderRadius = value;
                else borderRadius = this.Height;
                this.Invalidate();
            }
        }

        [Category("DSM properties")]
        public Color BorderColor
        {
            get => borderColor;
            set
            {
                borderColor = value;
                this.Invalidate();
            }
        }

        [Category("DSM properties")]
        public Color BackgroundColor
        {
            get => this.BackColor;
            set
            {
                this.BackColor = value;
                this.originalBackColor = value;
            }
        }

        [Category("DSM properties")]
        public Color TextColor
        {
            get => this.ForeColor;
            set
            {
                this.ForeColor = value;
                this.originalTextColor = value;
            }
        }

        [Category("DSM properties")]
        public string TextContent
        {
            get => textContent;
            set
            {
                textContent = value;
                this.Invalidate();
            }
        }

        private Color hoverBackColor = Color.Transparent;
        private Color hoverTextColor = Color.White;
        private Color clickBackColor = Color.FromArgb(60, 60, 60);
        private Color clickTextColor = Color.White;
        private Color originalBackColor;
        private Color originalTextColor;
        private bool isMouseDown = false;

        [Category("DSM properties")]
        public Color HoverBackColor
        {
            get => hoverBackColor;
            set => hoverBackColor = value;
        }

        [Category("DSM properties")]
        public Color HoverTextColor
        {
            get => hoverTextColor;
            set => hoverTextColor = value;
        }

        [Category("DSM properties")]
        public Color ClickBackColor
        {
            get => clickBackColor;
            set => clickBackColor = value;
        }

        [Category("DSM properties")]
        public Color ClickTextColor
        {
            get => clickTextColor;
            set => clickTextColor = value;
        }

        private string fontFamilyName = "CenturyGothic";

        [Category("DSM properties")]
        public string FontFamilyName
        {
            get => fontFamilyName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    fontFamilyName = value;
                    this.Font = new Font(fontFamilyName, this.Font.Size, this.Font.Style);
                    this.Invalidate();
                }
            }
        }

        // Constructor
        public DSM_Button()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.Cursor = Cursors.Hand;
            this.FlatAppearance.BorderSize = 0;
            this.Size = new Size(90, 36);
            this.BackColor = Color.Transparent;
            this.ForeColor = Color.White;
            this.borderColor = Color.Gray;
            this.Resize += new EventHandler(Button_Resize);
            this.Font = new Font(fontFamilyName, this.Font.Size, FontStyle.Bold);
            this.Text = TextContent;

            // Store original colors only once at initialization
            this.originalBackColor = this.BackColor;
            this.originalTextColor = this.ForeColor;
        }

        // Mouse interaction methods - following the working pattern
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (!isMouseDown)
            {
                this.BackColor = hoverBackColor;
                this.ForeColor = hoverTextColor;
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (!isMouseDown)
            {
                this.BackColor = originalBackColor;
                this.ForeColor = originalTextColor;
            }
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                isMouseDown = true;
                this.BackColor = clickBackColor;
                this.ForeColor = clickTextColor;
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                isMouseDown = false;
                // Check if mouse is still over the control
                if (this.ClientRectangle.Contains(mevent.Location))
                {
                    this.BackColor = hoverBackColor;
                    this.ForeColor = hoverTextColor;
                }
                else
                {
                    this.BackColor = originalBackColor;
                    this.ForeColor = originalTextColor;
                }
            }
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            isMouseDown = false;
            this.BackColor = originalBackColor;
            this.ForeColor = originalTextColor;
            this.Invalidate();
        }

        private GraphicsPath GetFigurPath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Width - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Width - radius, rect.Height - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();

            return path;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            this.Text = TextContent;
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Clear the background first
            pevent.Graphics.Clear(this.Parent?.BackColor ?? Color.Transparent);

            Rectangle bounds = this.ClientRectangle;
            RectangleF rectSurface = new RectangleF(0, 0, this.Width, this.Height);
            RectangleF rectBorder = new RectangleF(1, 1, this.Width - 0.8F, this.Height - 1);

            if (borderRadius > 2) // Rounded button
            {
                using (GraphicsPath pathSurface = GetFigurPath(rectSurface, borderRadius))
                using (GraphicsPath pathBorder = GetFigurPath(rectBorder, borderRadius - 1F))
                using (SolidBrush fillBrush = new SolidBrush(this.BackColor))
                using (Pen penBorder = new Pen(borderColor, borderSize))
                {
                    penBorder.Alignment = PenAlignment.Inset;

                    // Fill the button surface with solid brush
                    pevent.Graphics.FillPath(fillBrush, pathSurface);

                    // Draw control border
                    if (borderSize >= 1)
                        pevent.Graphics.DrawPath(penBorder, pathBorder);

                    // Set the region for proper hit testing
                    this.Region = new Region(pathSurface);
                }
            }
            else
            {
                // Fill rectangle with solid color
                using (SolidBrush fillBrush = new SolidBrush(this.BackColor))
                {
                    pevent.Graphics.FillRectangle(fillBrush, bounds);
                }

                this.Region = new Region(rectSurface);
                if (borderSize >= 1)
                {
                    using (Pen penBorder = new Pen(borderColor, borderSize))
                    {
                        penBorder.Alignment = PenAlignment.Inset;
                        pevent.Graphics.DrawRectangle(penBorder, 0, 0, this.Width - 1, this.Height - 1);
                    }
                }
            }

            // Draw image if present
            if (this.Image != null)
            {
                Rectangle imageRect = bounds;

                // Calculate image position based on ImageAlign
                switch (this.ImageAlign)
                {
                    case ContentAlignment.TopLeft:
                        imageRect = new Rectangle(bounds.X, bounds.Y, this.Image.Width, this.Image.Height);
                        break;
                    case ContentAlignment.TopCenter:
                        imageRect = new Rectangle(bounds.X + (bounds.Width - this.Image.Width) / 2, bounds.Y, this.Image.Width, this.Image.Height);
                        break;
                    case ContentAlignment.TopRight:
                        imageRect = new Rectangle(bounds.Right - this.Image.Width, bounds.Y, this.Image.Width, this.Image.Height);
                        break;
                    case ContentAlignment.MiddleLeft:
                        imageRect = new Rectangle(bounds.X, bounds.Y + (bounds.Height - this.Image.Height) / 2, this.Image.Width, this.Image.Height);
                        break;
                    case ContentAlignment.MiddleCenter:
                        imageRect = new Rectangle(bounds.X + (bounds.Width - this.Image.Width) / 2, bounds.Y + (bounds.Height - this.Image.Height) / 2, this.Image.Width, this.Image.Height);
                        break;
                    case ContentAlignment.MiddleRight:
                        imageRect = new Rectangle(bounds.Right - this.Image.Width, bounds.Y + (bounds.Height - this.Image.Height) / 2, this.Image.Width, this.Image.Height);
                        break;
                    case ContentAlignment.BottomLeft:
                        imageRect = new Rectangle(bounds.X, bounds.Bottom - this.Image.Height, this.Image.Width, this.Image.Height);
                        break;
                    case ContentAlignment.BottomCenter:
                        imageRect = new Rectangle(bounds.X + (bounds.Width - this.Image.Width) / 2, bounds.Bottom - this.Image.Height, this.Image.Width, this.Image.Height);
                        break;
                    case ContentAlignment.BottomRight:
                        imageRect = new Rectangle(bounds.Right - this.Image.Width, bounds.Bottom - this.Image.Height, this.Image.Width, this.Image.Height);
                        break;
                }

                // Draw the image
                pevent.Graphics.DrawImage(this.Image, imageRect);
            }

            // Draw text manually to ensure proper color
            if (!string.IsNullOrEmpty(this.Text))
            {
                Rectangle textRect = bounds;

                // Adjust text rectangle if image is present
                if (this.Image != null)
                {
                    switch (this.TextImageRelation)
                    {
                        case TextImageRelation.ImageAboveText:
                            textRect.Y += this.Image.Height;
                            textRect.Height -= this.Image.Height;
                            break;
                        case TextImageRelation.TextAboveImage:
                            textRect.Height -= this.Image.Height;
                            break;
                        case TextImageRelation.ImageBeforeText:
                            textRect.X += this.Image.Width;
                            textRect.Width -= this.Image.Width;
                            break;
                        case TextImageRelation.TextBeforeImage:
                            textRect.Width -= this.Image.Width;
                            break;
                    }
                }

                TextRenderer.DrawText(pevent.Graphics, this.Text, this.Font,
                    textRect, this.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            //this.Parent.BackColorChanged += new EventHandler(Container_BackColorChanged);
        }

        private void Container_BackColorChanged(object sender, EventArgs e)
        {
            if (this.DesignMode)
                this.Invalidate();
        }

        private void Button_Resize(object sender, EventArgs e)
        {
            if (borderRadius > this.Height)
                BorderRadius = this.Height;
        }
    }
}