namespace Tiny_Compiler
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblSource = new System.Windows.Forms.Label();
            this.lblTokens = new System.Windows.Forms.Label();
            this.lblTree = new System.Windows.Forms.Label();
            this.lblErrors = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtSource = new System.Windows.Forms.TextBox();
            this.txtErrors = new System.Windows.Forms.TextBox();
            this.dgvTokens = new System.Windows.Forms.DataGridView();
            this.ColumnLexeme = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnTokenClass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnLine = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.treeParse = new System.Windows.Forms.TreeView();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnCompile = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTokens)).BeginInit();
            this.SuspendLayout();
            //
            // lblSource
            //
            this.lblSource.AutoSize = true;
            this.lblSource.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSource.Location = new System.Drawing.Point(12, 9);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(101, 17);
            this.lblSource.TabIndex = 0;
            this.lblSource.Text = "Tiny source code";
            //
            // txtSource
            //
            this.txtSource.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.txtSource.Location = new System.Drawing.Point(12, 30);
            this.txtSource.Multiline = true;
            this.txtSource.Name = "txtSource";
            this.txtSource.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtSource.Size = new System.Drawing.Size(330, 520);
            this.txtSource.TabIndex = 1;
            this.txtSource.WordWrap = false;
            //
            // lblTokens
            //
            this.lblTokens.AutoSize = true;
            this.lblTokens.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTokens.Location = new System.Drawing.Point(355, 9);
            this.lblTokens.Name = "lblTokens";
            this.lblTokens.Size = new System.Drawing.Size(88, 17);
            this.lblTokens.TabIndex = 2;
            this.lblTokens.Text = "Token stream";
            //
            // dgvTokens
            //
            this.dgvTokens.AllowUserToAddRows = false;
            this.dgvTokens.AllowUserToDeleteRows = false;
            this.dgvTokens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTokens.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnLexeme,
            this.ColumnTokenClass,
            this.ColumnLine});
            this.dgvTokens.Location = new System.Drawing.Point(355, 30);
            this.dgvTokens.Name = "dgvTokens";
            this.dgvTokens.ReadOnly = true;
            this.dgvTokens.RowHeadersVisible = false;
            this.dgvTokens.RowTemplate.Height = 24;
            this.dgvTokens.Size = new System.Drawing.Size(300, 520);
            this.dgvTokens.TabIndex = 3;
            //
            // ColumnLexeme
            //
            this.ColumnLexeme.HeaderText = "Lexeme";
            this.ColumnLexeme.Name = "ColumnLexeme";
            this.ColumnLexeme.ReadOnly = true;
            this.ColumnLexeme.Width = 95;
            //
            // ColumnTokenClass
            //
            this.ColumnTokenClass.HeaderText = "Token Class";
            this.ColumnTokenClass.Name = "ColumnTokenClass";
            this.ColumnTokenClass.ReadOnly = true;
            this.ColumnTokenClass.Width = 130;
            //
            // ColumnLine
            //
            this.ColumnLine.HeaderText = "Line";
            this.ColumnLine.Name = "ColumnLine";
            this.ColumnLine.ReadOnly = true;
            this.ColumnLine.Width = 50;
            //
            // lblTree
            //
            this.lblTree.AutoSize = true;
            this.lblTree.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTree.Location = new System.Drawing.Point(668, 9);
            this.lblTree.Name = "lblTree";
            this.lblTree.Size = new System.Drawing.Size(69, 17);
            this.lblTree.TabIndex = 4;
            this.lblTree.Text = "Parse tree";
            //
            // treeParse
            //
            this.treeParse.Location = new System.Drawing.Point(668, 30);
            this.treeParse.Name = "treeParse";
            this.treeParse.Size = new System.Drawing.Size(460, 360);
            this.treeParse.TabIndex = 5;
            //
            // lblErrors
            //
            this.lblErrors.AutoSize = true;
            this.lblErrors.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblErrors.Location = new System.Drawing.Point(668, 400);
            this.lblErrors.Name = "lblErrors";
            this.lblErrors.Size = new System.Drawing.Size(63, 17);
            this.lblErrors.TabIndex = 6;
            this.lblErrors.Text = "Error list";
            //
            // txtErrors
            //
            this.txtErrors.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtErrors.ForeColor = System.Drawing.Color.Firebrick;
            this.txtErrors.Location = new System.Drawing.Point(668, 421);
            this.txtErrors.Multiline = true;
            this.txtErrors.Name = "txtErrors";
            this.txtErrors.ReadOnly = true;
            this.txtErrors.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtErrors.Size = new System.Drawing.Size(460, 129);
            this.txtErrors.TabIndex = 7;
            this.txtErrors.WordWrap = false;
            //
            // btnOpen
            //
            this.btnOpen.Location = new System.Drawing.Point(12, 560);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(100, 34);
            this.btnOpen.TabIndex = 8;
            this.btnOpen.Text = "Open File...";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            //
            // btnCompile
            //
            this.btnCompile.Location = new System.Drawing.Point(120, 560);
            this.btnCompile.Name = "btnCompile";
            this.btnCompile.Size = new System.Drawing.Size(120, 34);
            this.btnCompile.TabIndex = 9;
            this.btnCompile.Text = "Compile !";
            this.btnCompile.UseVisualStyleBackColor = true;
            this.btnCompile.Click += new System.EventHandler(this.btnCompile_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(248, 560);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(94, 34);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Clear All";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(355, 570);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 17);
            this.lblStatus.TabIndex = 11;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1140, 606);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCompile);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.txtErrors);
            this.Controls.Add(this.lblErrors);
            this.Controls.Add(this.treeParse);
            this.Controls.Add(this.lblTree);
            this.Controls.Add(this.dgvTokens);
            this.Controls.Add(this.lblTokens);
            this.Controls.Add(this.txtSource);
            this.Controls.Add(this.lblSource);
            this.Name = "Form1";
            this.Text = "Tiny Compiler - Scanner and Parser";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTokens)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.Label lblTokens;
        private System.Windows.Forms.Label lblTree;
        private System.Windows.Forms.Label lblErrors;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtSource;
        private System.Windows.Forms.TextBox txtErrors;
        private System.Windows.Forms.DataGridView dgvTokens;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnLexeme;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnTokenClass;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnLine;
        private System.Windows.Forms.TreeView treeParse;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnCompile;
        private System.Windows.Forms.Button btnClear;
    }
}
