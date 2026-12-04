using Reloaded.Memory;
using SharpHook;
using SharpHook.Data;
using System.Diagnostics;


namespace PracticeSatellite_working_title_
{
    public partial class Main : Form
    {

        private bool attached = false;
        private Process? proc;
        private ExternalMemory gameMem;

        private const string ProcessName = "SonicColorsUltimate";
        private const string ProcessNameEGS = "Sonic Colors - Ultimate";

        // Steam pointer chains
        private static readonly nuint BoostBaseOffset = 0x40F1EB0;
        private static readonly int[] BoostOffsets = { 0x88, 0x18, 0x18, 0x0, 0x10, 0x18, 0xC8, 0x40, 0x10 };
        private static readonly nuint WispBaseOffset = 0x040F1B50;
        private static readonly int[] WispOffsets = { 0x68, 0x88, 0x48, 0x0, 0x10, 0x18, 0xC8, 0x40, 0x20 };
        private static readonly nuint RingsBaseOffset = 0x040F1EB0;
        private static readonly int[] RingOffsets = { 0x88, 0x18, 0x18, 0x0, 0x10, 0x18, 0xC8, 0x30, 0x10 };
        private static readonly nuint PositionBaseOffset = 0x040F1B50;
        private static readonly int[] PositionOffsets = { 0x68, 0x88, 0x48, 0x0, 0x10, 0x18, 0x38, 0x88, 0x60 };

        private bool isEGS = false;

        // Epic Games Pinter chains (Stolen from Cryptics cheat table)
        private static readonly nuint BoostBaseOffsetEGS = 0x052B16B0;
        private static readonly int[] BoostOffsetsEGS = { 0x88, 0x48, 0x0, 0x10, 0x18, 0xC8, 0x40, 0x10 };
        private static readonly nuint WispBaseOffsetEGS = 0x052B16B0;
        private static readonly int[] WispOffsetsEGS = { 0x88, 0x48, 0x0, 0x10, 0x60, 0x98, 0x40, 0x20 };
        private static readonly nuint RingsBaseOffsetEGS = 0x052B16B0;
        private static readonly int[] RingOffsetsEGS = { 0x88, 0x48, 0x08, 0x10, 0x68, 0x98, 0x30, 0x10 };
        private static readonly nuint PositionBaseOffsetEGS = 0x052B16B0;
        private static readonly int[] PositionOffsetsEGS = { 0x88, 0x48, 0x0, 0x10, 0x60, 0x88, 0x60 };

        private const uint NoWispValue = 4294967295;
        private static readonly string[] WispNames =
        {
            "None",
            "Drill",
            "Laser",
            "Spike",
            "Rocket",
            "Frenzy",
            "Cube",
            "Hover",
            "Ghost"
        };

        private bool wispLockActive = false;
        private uint lockedWispValue = NoWispValue;
        private bool wispComboUserEditing = false;
        private bool suppressComboWrite = false;
        private System.Windows.Forms.Timer wispLockTimer = new() { Interval = 15 };
        private System.Windows.Forms.Timer wispDisplayTimer = new() { Interval = 250 };

        private readonly Image?[] wispIcons = new Image?[9];
        private Image? attachIcon;
        private Image? detachIcon;

        // Freeze
        private System.Windows.Forms.Timer freezeTimer = new() { Interval = 15 };
        private float frozenValue;

        // Rings freeze
        private const int RingsFreezeValue = 67;
        private bool ringsFreezeActive = false;
        private System.Windows.Forms.Timer ringsFreezeTimer = new() { Interval = 15 };

        // Pos
        private float savedX, savedY, savedZ;
        private bool positionSaved = false;
        private System.Windows.Forms.Timer currentPosTimer = new() { Interval = 100 };

        // Global hotkeys
        private Dictionary<string, KeyCode> hotkeys = null!;
        private SimpleGlobalHook? kbHook;
        private Task? hookTask;


