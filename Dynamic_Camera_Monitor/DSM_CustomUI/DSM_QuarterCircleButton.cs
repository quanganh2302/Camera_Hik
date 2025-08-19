using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Dynamic_Camera_Monitor.DSM_CustomUI
{
    public class DSM_QuarterCircleButton : Button
    {
        public enum QuarterCircleCorner
        {
            TopLeft = 1,
            TopRight = 2,
            BottomRight = 3,
            BottomLeft = 4
        }

        // Fields
        private int borderSize = 1;
        private Color borderColor = Color.White;
        private QuarterCircleCorner cornerPosition = QuarterCircleCorner.TopLeft;
        private Color hoverColor = Color.LightBlue;
        private Color clickColor = Color.DarkBlue;
        private Color originalBackColor;
        private bool isMouseDown = false;
        private float rotationAngle = 0f; // Added rotation angle field

        // Properties
        [Category("DSM properties")]
        public int BorderSize
        {
            get => borderSize;
            set { borderSize = value; Invalidate(); }
        }

        [Category("DSM properties")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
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
            set => this.ForeColor = value;
        }

        [Category("DSM properties")]
        public Color HoverColor
        {
            get => hoverColor;
            set { hoverColor = value; }
        }

        [Category("DSM properties")]
        public Color ClickColor
        {
            get => clickColor;
            set { clickColor = value; }
        }

        [Category("DSM properties")]
        public QuarterCircleCorner CornerPosition
        {
            get => cornerPosition;
            set { cornerPosition = value; Invalidate(); }
        }

        // Added rotation property
        [Category("DSM properties")]
        public float RotationAngle
        {
            get => rotationAngle;
            set
            {
                rotationAngle = value;
                Invalidate();
            }
        }

        // Constructor
        public DSM_QuarterCircleButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.Cursor = Cursors.Hand;
            this.Size = new Size(100, 100);
            this.BackColor = Color.Teal;
            this.ForeColor = Color.White;
            this.originalBackColor = this.BackColor;
            this.Resize += (s, e) => this.Invalidate();
        }

        // Fixed drawing logic
        private GraphicsPath GetQuarterCirclePath(Rectangle bounds, QuarterCircleCorner corner)
        {
            GraphicsPath path = new GraphicsPath();
            int size = Math.Min(bounds.Width, bounds.Height);
            int diameter = size * 2;
            Rectangle arcRect;
            float startAngle;

            switch (corner)
            {
                case QuarterCircleCorner.TopLeft:
                    // Circle center is at bottom-right of the button area
                    arcRect = new Rectangle(bounds.Left - size, bounds.Top - size, diameter, diameter);
                    startAngle = 0f;
                    break;
                case QuarterCircleCorner.TopRight:
                    // Circle center is at bottom-left of the button area
                    arcRect = new Rectangle(bounds.Left, bounds.Top - size, diameter, diameter);
                    startAngle = 90f;
                    break;
                case QuarterCircleCorner.BottomRight:
                    // Circle center is at top-left of the button area
                    arcRect = new Rectangle(bounds.Left, bounds.Top, diameter, diameter);
                    startAngle = 180f;
                    break;
                case QuarterCircleCorner.BottomLeft:
                    // Circle center is at top-right of the button area
                    arcRect = new Rectangle(bounds.Left - size, bounds.Top, diameter, diameter);
                    startAngle = 270f;
                    break;
                default:
                    arcRect = new Rectangle(bounds.Left - size, bounds.Top - size, diameter, diameter);
                    startAngle = 0f;
                    break;
            }

            path.AddPie(arcRect, startAngle, 90f);
            return path;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = this.ClientRectangle;

            // Clear the background first
            pevent.Graphics.Clear(this.Parent?.BackColor ?? Color.Transparent);

            // Save the current graphics state
            GraphicsState state = pevent.Graphics.Save();

            // Calculate center point for rotation
            float centerX = bounds.Width / 2f;
            float centerY = bounds.Height / 2f;

            // If rotation is applied, we need to scale down the button to fit within bounds
            float scale = 1f;
            if (rotationAngle != 0)
            {
                double radians = Math.PI * Math.Abs(rotationAngle) / 180.0;
                double cos = Math.Abs(Math.Cos(radians));
                double sin = Math.Abs(Math.Sin(radians));

                // Calculate scale factor to fit rotated content within bounds
                scale = (float)(1.0 / (cos + sin));
            }

            // Apply transformations
            pevent.Graphics.TranslateTransform(centerX, centerY);
            pevent.Graphics.RotateTransform(rotationAngle);
            pevent.Graphics.ScaleTransform(scale, scale);
            pevent.Graphics.TranslateTransform(-centerX, -centerY);

            // Create the rotated path and region
            using (GraphicsPath path = GetQuarterCirclePath(bounds, CornerPosition))
            using (SolidBrush fillBrush = new SolidBrush(this.BackColor))
            using (Pen borderPen = new Pen(borderColor, borderSize))
            {
                // Fill the path
                pevent.Graphics.FillPath(fillBrush, path);

                // Draw border if needed
                if (borderSize > 0)
                    pevent.Graphics.DrawPath(borderPen, path);
            }

            // Draw centered text
            TextRenderer.DrawText(pevent.Graphics, this.Text, this.Font,
                bounds, this.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            // Restore the graphics state
            pevent.Graphics.Restore(state);

            // Create region for hit testing (after restoring graphics state)
            using (GraphicsPath regionPath = GetQuarterCirclePath(bounds, CornerPosition))
            {
                // Apply the same transformation to the region path
                Matrix matrix = new Matrix();
                matrix.Translate(centerX, centerY);
                matrix.Rotate(rotationAngle);
                matrix.Scale(scale, scale);
                matrix.Translate(-centerX, -centerY);
                regionPath.Transform(matrix);

                // Set the region for proper hit testing
                this.Region = new Region(regionPath);
            }
        }

        // Mouse interaction methods
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (!isMouseDown)
            {
                this.BackColor = hoverColor;
                this.Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (!isMouseDown)
            {
                this.BackColor = originalBackColor;
                this.Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                isMouseDown = true;
                this.BackColor = clickColor;
                this.Invalidate();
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
                    this.BackColor = hoverColor;
                }
                else
                {
                    this.BackColor = originalBackColor;
                }
                this.Invalidate();
            }
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            isMouseDown = false;
            this.BackColor = originalBackColor;
            this.Invalidate();
        }
    }
}