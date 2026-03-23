namespace TextExpander
{
    partial class MainForm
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

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtTrigger = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtReplacement = new System.Windows.Forms.TextBox();
            this.btnAddRule = new System.Windows.Forms.Button();
            this.lstRules = new System.Windows.Forms.ListBox();
            this.btnDeleteRule = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btnHelp = new System.Windows.Forms.Button();
            this.btnEditRule = new System.Windows.Forms.Button();
            this.SuspendLayout();
            
            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.label1.Location = new System.Drawing.Point(15, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "触发词：";
            
            // txtTrigger
            this.txtTrigger.BackColor = System.Drawing.Color.White;
            this.txtTrigger.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrigger.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTrigger.Location = new System.Drawing.Point(100, 22);
            this.txtTrigger.Name = "txtTrigger";
            this.txtTrigger.Size = new System.Drawing.Size(300, 26);
            this.txtTrigger.TabIndex = 1;
            
            // label2
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.label2.Location = new System.Drawing.Point(15, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 19);
            this.label2.TabIndex = 2;
            this.label2.Text = "替换为：";
            
            // txtReplacement
            this.txtReplacement.AcceptsReturn = true;
            this.txtReplacement.AcceptsTab = true;
            this.txtReplacement.BackColor = System.Drawing.Color.White;
            this.txtReplacement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReplacement.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReplacement.Location = new System.Drawing.Point(100, 57);
            this.txtReplacement.Multiline = true;
            this.txtReplacement.Name = "txtReplacement";
            this.txtReplacement.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReplacement.Size = new System.Drawing.Size(300, 150);
            this.txtReplacement.TabIndex = 3;
            
            // btnAddRule
            this.btnAddRule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnAddRule.FlatAppearance.BorderSize = 0;
            this.btnAddRule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddRule.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddRule.ForeColor = System.Drawing.Color.White;
            this.btnAddRule.Location = new System.Drawing.Point(420, 57);
            this.btnAddRule.Name = "btnAddRule";
            this.btnAddRule.Size = new System.Drawing.Size(140, 32);
            this.btnAddRule.TabIndex = 4;
            this.btnAddRule.Text = "添加规则";
            this.btnAddRule.UseVisualStyleBackColor = false;
            this.btnAddRule.Click += new System.EventHandler(this.btnAddRule_Click);
            
            // btnEditRule
            this.btnEditRule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(185)))), ((int)(((byte)(0)))));
            this.btnEditRule.FlatAppearance.BorderSize = 0;
            this.btnEditRule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditRule.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEditRule.ForeColor = System.Drawing.Color.White;
            this.btnEditRule.Location = new System.Drawing.Point(420, 280);
            this.btnEditRule.Name = "btnEditRule";
            this.btnEditRule.Size = new System.Drawing.Size(140, 32);
            this.btnEditRule.TabIndex = 9;
            this.btnEditRule.Text = "修改规则";
            this.btnEditRule.UseVisualStyleBackColor = false;
            this.btnEditRule.Click += new System.EventHandler(this.btnEditRule_Click);
            
            // lstRules
            this.lstRules.BackColor = System.Drawing.Color.White;
            this.lstRules.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstRules.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstRules.FormattingEnabled = true;
            this.lstRules.ItemHeight = 23;
            this.lstRules.Location = new System.Drawing.Point(15, 250);
            this.lstRules.Name = "lstRules";
            this.lstRules.Size = new System.Drawing.Size(380, 237);
            this.lstRules.TabIndex = 5;
            
            // btnDeleteRule
            this.btnDeleteRule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnDeleteRule.FlatAppearance.BorderSize = 0;
            this.btnDeleteRule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteRule.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDeleteRule.ForeColor = System.Drawing.Color.White;
            this.btnDeleteRule.Location = new System.Drawing.Point(420, 325);
            this.btnDeleteRule.Name = "btnDeleteRule";
            this.btnDeleteRule.Size = new System.Drawing.Size(140, 32);
            this.btnDeleteRule.TabIndex = 6;
            this.btnDeleteRule.Text = "删除规则";
            this.btnDeleteRule.UseVisualStyleBackColor = false;
            this.btnDeleteRule.Click += new System.EventHandler(this.btnDeleteRule_Click);
            
            // btnHelp
            this.btnHelp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnHelp.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnHelp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnHelp.Location = new System.Drawing.Point(420, 22);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(140, 28);
            this.btnHelp.TabIndex = 8;
            this.btnHelp.Text = "占位符帮助";
            this.btnHelp.UseVisualStyleBackColor = false;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            
            // label3
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label3.Location = new System.Drawing.Point(15, 220);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "当前规则列表";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            
            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(600, 550);
            this.Controls.Add(this.btnEditRule);
            this.Controls.Add(this.btnHelp);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnDeleteRule);
            this.Controls.Add(this.lstRules);
            this.Controls.Add(this.btnAddRule);
            this.Controls.Add(this.txtReplacement);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtTrigger);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            using (var stream = System.Reflection.Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("TextExpander.app.ico"))
            {
                if (stream != null) this.Icon = new System.Drawing.Icon(stream);
            }
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "文本扩展器";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTrigger;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtReplacement;
        private System.Windows.Forms.Button btnAddRule;
        private System.Windows.Forms.ListBox lstRules;
        private System.Windows.Forms.Button btnDeleteRule;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Button btnEditRule;
    }
}