        public Main()
        {
            InitializeComponent();
            InitFreezeTimer();
            InitWispLockTimer();
            InitWispDisplayTimer();
            InitRingsFreezeTimer();
            InitCurrentPosTimer();
            LoadWispIcons();
            LoadAttachIcons();
            UpdateLockButtonIcon();
            UpdateLockButtonBorder();
            button1.Image = detachIcon;

            InitGlobalHotkeys();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (!attached)
            {
                AttachToGame();
            }
            else
            {
                DetachFromGame();
            }
        }

        private void AttachToGame()
        {
            try
            {
                proc = Process.GetProcessesByName(ProcessName).FirstOrDefault();
                isEGS = false;

                if (proc == null)
                {
                    proc = Process.GetProcessesByName(ProcessNameEGS).FirstOrDefault();
                    isEGS = true;
                }

                if (proc == null || proc.MainModule == null)
                {
                    MessageBox.Show("Could not find SCU.exe");
                    return;
                }

                proc.EnableRaisingEvents = true;
                proc.Exited += GameClosed;

                gameMem = new ExternalMemory(proc);

                attached = true;
                label2.Text = "DETACH";
                button1.Image = attachIcon;
                currentPosTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Attach Error " + ex.Message);
                DetachFromGame();
            }
        }

        private void DetachFromGame()
        {
            try
            {
                attached = false;
                freezeTimer.Stop();

                if (checkBoxFreezeBoost != null)
                {
                    checkBoxFreezeBoost.Checked = false;
                }

                wispLockActive = false;
                wispComboUserEditing = false;
                suppressComboWrite = false;
                wispLockTimer.Stop();
                if (WispLockButton != null)
                {
                    UpdateLockButtonBorder();
                }

                ringsFreezeActive = false;
                ringsFreezeTimer.Stop();
                if (GodModeButton != null)
                {
                    UpdateLockButtonBorder();
                }

                currentPosTimer.Stop();
                if (labelCurrentX != null)
                {
                    labelCurrentX.Text = "X: -";
                    labelCurrentY.Text = "Y: -";
                    labelCurrentZ.Text = "Z: -";
                }

                if (proc != null)
                {
                    proc.Exited -= GameClosed;
                    proc = null;
                }

                label2.Text = "ATTACH";
                button1.Image = detachIcon;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Detach Error: " + ex.Message);
            }
        }

