using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.IO;
using System.Runtime.InteropServices;

namespace TextExpander
{
    public partial class MainForm : Form
    {
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private KeyboardHook keyboardHook;
        private List<ExpansionRule> rules;
        private const string ConfigFileName = "rules.json";
        private StringBuilder inputBuffer = new StringBuilder();
        private bool isSending = false;  // 正在发送模拟按键时，忽略钩子回调
        private DateTime lastKeyTime = DateTime.Now;
        private const int BufferTimeoutMs = 2000;

        public MainForm()
        {
            InitializeComponent();
            InitializeTrayIcon();
            LoadRules();
            
            Debug.WriteLine("=== 文本扩展器启动 ===");
            Debug.WriteLine($"已加载 {rules.Count} 条规则");
            foreach (var rule in rules)
            {
                Debug.WriteLine($"  - {rule.Trigger} → {rule.Replacement}");
            }
            
            keyboardHook = new KeyboardHook();
            keyboardHook.KeyPressed += KeyboardHook_KeyPressed;
            keyboardHook.Start();
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
            
            Debug.WriteLine("键盘钩子已启动，等待输入...");
        }

        private void InitializeTrayIcon()
        {
            trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add("配置规则", null, OnConfigure);
            trayMenu.Items.Add("退出", null, OnExit);

            trayIcon = new NotifyIcon();
            trayIcon.Text = "文本扩展器";
            using (var stream = System.Reflection.Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("TextExpander.app.ico"))
            {
                if (stream != null) trayIcon.Icon = new System.Drawing.Icon(stream);
                else trayIcon.Icon = SystemIcons.Application;
            }
            trayIcon.ContextMenuStrip = trayMenu;
            trayIcon.Visible = true;
            trayIcon.DoubleClick += OnConfigure;
        }

