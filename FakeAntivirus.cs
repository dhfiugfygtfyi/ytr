using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FakeAntivirus
{
    internal class MainForm : Form
    {
        private const int ScanDurationMs = 5000;

        private static readonly int[] StepAt = { 4, 24, 49, 74, 92 };
        private static readonly string[] StepText =
        {
            "Проверка системных файлов…",
            "Проверка реестра…",
            "Проверка автозагрузки…",
            "Проверка временных файлов…",
            "Анализ результатов…"
        };
        private static readonly string[] StepLog =
        {
            "Сканирование: C:\\Windows\\System32",
            "Сканирование: реестр Windows",
            "Сканирование: автозагрузка",
            "Сканирование: %TEMP%",
            "Сравнение с базой сигнатур"
        };

        private readonly Color accent = Color.FromArgb(56, 217, 150);
        private readonly Color danger = Color.FromArgb(255, 93, 93);
        private readonly Color muted = Color.FromArgb(143, 166, 196);

        private ProgressBar bar;
        private Label percentLabel;
        private Label statusLabel;
        private RichTextBox logBox;
        private Button scanButton;
        private Button removeButton;
        private Timer timer;
        private Stopwatch stopwatch;
        private bool scanning;
        private int lastStep;

        public MainForm()
        {
            Text = "Фейковый антивирус";
            ClientSize = new Size(700, 480);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(11, 18, 32);
            ForeColor = Color.FromArgb(230, 241, 255);
            Font = new Font("Segoe UI", 9f);

            Label title = new Label();
            title.Text = "ФЕЙКОВЫЙ АНТИВИРУС";
            title.Font = new Font("Segoe UI", 20f, FontStyle.Bold);
            title.ForeColor = accent;
            title.AutoSize = true;
            title.Location = new Point(28, 22);
            Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Демонстрационная программа · v1.0";
            subtitle.ForeColor = muted;
            subtitle.AutoSize = true;
            subtitle.Location = new Point(30, 62);
            Controls.Add(subtitle);

            statusLabel = new Label();
            statusLabel.Text = "Готов к проверке";
            statusLabel.ForeColor = muted;
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(28, 108);
            Controls.Add(statusLabel);

            percentLabel = new Label();
            percentLabel.Text = "0%";
            percentLabel.ForeColor = accent;
            percentLabel.Font = new Font("Consolas", 11f, FontStyle.Bold);
            percentLabel.Size = new Size(70, 24);
            percentLabel.Location = new Point(600, 104);
            percentLabel.TextAlign = ContentAlignment.MiddleRight;
            Controls.Add(percentLabel);

            bar = new ProgressBar();
            bar.Minimum = 0;
            bar.Maximum = 100;
            bar.Value = 0;
            bar.Style = ProgressBarStyle.Blocks;
            bar.Location = new Point(28, 138);
            bar.Size = new Size(644, 26);
            Controls.Add(bar);

            logBox = new RichTextBox();
            logBox.Location = new Point(28, 186);
            logBox.Size = new Size(644, 158);
            logBox.ReadOnly = true;
            logBox.BorderStyle = BorderStyle.None;
            logBox.BackColor = Color.FromArgb(10, 20, 36);
            logBox.ForeColor = Color.FromArgb(159, 186, 216);
            logBox.Font = new Font("Consolas", 9f);
            logBox.ScrollBars = RichTextBoxScrollBars.Vertical;
            Controls.Add(logBox);

            scanButton = MakeButton("Быстрая проверка", accent, new Point(28, 372), new Size(210, 44));
            scanButton.Click += ScanButton_Click;
            Controls.Add(scanButton);

            removeButton = MakeButton("Удалить", danger, new Point(252, 372), new Size(160, 44));
            removeButton.Visible = false;
            removeButton.Click += RemoveButton_Click;
            Controls.Add(removeButton);

            Label disclaimer = new Label();
            disclaimer.Text = "Внимание: кнопка «Удалить» вызывает настоящий BSOD (падение Windows).";
            disclaimer.ForeColor = muted;
            disclaimer.Font = new Font("Segoe UI", 8f);
            disclaimer.AutoSize = true;
            disclaimer.Location = new Point(28, 434);
            Controls.Add(disclaimer);

            timer = new Timer();
            timer.Interval = 40;
            timer.Tick += Timer_Tick;
        }

        private Button MakeButton(string text, Color color, Point location, Size size)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = location;
            button.Size = size;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void AddLog(string line)
        {
            logBox.AppendText("> " + line + Environment.NewLine);
            logBox.SelectionStart = logBox.TextLength;
            logBox.ScrollToCaret();
        }

        private void ScanButton_Click(object sender, EventArgs e)
        {
            if (scanning) return;

            scanning = true;
            lastStep = -1;
            logBox.Clear();
            bar.Value = 0;
            percentLabel.Text = "0%";
            statusLabel.ForeColor = accent;
            statusLabel.Text = "Запуск проверки…";
            scanButton.Enabled = false;
            scanButton.Text = "Проверка…";
            removeButton.Visible = false;
            AddLog("Быстрая проверка запущена.");

            stopwatch = Stopwatch.StartNew();
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            long elapsed = stopwatch.ElapsedMilliseconds;
            int percent = (int)Math.Min(100, elapsed * 100 / ScanDurationMs);

            bar.Value = percent;
            percentLabel.Text = percent + "%";

            int reached = -1;
            for (int i = 0; i < StepAt.Length; i++)
            {
                if (percent >= StepAt[i]) reached = i;
            }

            if (reached > lastStep)
            {
                for (int i = lastStep + 1; i <= reached; i++)
                {
                    statusLabel.Text = StepText[i];
                    AddLog(StepLog[i]);
                }
                lastStep = reached;
            }

            if (elapsed >= ScanDurationMs)
            {
                timer.Stop();
                stopwatch.Stop();
                FinishScan();
            }
        }

        private void FinishScan()
        {
            scanning = false;
            bar.Value = 100;
            percentLabel.Text = "100%";
            statusLabel.ForeColor = danger;
            statusLabel.Text = "Обнаружена 1 угроза: Trojan.FakeAV.Demo";
            AddLog("Угроза обнаружена: Trojan.FakeAV.Demo");
            AddLog("Проверка завершена за 5,0 с.");
            scanButton.Enabled = true;
            scanButton.Text = "Проверить снова";
            removeButton.Visible = true;
        }

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            removeButton.Enabled = false;
            statusLabel.ForeColor = danger;
            statusLabel.Text = "Вызов критической ошибки Windows…";
            AddLog("Вызов NtRaiseHardError(STATUS_SYSTEM_PROCESS_TERMINATED).");
            Application.DoEvents();

            NativeMethods.EnableDebugPrivilege();

            uint response = 0;
            try
            {
                NativeMethods.NtRaiseHardError(
                    unchecked((uint)0xC000021A),
                    0,
                    0,
                    IntPtr.Zero,
                    6,
                    out response);
            }
            catch (Exception ex)
            {
                AddLog("Не удалось вызвать BSOD: " + ex.Message);
                statusLabel.Text = "Не удалось вызвать BSOD. Нужны права администратора.";
                removeButton.Enabled = true;
            }
        }
    }

    internal static class NativeMethods
    {
        [DllImport("ntdll.dll", SetLastError = true)]
        internal static extern uint NtRaiseHardError(
            uint errorStatus,
            uint numberOfParameters,
            uint unicodeStringParameterMask,
            IntPtr parameters,
            uint validResponseOption,
            out uint response);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool OpenProcessToken(IntPtr processHandle, uint desiredAccess, out IntPtr tokenHandle);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool LookupPrivilegeValue(string systemName, string name, out long luid);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool AdjustTokenPrivileges(
            IntPtr tokenHandle,
            bool disableAllPrivileges,
            ref TokenPrivileges newState,
            int bufferLength,
            IntPtr previousState,
            IntPtr returnLength);

        [StructLayout(LayoutKind.Sequential)]
        private struct TokenPrivileges
        {
            public int PrivilegeCount;
            public long Luid;
            public int Attributes;
        }

        internal static void EnableDebugPrivilege()
        {
            try
            {
                IntPtr token;
                if (!OpenProcessToken(Process.GetCurrentProcess().Handle, 0x0002 | 0x0008, out token)) return;

                long luid;
                if (!LookupPrivilegeValue(null, "SeDebugPrivilege", out luid)) return;

                TokenPrivileges privileges = new TokenPrivileges();
                privileges.PrivilegeCount = 1;
                privileges.Luid = luid;
                privileges.Attributes = 0x00000002;

                AdjustTokenPrivileges(token, false, ref privileges, 0, IntPtr.Zero, IntPtr.Zero);
            }
            catch
            {
                //Privilege is optional; NtRaiseHardError can still work with administrator rights.
            }
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DialogResult result = MessageBox.Show(
                "Внимание!" + Environment.NewLine + Environment.NewLine +
                "Кнопка «Удалить» вызывает настоящий синий экран смерти (BSOD)." + Environment.NewLine +
                "Windows будет остановлен, и все несохранённые данные могут быть потеряны." +
                Environment.NewLine + Environment.NewLine +
                "Сохраните важные файлы перед продолжением." + Environment.NewLine + Environment.NewLine +
                "Продолжить запуск?",
                "Фейковый антивирус — предупреждение",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.OK) return;

            Application.Run(new MainForm());
        }
    }
}