        private void GameClosed(object? sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => DetachFromGame()));
            }
            else
            {
                DetachFromGame();
            }
        }



        // Fill boost to given Value
        private void button2_Click(object sender, EventArgs e)
        {
            if (!attached)
            {
                MessageBox.Show("Attach SCU first");
                return;
            }

            try
            {
                float fillValue = GetBoostFillValue();
                nuint addr = GetBoostValueAddress();
                gameMem.WriteRaw(addr, BitConverter.GetBytes(fillValue));

                // Fill Boost even if Frozen
                if (checkBoxFreezeBoost.Checked)
                {
                    frozenValue = fillValue;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Enter a Level first!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!attached)
            {
                MessageBox.Show("Attach SCU first");
                return;
            }

            if (!wispLockActive)
            {
                int selected = comboBoxWisp.SelectedIndex; // 0 = None, 1-7 = wisp
                lockedWispValue = selected <= 0 ? NoWispValue : (uint)(selected - 1);

                try
                {
                    WriteWispValue(lockedWispValue);
                    wispLockActive = true;
                    wispLockTimer.Start();
                    UpdateLockButtonBorder();
                }
                catch (Exception)
                {
                    MessageBox.Show("Enter a level first!");
                }
            }
            else
            {
                wispLockActive = false;
                wispLockTimer.Stop();
                UpdateLockButtonBorder();
            }
        }

        // Set rings to 67 and freeze them there
        private void button4_Click(object sender, EventArgs e)
        {
            if (!attached)
            {
                MessageBox.Show("Attach SCU first");
                return;
            }

            if (!ringsFreezeActive)
            {
                try
                {
                    nuint addr = GetRingsValueAddress();
                    gameMem.WriteRaw(addr, BitConverter.GetBytes(RingsFreezeValue));
                    ringsFreezeActive = true;
                    ringsFreezeTimer.Start();
                    UpdateLockButtonBorder();
                }
                catch (Exception)
                {
                    MessageBox.Show("Enter a Level first!");
                }
            }
            else
            {
                ringsFreezeActive = false;
                ringsFreezeTimer.Stop();
                UpdateLockButtonBorder();
            }
        }

        // Save Pos
        private void button6_Click(object sender, EventArgs e)
        {
            if (!attached)
            {
                MessageBox.Show("Attach SCU first");
                return;
            }

            try
            {
                nuint addr = GetPositionAddress();
                byte[] bytes = gameMem.ReadRaw(addr, 12); // X, Y, Z

                savedX = BitConverter.ToSingle(bytes, 0);
                savedY = BitConverter.ToSingle(bytes, 4);
                savedZ = BitConverter.ToSingle(bytes, 8);
                positionSaved = true;

                labelSavedX.Text = $"X: {savedX:F2}";
                labelSavedY.Text = $"Y: {savedY:F2}";
                labelSavedZ.Text = $"Z: {savedZ:F2}";
            }
            catch (Exception)
            {
                MessageBox.Show("Save Position Error: ");
            }
        }

        // Load Pos
        private void button7_Click(object sender, EventArgs e)
        {
            if (!attached)
            {
                MessageBox.Show("Attach SCU first");
                return;
            }

            if (!positionSaved)
            {
                MessageBox.Show("You need to Save Position coordinates first!");
                return;
            }

            try
            {
                nuint addr = GetPositionAddress();
                byte[] bytes = new byte[12];
                BitConverter.GetBytes(savedX).CopyTo(bytes, 0);
                BitConverter.GetBytes(savedY).CopyTo(bytes, 4);
                BitConverter.GetBytes(savedZ).CopyTo(bytes, 8);
                gameMem.WriteRaw(addr, bytes);
            }
            catch (Exception)
            {
                MessageBox.Show("Load Position Error: ");
            }
        }

        // "Set Position" - writes X/Y/Z from textBox1/2/3
        private void button8_Click(object sender, EventArgs e)
        {
            if (!attached)
            {
                MessageBox.Show("Attach SCU first");
                return;
            }

            if (!float.TryParse(textBox1.Text, out float x) ||
                !float.TryParse(textBox2.Text, out float y) ||
                !float.TryParse(textBox3.Text, out float z))
            {
                MessageBox.Show("Put in valid values for X,Y and Z!");
                return;
            }

            try
            {
                nuint addr = GetPositionAddress();
                byte[] bytes = new byte[12];
                BitConverter.GetBytes(x).CopyTo(bytes, 0);
                BitConverter.GetBytes(y).CopyTo(bytes, 4);
                BitConverter.GetBytes(z).CopyTo(bytes, 8);
                gameMem.WriteRaw(addr, bytes);
            }
            catch (Exception)
            {
                MessageBox.Show("Set Position Error: ");
            }
        }

        // Freeze Boost bzw. Stop Drain
        private void checkBoxFreezeBoost_CheckedChanged(object sender, EventArgs e)
        {
            if (!attached)
            {
                MessageBox.Show("Attach first");
                checkBoxFreezeBoost.Checked = false;
                return;
            }

            if (checkBoxFreezeBoost.Checked)
            {
                try
                {
                    nuint addr = GetBoostValueAddress();
                    byte[] bytes = gameMem.ReadRaw(addr, 4);
                    frozenValue = BitConverter.ToSingle(bytes, 0);
                }
                catch
                {
                    frozenValue = GetBoostFillValue(); // fallback if read fails
                }

                freezeTimer.Start();
            }
            else
            {
                freezeTimer.Stop();
            }
        }

        private void comboBoxWisp_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateLockButtonIcon();

            if (suppressComboWrite)
            {
                return;
            }
            if (!attached)
            {
                return;
            }

            int selected = comboBoxWisp.SelectedIndex;
            uint value = selected <= 0 ? NoWispValue : (uint)(selected - 1);

            try
            {
                WriteWispValue(value);

                if (wispLockActive)
                {
                    lockedWispValue = value;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Enter a Level first! ");
            }
        }

        private void ControlsButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "F1: Save Current Position\n\n" +
                "F2: Load Current Position\n\n" +
                "F5: Fill your Boost Gauge to the Value set in the Box right next to the Button." +
                " The Value can be set from anything between 0-100\n\n" +
                "F6: Disable Boost Gauge Drain\n\n" +
                "F7: Lock your current Wisp, using it doesn't remove it." +
                " However, the In-Game HUD doesn't update it. You can see your current Wisp" +
                " in the Drop-Down box or in the Lock Image." +
                " Using Wisp that are not in specific Stages may crash your Game, for example: Giving you Frenzy in Tropical Resort Act 1 will crash it." +
                " This isn't consistent though, i could use Hover in TR1 for example, it won't load the Wisp model but it was usable. Feel free to test things out yourself\n\n" +
                "in the Drop-Down Below, you can Pick your desired wisp\n\n" +
                "F8: Activates GodMode: Gives you a Set amount of Rings and Freezes them at that Value\n\n"

                );
        }


        private nuint ResolvePointerChain(nuint baseAddress, int[] offsets)
        {
            nuint address = baseAddress;
            foreach (int offset in offsets)
            {
                byte[] bytes = gameMem.ReadRaw(address, 8);
                address = (nuint)BitConverter.ToUInt64(bytes, 0) + (nuint)offset;
            }
            return address;
        }

        private nuint GetBoostValueAddress()
        {
            if (proc?.MainModule == null)
            {
                throw new InvalidOperationException("Not attached");
            }

            nuint moduleBase = (nuint)proc.MainModule.BaseAddress;
            return isEGS
                ? ResolvePointerChain(moduleBase + BoostBaseOffsetEGS, BoostOffsetsEGS) : ResolvePointerChain(moduleBase + BoostBaseOffset, BoostOffsets);
        }

        private nuint GetWispValueAddress()
        {
            if (proc?.MainModule == null)
            {
                throw new InvalidOperationException("Not attached");
            }

            nuint moduleBase = (nuint)proc.MainModule.BaseAddress;

            return isEGS
            ? ResolvePointerChain(moduleBase + WispBaseOffsetEGS, WispOffsetsEGS) : ResolvePointerChain(moduleBase + WispBaseOffset, WispOffsets);
        }

        private nuint GetRingsValueAddress()
        {
            if (proc?.MainModule == null)
            {
                throw new InvalidOperationException("Not attached");
            }

            nuint moduleBase = (nuint)proc.MainModule.BaseAddress;

            return isEGS
            ? ResolvePointerChain(moduleBase + RingsBaseOffsetEGS, RingOffsetsEGS) : ResolvePointerChain(moduleBase + RingsBaseOffset, RingOffsets);
        }

        private nuint GetPositionAddress()
        {
            if (proc?.MainModule == null)
            {
                throw new InvalidOperationException("Not attached");
            }

            nuint moduleBase = (nuint)proc.MainModule.BaseAddress;

            return isEGS
            ? ResolvePointerChain(moduleBase + PositionBaseOffsetEGS, PositionOffsetsEGS) : ResolvePointerChain(moduleBase + PositionBaseOffset, PositionOffsets);
        }


        private void LoadWispIcons()
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "WispIcons");
            string[] fileNames = { "none.png", "drill.png", "laser.png", "spike.png", "rocket.png", "frenzy.png", "cube.png", "hover.png", "ghost.png" };

            for (int i = 0; i < fileNames.Length; i++)
            {
                try
                {
                    string path = Path.Combine(dir, fileNames[i]);
                    if (File.Exists(path))
                    {
                        wispIcons[i] = Image.FromFile(path);
                    }
                }
                catch
                {

                }
            }
        }

        private void LoadAttachIcons()
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "WispIcons");

            try
            {
                string attachPath = Path.Combine(dir, "attached.png");
                if (File.Exists(attachPath))
                {
                    attachIcon = Image.FromFile(attachPath);
                }

                string detachPath = Path.Combine(dir, "detached.png");
                if (File.Exists(detachPath))
                {
                    detachIcon = Image.FromFile(detachPath);
                }
            }
            catch
            {

            }
        }

        // Swaps the Lock Wisp button image to match whatever wisp is currently selected
        private void UpdateLockButtonIcon()
        {
            int index = comboBoxWisp.SelectedIndex;
            if (index < 0 || index >= wispIcons.Length)
            {
                return;
            }

            Image? icon = wispIcons[index];
            if (icon != null)
            {
                WispLockButton.Image = icon;
                WispLockButton.Text = "";
                WispLockButton.ImageAlign = ContentAlignment.MiddleCenter;
            }
            else
            {
                WispLockButton.Image = null;
                WispLockButton.Text = WispNames[index];
            }
        }

        private void UpdateLockButtonBorder()
        {
            WispLockButton.FlatStyle = FlatStyle.Flat;
            WispLockButton.FlatAppearance.BorderSize = wispLockActive ? 3 : 1;
            WispLockButton.FlatAppearance.BorderColor = wispLockActive ? Color.Cyan : Color.DimGray;

            GodModeButton.FlatStyle = FlatStyle.Flat;
            GodModeButton.FlatAppearance.BorderSize = ringsFreezeActive ? 3 : 1;
            GodModeButton.FlatAppearance.BorderColor = ringsFreezeActive ? Color.Gold : Color.DimGray;
        }

        private uint ReadWispValue()
        {
            nuint addr = GetWispValueAddress();
            byte[] bytes = gameMem.ReadRaw(addr, 4);
            return BitConverter.ToUInt32(bytes, 0);
        }

        private void WriteWispValue(uint value)
        {
            nuint addr = GetWispValueAddress();
            gameMem.WriteRaw(addr, BitConverter.GetBytes(value));
        }

        private string WispValueToName(uint value)
        {
            if (value == NoWispValue)
            {
                return "None";
            }

            if (value <= 7)
            {
                return WispNames[value + 1];
            }

            return $"Unknown (0x{value:X8})";
        }

        private int WispValueToComboIndex(uint value)
        {
            if (value == NoWispValue)
            {
                return 0;
            }

            if (value <= 7)
            {
                return (int)value + 1;
            }

            return -1;
        }

        private void comboBoxWisp_DropDown(object sender, EventArgs e) => wispComboUserEditing = true;
        private void comboBoxWisp_DropDownClosed(object sender, EventArgs e) => wispComboUserEditing = false;


        private void InitFreezeTimer()
        {
            freezeTimer.Tick += (s, e) =>
            {
                if (!attached)
                {
                    return;
                }

                try
                {
                    nuint addr = GetBoostValueAddress();
                    gameMem.WriteRaw(addr, BitConverter.GetBytes(frozenValue));
                }
                catch
                {

                }
            };
        }

        private void InitWispLockTimer()
        {
            wispLockTimer.Tick += (s, e) =>
            {
                if (!attached || !wispLockActive)
                {
                    return;
                }

                try
                {
                    WriteWispValue(lockedWispValue);
                }
                catch
                {

                }
            };
        }

        private void InitWispDisplayTimer()
        {
            wispDisplayTimer.Tick += (s, e) =>
            {
                if (wispLockActive || wispComboUserEditing)
                {
                    return;
                }

                try
                {
                    uint value = ReadWispValue();
                    int index = WispValueToComboIndex(value);
                    if (index >= 0 && comboBoxWisp.SelectedIndex != index)
                    {
                        suppressComboWrite = true;
                        comboBoxWisp.SelectedIndex = index;
                        suppressComboWrite = false;
                    }
                }
                catch
                {

                }
            };
            wispDisplayTimer.Start();
        }

        private void InitRingsFreezeTimer()
        {
            ringsFreezeTimer.Tick += (s, e) =>
            {
                if (!attached || !ringsFreezeActive)
                {
                    return;
                }

                try
                {
                    nuint addr = GetRingsValueAddress();
                    gameMem.WriteRaw(addr, BitConverter.GetBytes(RingsFreezeValue));
                }
                catch
                {

                }
            };
        }

        private void InitCurrentPosTimer()
        {
            currentPosTimer.Tick += (s, e) =>
            {
                if (!attached)
                {
                    return;
                }

                try
                {
                    nuint addr = GetPositionAddress();
                    byte[] bytes = gameMem.ReadRaw(addr, 12);

                    float x = BitConverter.ToSingle(bytes, 0);
                    float y = BitConverter.ToSingle(bytes, 4);
                    float z = BitConverter.ToSingle(bytes, 8);

                    labelCurrentX.Text = $"X: {x:F2}";
                    labelCurrentY.Text = $"Y: {y:F2}";
                    labelCurrentZ.Text = $"Z: {z:F2}";
                }
                catch
                {

                }
            };
            currentPosTimer.Start();
        }


        // defaults to 100 or 0 if empty/invalid
        private float GetBoostFillValue()
        {
            if (float.TryParse(textBoxBoostValue.Text, out float value))
            {
                return value;
            }

            return 100.0f;
        }

        private void textBoxBoostValue_Leave(object sender, EventArgs e)
        {
            ClampBoostTextBox();
        }

        private void textBoxBoostValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ClampBoostTextBox();
                e.SuppressKeyPress = true; // stops that fuckass windows ding sound from Enter in a textbox
            }
        }


        private void ClampBoostTextBox()
        {
            float value = GetBoostFillValue();

            if (value > 100f)
            {
                value = 100f;
            }

            else if (value < 0f)
            {
                value = 0f;
            }

            textBoxBoostValue.Text = value.ToString();
        }


        private void InitGlobalHotkeys()
        {
            hotkeys = new()
            {
                { "savePos",      KeyCode.VcF1 },
                { "loadPos",      KeyCode.VcF2 },
                { "boostFill",    KeyCode.VcF5 },
                { "noBoostDrain", KeyCode.VcF6 },
                { "wispLock",     KeyCode.VcF7 },
                { "godMode",      KeyCode.VcF8 },
            };

            kbHook = new SimpleGlobalHook();
            kbHook.KeyPressed += HandleGlobalHotkeys;
            hookTask = kbHook.RunAsync();
        }

        private void HandleGlobalHotkeys(object? sender, KeyboardHookEventArgs e)
        {
            if (!attached)
            {
                return;
            }

            var key = e.Data.KeyCode;

            if (InvokeRequired)
            {
                Invoke(new Action(() => HandleGlobalHotkeys(sender, e)));
                return;
            }

            if (key == hotkeys["savePos"])
            {
                SavePosButton.PerformClick();
            }
            else if (key == hotkeys["loadPos"])
            {
                LoadPosButton.PerformClick();
            }
            else if (key == hotkeys["boostFill"])
            {
                BoostFillButton.PerformClick();
            }
            else if (key == hotkeys["noBoostDrain"])
            {
                checkBoxFreezeBoost.Checked = !checkBoxFreezeBoost.Checked;
            }
            else if (key == hotkeys["wispLock"])
            {
                WispLockButton.PerformClick();
            }
            else if (key == hotkeys["godMode"])
            {
                GodModeButton.PerformClick();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            kbHook?.Dispose();
            base.OnFormClosing(e);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}