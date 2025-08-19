using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dynamic_Camera_Monitor.DSM_CustomUI
{
    public partial class DSM_Card : UserControl
    {
        private Color _lineCol = Color.Orange;
        private Color _hoverLineCol = Color.Orange;
        private Color _backColor = Color.Gray;
        private Color _hoverBackColor = Color.SteelBlue;
        private Color _textColor = Color.White;
        public DSM_Card()
        {
            InitializeComponent();
        }
    }
}
