namespace BattlefieldCSharp.Controls
{
    partial class InitiativeBar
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
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            flpTiles = new FlowLayoutPanel();
            btnEndTurn = new Button();
            tipEndTurn = new ToolTip(components);
            flpTiles.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(165, 171, 183);
            lblTitle.Location = new Point(14, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1000, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "INITIATIVE";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnEndTurn
            // 
            btnEndTurn.BackColor = Color.FromArgb(38, 42, 51);
            btnEndTurn.Cursor = Cursors.Hand;
            btnEndTurn.FlatAppearance.BorderColor = Color.FromArgb(70, 76, 88);
            btnEndTurn.FlatAppearance.BorderSize = 1;
            btnEndTurn.FlatAppearance.MouseDownBackColor = Color.FromArgb(52, 58, 70);
            btnEndTurn.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 53, 64);
            btnEndTurn.FlatStyle = FlatStyle.Flat;
            btnEndTurn.ForeColor = Color.White;
            btnEndTurn.Margin = new Padding(18, 0, 0, 0);
            btnEndTurn.Name = "btnEndTurn";
            btnEndTurn.Size = new Size(72, 72);
            btnEndTurn.TabIndex = 2;
            btnEndTurn.Text = "";
            btnEndTurn.UseVisualStyleBackColor = false;
            btnEndTurn.Click += btnEndTurn_Click;
            btnEndTurn.Paint += btnEndTurn_Paint;
            // 
            // flpTiles
            // 
            flpTiles.AutoSize = true;
            flpTiles.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpTiles.BackColor = Color.Transparent;
            flpTiles.Controls.Add(btnEndTurn);
            flpTiles.Dock = DockStyle.Fill;
            flpTiles.FlowDirection = FlowDirection.LeftToRight;
            flpTiles.Location = new Point(14, 30);
            flpTiles.Name = "flpTiles";
            flpTiles.Padding = new Padding(0, 6, 0, 0);
            flpTiles.Size = new Size(1000, 78);
            flpTiles.TabIndex = 1;
            flpTiles.WrapContents = false;
            // 
            // tipEndTurn
            // 
            tipEndTurn.SetToolTip(btnEndTurn, "End turn");
            // 
            // InitiativeBar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(27, 30, 37);
            Controls.Add(flpTiles);
            Controls.Add(lblTitle);
            ForeColor = Color.White;
            Name = "InitiativeBar";
            Padding = new Padding(14, 10, 14, 12);
            Size = new Size(1028, 130);
            flpTiles.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel flpTiles;
        private System.Windows.Forms.Button btnEndTurn;
        private System.Windows.Forms.ToolTip tipEndTurn;
    }
}
