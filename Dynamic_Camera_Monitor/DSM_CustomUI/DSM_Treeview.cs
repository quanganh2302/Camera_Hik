using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Dynamic_Camera_Monitor.DSM_CustomUI
{
    internal class DSM_Treeview : UserControl
    {
        private TreeView treeView;
        private TreeNode _hoveredNode;

        public Image IconExpanderCollapsed { get; set; } = Dynamic_Camera_Monitor.Properties.Resources.icon_arrow_right;
        public Image IconExpanderExpanded { get; set; } = Dynamic_Camera_Monitor.Properties.Resources.icon_arrow_down;
        public Image RootIcon { get; set; } = Dynamic_Camera_Monitor.Properties.Resources.icon_arrow_right;

        private readonly Color _backgroundColor = Color.FromArgb(31, 31, 31);
        private readonly Color _nodeColor = Color.White;
        private readonly Color _selectedNodeColor = Color.FromArgb(65, 66, 67);
        private readonly Color _selectedBackColor = Color.FromArgb(65, 66, 67);
        private readonly Color _selectedTextColor = Color.White;
        private readonly Color _hoverBackColor = Color.FromArgb(65, 66, 67);
        private readonly Color _expanderColor = Color.FromArgb(153, 153, 153);

        public TreeView InnerTreeView => treeView; // Optional: expose TreeView for external use

        public DSM_Treeview()
        {
            InitializeComponent();
            SetupTreeView();
        }

        private void SetupTreeView()
        {
            treeView = new TreeView();
            treeView.Dock = DockStyle.Fill;
            treeView.BorderStyle = BorderStyle.None;
            treeView.BackColor = _backgroundColor;
            treeView.ForeColor = _nodeColor;
            treeView.FullRowSelect = true;
            treeView.HideSelection = false;
            treeView.ShowLines = false;
            treeView.ShowRootLines = false;
            treeView.ShowPlusMinus = true;
            treeView.DrawMode = TreeViewDrawMode.OwnerDrawAll;
            treeView.ItemHeight = 22;

            treeView.DrawNode += DSM_Treeview_DrawNode;
            treeView.MouseMove += DSM_Treeview_MouseMove;
            treeView.MouseLeave += DSM_Treeview_MouseLeave;

            this.Controls.Add(treeView);
        }

        // Public properties to access TreeView functionality
        public TreeNodeCollection Nodes => treeView.Nodes;
        public TreeNode SelectedNode => treeView.SelectedNode;
        public ImageList ImageList
        {
            get => treeView.ImageList;
            set => treeView.ImageList = value;
        }

        // Public methods to access TreeView functionality
        public void ExpandAll() => treeView.ExpandAll();
        public void CollapseAll() => treeView.CollapseAll();
        public TreeNode GetNodeAt(Point pt) => treeView.GetNodeAt(pt);

        // Events - expose the TreeView events
        public event TreeViewCancelEventHandler BeforeExpand
        {
            add => treeView.BeforeExpand += value;
            remove => treeView.BeforeExpand -= value;
        }

        public event TreeViewEventHandler AfterExpand
        {
            add => treeView.AfterExpand += value;
            remove => treeView.AfterExpand -= value;
        }

        public event TreeViewCancelEventHandler BeforeCollapse
        {
            add => treeView.BeforeCollapse += value;
            remove => treeView.BeforeCollapse -= value;
        }

        public event TreeViewEventHandler AfterCollapse
        {
            add => treeView.AfterCollapse += value;
            remove => treeView.AfterCollapse -= value;
        }

        public event TreeViewCancelEventHandler BeforeSelect
        {
            add => treeView.BeforeSelect += value;
            remove => treeView.BeforeSelect -= value;
        }

        public event TreeViewEventHandler AfterSelect
        {
            add => treeView.AfterSelect += value;
            remove => treeView.AfterSelect -= value;
        }

        public event TreeNodeMouseClickEventHandler NodeMouseClick
        {
            add => treeView.NodeMouseClick += value;
            remove => treeView.NodeMouseClick -= value;
        }

        public event TreeNodeMouseClickEventHandler NodeMouseDoubleClick
        {
            add => treeView.NodeMouseDoubleClick += value;
            remove => treeView.NodeMouseDoubleClick -= value;
        }

        private void DSM_Treeview_MouseMove(object sender, MouseEventArgs e)
        {
            TreeNode node = treeView.GetNodeAt(e.Location);
            if (node != _hoveredNode)
            {
                _hoveredNode = node;
                treeView.Invalidate();
            }
        }

        private void DSM_Treeview_MouseLeave(object sender, EventArgs e)
        {
            if (_hoveredNode != null)
            {
                _hoveredNode = null;
                treeView.Invalidate();
            }
        }
        private Font _boldFont;

        private void DSM_Treeview_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            // C# 7.3 compatible: lazy init _boldFont
            if (_boldFont == null)
            {
                _boldFont = new Font(treeView.Font, FontStyle.Bold);
            }

            Rectangle bounds = e.Bounds;
            Rectangle expanderBounds = new Rectangle(bounds.Left - 20, bounds.Top + 8, 10, 10);
            Rectangle iconBounds = new Rectangle(bounds.Left + 2, bounds.Top + 5, 12, 12);
            Rectangle textBounds = new Rectangle(iconBounds.Right + 4, bounds.Top,
                                                 bounds.Width - iconBounds.Right - 4, bounds.Height);

            // Determine background color
            Color backColor = _backgroundColor;
            if ((e.State & TreeNodeStates.Selected) == TreeNodeStates.Selected)
                backColor = _selectedBackColor;
            else if (e.Node == _hoveredNode)
                backColor = _hoverBackColor;

            using (SolidBrush backBrush = new SolidBrush(backColor))
                e.Graphics.FillRectangle(backBrush, bounds);

            // Draw expander icon (for nodes with children and not leaf-level)
            if (e.Node.Nodes.Count > 0 && e.Node.Level <= 1)
            {
                DrawExpanderIcon(e.Graphics, expanderBounds, e.Node.IsExpanded);
            }

            // Draw node icon
            DrawNodeIcon(e.Graphics, iconBounds, e.Node);

            // Set text color and font
            Color textColor = ((e.State & TreeNodeStates.Selected) == TreeNodeStates.Selected)
                                ? _selectedTextColor
                                : _nodeColor;

            Font font = e.Node.Level == 0 ? _boldFont : treeView.Font;

            // Draw node text
            TextRenderer.DrawText(e.Graphics, e.Node.Text, font, textBounds,
                                  textColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

            // Draw focus rectangle
            if ((e.State & TreeNodeStates.Focused) == TreeNodeStates.Focused)
            {
                using (Pen focusPen = new Pen(Color.FromArgb(100, _selectedNodeColor)))
                    e.Graphics.DrawRectangle(focusPen, bounds);
            }
        }


        private void DrawExpanderIcon(Graphics g, Rectangle bounds, bool isExpanded)
        {
            Image icon = isExpanded ? IconExpanderExpanded : IconExpanderCollapsed;
            if (icon != null)
            {
                g.DrawImage(icon, bounds.X, bounds.Y, bounds.Width, bounds.Height);
            }
        }

        private void DrawNodeIcon(Graphics g, Rectangle bounds, TreeNode node)
        {
            bool isExpanded = node.IsExpanded;
            bool hasChildren = node.Nodes.Count > 0;

            // For root nodes, use the expander icons if they have children
            if (node.Parent == null && hasChildren)
            {
                Image rootIcon = isExpanded ? IconExpanderExpanded : IconExpanderCollapsed;
                if (rootIcon != null)
                {
                    g.DrawImage(rootIcon, bounds);
                    return;
                }
            }
            // For root nodes without children, use the default RootIcon
            else if (node.Parent == null && RootIcon != null)
            {
                g.DrawImage(RootIcon, bounds);
                return;
            }

            // For non-root nodes
            if (hasChildren)
            {
                if (isExpanded) DrawFolderOpenIcon(g, bounds);
                else DrawFolderClosedIcon(g, bounds);
            }
            else
            {
                DrawDeviceIcon(g, bounds);
            }
        }

        private void DrawFolderClosedIcon(Graphics g, Rectangle bounds)
        {

            //using (SolidBrush folderBrush = new SolidBrush(Color.FromArgb(255, 205, 84)))
            //{
            //    Point[] folderPoints = {
            //        new Point(bounds.X + 2, bounds.Y + 5),
            //        new Point(bounds.X + 6, bounds.Y + 5),
            //        new Point(bounds.X + 8, bounds.Y + 3),
            //        new Point(bounds.X + 14, bounds.Y + 3),
            //        new Point(bounds.X + 14, bounds.Y + 13),
            //        new Point(bounds.X + 2, bounds.Y + 13)
            //    };
            //    g.FillPolygon(folderBrush, folderPoints);

            //    using (Pen folderPen = new Pen(Color.FromArgb(200, 165, 44)))
            //        g.DrawPolygon(folderPen, folderPoints);
            //}
            Image icon = IconExpanderCollapsed;
            if (icon != null)
            {
                g.DrawImage(icon, bounds.X, bounds.Y, bounds.Width, bounds.Height);
            }
        }

        private void DrawFolderOpenIcon(Graphics g, Rectangle bounds)
        {
            //using (SolidBrush folderBrush = new SolidBrush(Color.FromArgb(255, 205, 84)))
            //{
            //    Point[] folderPoints = {
            //        new Point(bounds.X + 2, bounds.Y + 5),
            //        new Point(bounds.X + 6, bounds.Y + 5),
            //        new Point(bounds.X + 8, bounds.Y + 3),
            //        new Point(bounds.X + 14, bounds.Y + 3),
            //        new Point(bounds.X + 14, bounds.Y + 8),
            //        new Point(bounds.X + 12, bounds.Y + 10),
            //        new Point(bounds.X + 4, bounds.Y + 10),
            //        new Point(bounds.X + 2, bounds.Y + 8)
            //    };
            //    g.FillPolygon(folderBrush, folderPoints);

            //    using (Pen folderPen = new Pen(Color.FromArgb(200, 165, 44)))
            //        g.DrawPolygon(folderPen, folderPoints);
            //}
            Image icon = IconExpanderExpanded;
            if (icon != null)
            {
                g.DrawImage(icon, bounds.X, bounds.Y, bounds.Width, bounds.Height);
            }
        }

        private void DrawDeviceIcon(Graphics g, Rectangle bounds)
        {
            //using (SolidBrush deviceBrush = new SolidBrush(Color.FromArgb(100, 149, 237)))
            //{
            //    Rectangle deviceRect = new Rectangle(bounds.X + 3, bounds.Y + 4, 10, 8);
            //    g.FillRectangle(deviceBrush, deviceRect);

            //    using (Pen devicePen = new Pen(Color.FromArgb(70, 119, 207)))
            //    {
            //        g.DrawRectangle(devicePen, deviceRect);

            //        g.DrawLine(devicePen, bounds.X + 1, bounds.Y + 6, bounds.X + 3, bounds.Y + 6);
            //        g.DrawLine(devicePen, bounds.X + 1, bounds.Y + 8, bounds.X + 3, bounds.Y + 8);
            //        g.DrawLine(devicePen, bounds.X + 1, bounds.Y + 10, bounds.X + 3, bounds.Y + 10);

            //        g.DrawLine(devicePen, bounds.X + 13, bounds.Y + 6, bounds.X + 15, bounds.Y + 6);
            //        g.DrawLine(devicePen, bounds.X + 13, bounds.Y + 8, bounds.X + 15, bounds.Y + 8);
            //        g.DrawLine(devicePen, bounds.X + 13, bounds.Y + 10, bounds.X + 15, bounds.Y + 10);
            //    }
            //}
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // DSM_Treeview
            // 
            this.BackColor = _backgroundColor;
            this.Size = new Size(300, 400);
            this.ResumeLayout(false);
        }
    }
}