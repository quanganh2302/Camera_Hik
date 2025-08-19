namespace Dynamic_Camera_Monitor.DSM_CustomUI
{
    partial class DSM_Card
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.PnlLine = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // PnlLine
            // 
            this.PnlLine.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.PnlLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PnlLine.Location = new System.Drawing.Point(0, 32);
            this.PnlLine.Margin = new System.Windows.Forms.Padding(0);
            this.PnlLine.Name = "PnlLine";
            this.PnlLine.Size = new System.Drawing.Size(518, 1);
            this.PnlLine.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Left;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // DSM_Card
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.PnlLine);
            this.Name = "DSM_Card";
            this.Size = new System.Drawing.Size(518, 33);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel PnlLine;
        private System.Windows.Forms.Label label1;
    }
}