        private void LoadRules()
        {
            try
            {
                if (File.Exists(ConfigFileName))
                {
                    string json = File.ReadAllText(ConfigFileName);
                    rules = JsonConvert.DeserializeObject<List<ExpansionRule>>(json);
                }
                else
                {
                    rules = new List<ExpansionRule>();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading rules: {ex.Message}");
                MessageBox.Show($"加载规则失败: {ex.Message}\n将使用默认规则。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                rules = new List<ExpansionRule>();
            }
        }

        private void SaveRules()
        {
            try
            {
                string json = JsonConvert.SerializeObject(rules, Formatting.Indented);
                File.WriteAllText(ConfigFileName, json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saving rules: {ex.Message}");
                MessageBox.Show($"保存规则失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KeyboardHook_KeyPressed(object sender, KeyPressedEventArgs e)
        {
            // 正在发送模拟按键时，忽略所有回调，防止递归触发
            if (isSending) return;

            try
            {
                Debug.WriteLine($"Key pressed: {e.KeyCode}, Buffer: '{inputBuffer}'");
                
                if ((DateTime.Now - lastKeyTime).TotalMilliseconds > BufferTimeoutMs)
                {
                    inputBuffer.Clear();
                    Debug.WriteLine("Buffer cleared due to timeout");
                }
                lastKeyTime = DateTime.Now;

                if (e.KeyCode == Keys.Back)
                {
                    if (inputBuffer.Length > 0)
                    {
                        inputBuffer.Length--;
                        Debug.WriteLine($"Backspace, new buffer: '{inputBuffer}'");
                    }
                }
                else if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Tab)
                {
                    string input = inputBuffer.ToString();
                    Debug.WriteLine($"Separator pressed, checking input: '{input}'");
                    
                    if (CheckAndReplace(input))
                    {
                        Debug.WriteLine("Replacement done, deleting separator");
                        inputBuffer.Clear();
                        // 不拦截空格，让分隔符留在输入框
                        // ReplaceText里会退格删掉trigger，然后发替换内容
                        // 最后补发一个退格把多余的分隔符删掉
                        e.Handled = false;
                    }
                    else
                    {
                        Debug.WriteLine("No match, clearing buffer");
                        inputBuffer.Clear();
                        // 没有匹配，不阻止按键，让系统正常处理
                        e.Handled = false;
                    }
                }
                else if (e.KeyCode == Keys.Enter)
                {
                    // 回车不触发替换，只清空缓冲区
                    Debug.WriteLine("Enter pressed, clearing buffer");
                    inputBuffer.Clear();
                }
                else if (e.KeyCode == Keys.A && Control.ModifierKeys == Keys.Control)
                {
                    // Ctrl+A 全选：清空缓冲区，因为选中的文本会被替换
                    Debug.WriteLine("Ctrl+A pressed, clearing buffer");
                    inputBuffer.Clear();
                }
                else if (e.KeyCode == Keys.Home || e.KeyCode == Keys.End || 
                         e.KeyCode == Keys.PageUp || e.KeyCode == Keys.PageDown)
                {
                    // 导航键：清空缓冲区
                    Debug.WriteLine($"Navigation key {e.KeyCode} pressed, clearing buffer");
                    inputBuffer.Clear();
                }
                else if ((e.KeyCode >= Keys.A && e.KeyCode <= Keys.Z) && Control.ModifierKeys == Keys.Shift)
                {
                    // Shift+字母（大写）：添加到缓冲区
                    char c = (char)e.KeyCode;
                    inputBuffer.Append(c);
                    Debug.WriteLine($"Shift+Letter '{c}', buffer: '{inputBuffer}'");
                }
                else if (IsCharKey(e.KeyCode))
                {
                    char c = GetCharFromKey(e.KeyCode);
                    if (c != '\0')  // 确保字符有效
                    {
                        inputBuffer.Append(c);
                        Debug.WriteLine($"Added char '{c}', buffer: '{inputBuffer}'");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ERROR in KeyboardHook_KeyPressed: {ex.Message}\n{ex.StackTrace}");
                // 记录错误但不阻止程序继续运行
                inputBuffer.Clear();  // 清空缓冲区以防万一
                e.Handled = false;    // 确保按键不被阻止
            }
        }

        private bool IsCharKey(Keys key)
        {
            // 字母和数字
            if ((key >= Keys.A && key <= Keys.Z) || (key >= Keys.D0 && key <= Keys.D9))
                return true;
            
            // 数字键盘
            if (key >= Keys.NumPad0 && key <= Keys.NumPad9)
                return true;
            
            // 支持的符号键（兼容不同键盘布局）
            Keys[] supportedKeys = new Keys[] 
            {
                Keys.OemMinus, Keys.OemOpenBrackets, Keys.OemCloseBrackets,
                Keys.OemPipe, Keys.OemSemicolon, Keys.OemQuotes, Keys.Oemcomma,
                Keys.OemPeriod, Keys.OemQuestion, Keys.Oemtilde, Keys.Space,
                Keys.Subtract, Keys.Add, Keys.Multiply, Keys.Divide,
                Keys.OemBackslash, Keys.Oem102
                // 注意：OemPlus 在某些键盘布局中不存在，使用 OemMinus 替代等号
            };
            
            return Array.Exists(supportedKeys, k => k == key);
        }

        private char GetCharFromKey(Keys key)
        {
            // 字母
            if (key >= Keys.A && key <= Keys.Z)
                return (char)key;
            
            // 主键盘数字
            if (key >= Keys.D0 && key <= Keys.D9)
                return (char)('0' + (key - Keys.D0));
            
            // 数字键盘
            if (key >= Keys.NumPad0 && key <= Keys.NumPad9)
                return (char)('0' + (key - Keys.NumPad0));
            
            // 符号映射（兼容不同键盘布局）
            Dictionary<Keys, char> symbolMap = new Dictionary<Keys, char>
            {
                { Keys.OemMinus, '-' },
                { Keys.OemOpenBrackets, '[' },
                { Keys.OemCloseBrackets, ']' },
                { Keys.OemPipe, '\\' },
                { Keys.OemSemicolon, ';' },
                { Keys.OemQuotes, '\'' },
                { Keys.Oemcomma, ',' },
                { Keys.OemPeriod, '.' },
                { Keys.OemQuestion, '/' },
                { Keys.Oemtilde, '`' },
                { Keys.Subtract, '-' },
                { Keys.Add, '+' },
                { Keys.Multiply, '*' },
                { Keys.Divide, '/' },
                { Keys.OemBackslash, '\\' },
                { Keys.Oem102, '\\' },
                { Keys.Space, ' ' }
                // 注意：OemPlus 在某些键盘布局中不存在
                // 等号(=)可以通过 Keys.OemMinus 或其他方式处理
            };
            
            if (symbolMap.ContainsKey(key))
                return symbolMap[key];
            
            return '\0';
        }

        private bool CheckAndReplace(string input)
        {
            try
            {
                if (string.IsNullOrEmpty(input))
                    return false;

                // 防止缓冲区过大
                if (input.Length > 100)
                {
                    Debug.WriteLine($"Input too long ({input.Length} chars), clearing buffer");
                    inputBuffer.Clear();
                    return false;
                }

                foreach (var rule in rules)
                {
                    if (rule != null && !string.IsNullOrEmpty(rule.Trigger))
                    {
                        if (string.Equals(input, rule.Trigger, StringComparison.OrdinalIgnoreCase))
                        {
                            Debug.WriteLine($"Exact match found! Trigger: '{rule.Trigger}', Replacement: '{rule.Replacement}'");
                            ReplaceText(rule.Trigger, rule.Replacement);
                            return true;
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ERROR in CheckAndReplace: {ex.Message}\n{ex.StackTrace}");
                return false;
            }
        }

        private void ReplaceText(string trigger, string replacement)
        {
            try
            {
                isSending = true;

                // 替换时间占位符
                string finalReplacement = DateTimePlaceholder.ReplacePlaceholders(replacement);
                Debug.WriteLine($"Replacing '{trigger}' with {finalReplacement.Length} chars");

                // 保存当前剪贴板内容
                string originalClipboard = "";
                bool hadClipboardContent = false;
                try
                {
                    if (Clipboard.ContainsText())
                    {
                        originalClipboard = Clipboard.GetText();
                        hadClipboardContent = true;
                    }
                }
                catch { }

                // 将替换文本放入剪贴板
                Clipboard.SetText(finalReplacement);

                // Ctrl+A 全选当前输入的内容（trigger + 刚输入的空格/tab）
                SendKeys.SendWait("^a");
                System.Threading.Thread.Sleep(30);

                // Ctrl+V 粘贴替换文本（替换掉选中的内容）
                SendKeys.SendWait("^v");
                System.Threading.Thread.Sleep(30);

                // 恢复原始剪贴板内容
                if (hadClipboardContent)
                {
                    Clipboard.SetText(originalClipboard);
                }
                else
                {
                    try { Clipboard.Clear(); } catch { }
                }

                Debug.WriteLine("Replacement complete");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ERROR in ReplaceText: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"文本替换失败: {ex.Message}\n\n触发词: {trigger}\n替换内容长度: {replacement.Length}", 
                    "替换错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isSending = false;
            }
        }

        private void SendLargeTextViaClipboard(string text)
        {
            // 废弃：全部替换已改用ReplaceText中的剪贴板逻辑
        }

        private void OnConfigure(object sender, EventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.ShowInTaskbar = true;
        }

        private void OnExit(object sender, EventArgs e)
        {
            keyboardHook.Stop();
            trayIcon.Visible = false;
            Application.Exit();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.WindowState = FormWindowState.Minimized;
                this.ShowInTaskbar = false;
            }
            base.OnFormClosing(e);
        }

        private void btnAddRule_Click(object sender, EventArgs e)
        {
            try
            {
                string trigger = txtTrigger.Text.Trim();
                string replacement = txtReplacement.Text;

                if (!string.IsNullOrEmpty(trigger) && !string.IsNullOrEmpty(replacement))
                {
                    rules.Add(new ExpansionRule { Trigger = trigger, Replacement = replacement });
                    SaveRules();
                    RefreshRulesList();
                    txtTrigger.Clear();
                    txtReplacement.Clear();
                    MessageBox.Show("规则添加成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("触发词和替换内容不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error adding rule: {ex.Message}");
                MessageBox.Show($"添加规则失败: {ex.Message}\n\n详细信息:\n{ex.StackTrace}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditRule_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstRules.SelectedItem != null)
                {
                    ExpansionRule selectedRule = (ExpansionRule)lstRules.SelectedItem;
                    
                    // 创建编辑窗口并传入当前规则
                    EditRuleForm editForm = new EditRuleForm(selectedRule.Trigger, selectedRule.Replacement);
                    
                    // 显示模式窗口
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        selectedRule.Trigger = editForm.RuleTrigger;
                        selectedRule.Replacement = editForm.RuleReplacement;
                        
                        SaveRules();
                        RefreshRulesList();
                        
                        MessageBox.Show("规则修改成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("请选择要修改的规则！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error editing rule: {ex.Message}");
                MessageBox.Show($"修改规则失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteRule_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstRules.SelectedItem != null)
                {
                    ExpansionRule rule = (ExpansionRule)lstRules.SelectedItem;
                    rules.Remove(rule);
                    SaveRules();
                    RefreshRulesList();
                    MessageBox.Show("规则删除成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("请选择要删除的规则！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error deleting rule: {ex.Message}");
                MessageBox.Show($"删除规则失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshRulesList()
        {
            lstRules.DataSource = null;
            lstRules.DataSource = rules;
            lstRules.DisplayMember = "DisplayText";
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            string helpText = DateTimePlaceholder.GetHelpText();
            MessageBox.Show(helpText, "时间占位符帮助", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshRulesList();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // 标签点击事件（可扩展功能）
        }
    }

    public class ExpansionRule
    {
        public string Trigger { get; set; }
        public string Replacement { get; set; }
        
        public string DisplayText
        {
            get { return $"{Trigger} → {Replacement}"; }
        }
    }
}