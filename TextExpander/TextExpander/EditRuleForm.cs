using System;
using System.Windows.Forms;

namespace TextExpander
{
    public class EditRuleForm : Form
    {
        private Label label1;
        private TextBox txtTrigger;
        private Label label2;
        private TextBox txtReplacement;
        private Button btnSave;
        private Button btnCancel;
        private Label label3;

        public string RuleTrigger { get; private set; }
        public string RuleReplacement { get; private set; }

        public EditRuleForm(string trigger, string replacement)
        {
            RuleTrigger = trigger;
            RuleReplacement = replacement;
            
            // 创建控件
            label1 = new Label();
            txtTrigger = new TextBox();
            label2 = new Label();
            txtReplacement = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            label3 = new Label();
            
            // 设置标签
            label1.Text = "触发词：";
            label1.Location = new System.Drawing.Point(15, 25);
            label1.AutoSize = true;
            
            label2.Text = "替换为：";
            label2.Location = new System.Drawing.Point(15, 60);
            label2.AutoSize = true;
            
            label3.Text = "提示：支持时间占位符，如 {yyyy-MM-dd}";
            label3.Location = new System.Drawing.Point(97, 310);
            label3.AutoSize = true;
            label3.ForeColor = System.Drawing.Color.Gray;
            
            // 设置文本框
            txtTrigger.Text = trigger;
            txtTrigger.Location = new System.Drawing.Point(100, 22);
            txtTrigger.Size = new System.Drawing.Size(450, 26);
            
            txtReplacement.Text = replacement;
            txtReplacement.Location = new System.Drawing.Point(100, 57);
            txtReplacement.Size = new System.Drawing.Size(450, 250);
            txtReplacement.Multiline = true;
            txtReplacement.ScrollBars = ScrollBars.Vertical;
            txtReplacement.AcceptsReturn = true;
            txtReplacement.AcceptsTab = true;
            
            // 设置按钮
            btnSave.Text = "保存修改";
            btnSave.Location = new System.Drawing.Point(100, 330);
            btnSave.Size = new System.Drawing.Size(140, 32);
            btnSave.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += BtnSave_Click;
            
            btnCancel.Text = "取消";
            btnCancel.Location = new System.Drawing.Point(410, 330);
            btnCancel.Size = new System.Drawing.Size(140, 32);
            btnCancel.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Click += BtnCancel_Click;
            
            // 设置窗体
            this.Text = "编辑规则";
            this.Size = new System.Drawing.Size(600, 440);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            
            // 添加控件
            this.Controls.Add(label1);
            this.Controls.Add(txtTrigger);
            this.Controls.Add(label2);
            this.Controls.Add(txtReplacement);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
            this.Controls.Add(label3);
        }

        void BtnSave_Click(object sender, EventArgs e)
        {
            string trigger = txtTrigger.Text.Trim();
            
            if (string.IsNullOrEmpty(trigger))
            {
                MessageBox.Show("触发词不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            RuleTrigger = trigger;
            RuleReplacement = txtReplacement.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
