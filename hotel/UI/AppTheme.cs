using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace hotel.UI
{
    public static class AppTheme
    {
        public static readonly Color Background = Color.FromArgb(243, 246, 252);
        public static readonly Color Surface = Color.White;
        public static readonly Color SurfaceMuted = Color.FromArgb(248, 250, 253);
        public static readonly Color Sidebar = Color.FromArgb(20, 28, 45);
        public static readonly Color SidebarButton = Color.FromArgb(37, 49, 73);
        public static readonly Color SidebarButtonHover = Color.FromArgb(55, 72, 104);
        public static readonly Color Primary = Color.FromArgb(61, 99, 255);
        public static readonly Color PrimaryDark = Color.FromArgb(45, 81, 228);
        public static readonly Color Accent = Color.FromArgb(98, 71, 255);
        public static readonly Color Danger = Color.FromArgb(214, 75, 85);
        public static readonly Color DangerDark = Color.FromArgb(183, 54, 64);
        public static readonly Color Warning = Color.FromArgb(240, 163, 62);
        public static readonly Color Border = Color.FromArgb(221, 228, 240);
        public static readonly Color Text = Color.FromArgb(32, 41, 57);
        public static readonly Color MutedText = Color.FromArgb(107, 118, 138);
        public static readonly Color GridHeader = Color.FromArgb(236, 241, 250);
        public static readonly Color GridSelection = Color.FromArgb(221, 232, 255);

        public static void ApplyToForm(Form form)
        {
            if (form == null) return;
            form.BackColor = Background;
            form.ForeColor = Text;
            form.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            ApplyToControl(form);
        }

        public static void ApplyLogin(Form form, Panel brandPanel, Panel cardPanel, Button primaryButton, Button secondaryButton)
        {
            ApplyToForm(form);
            form.BackColor = Background;
            if (brandPanel != null)
            {
                brandPanel.BackColor = Sidebar;
                brandPanel.Padding = new Padding(36);
            }
            if (cardPanel != null)
            {
                cardPanel.BackColor = Surface;
                cardPanel.Padding = new Padding(4);
            }
            StyleButton(primaryButton, ButtonRole.Primary);
            StyleButton(secondaryButton, ButtonRole.Secondary);
        }

        public static void ApplyMainShell(Form form, Panel sidebar, Panel header, Panel content, Panel pageHost, Label appTitle, Label userInfo, params Button[] navButtons)
        {
            ApplyToForm(form);
            form.BackColor = Background;
            if (sidebar != null) sidebar.BackColor = Sidebar;
            if (header != null) header.BackColor = Color.FromArgb(250, 252, 255);
            if (content != null) content.BackColor = Background;
            if (pageHost != null) pageHost.BackColor = Background;
            if (appTitle != null)
            {
                appTitle.ForeColor = Text;
                appTitle.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            }
            if (userInfo != null)
            {
                userInfo.ForeColor = MutedText;
                userInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }
            foreach (var button in navButtons.Where(b => b != null))
            {
                bool isLogout = button.Name.IndexOf("logout", StringComparison.OrdinalIgnoreCase) >= 0 || button.Text.IndexOf("выйти", StringComparison.OrdinalIgnoreCase) >= 0;
                StyleNavButton(button, isLogout);
            }
        }

        public static void ApplyDashboardCards(params GroupBox[] boxes)
        {
            if (boxes == null) return;
            Color[] fills =
            {
                Color.FromArgb(238, 244, 255),
                Color.FromArgb(244, 239, 255),
                Color.FromArgb(255, 244, 235)
            };

            for (int i = 0; i < boxes.Length; i++)
            {
                GroupBox box = boxes[i];
                if (box == null) continue;
                box.BackColor = fills[Math.Min(i, fills.Length - 1)];
                box.ForeColor = Text;
                box.Padding = new Padding(12);
                box.FlatStyle = FlatStyle.Standard;
            }
        }

        public static void StyleButton(Button button, ButtonRole role)
        {
            if (button == null) return;
            button.AutoSize = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = role == ButtonRole.Secondary ? 1 : 0;
            button.FlatAppearance.BorderColor = Border;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.TextImageRelation = TextImageRelation.Overlay;
            button.UseCompatibleTextRendering = false;
            button.Padding = new Padding(12, 0, 12, 0);
            button.MinimumSize = new Size(0, 38);
            button.Height = Math.Max(button.Height, 38);
            int preferredWidth = TextRenderer.MeasureText(button.Text + "  ", button.Font).Width + 28;
            if (button.Width < preferredWidth)
                button.Width = preferredWidth;

            switch (role)
            {
                case ButtonRole.Primary:
                    button.BackColor = Primary;
                    button.ForeColor = Color.White;
                    button.FlatAppearance.MouseOverBackColor = PrimaryDark;
                    button.FlatAppearance.MouseDownBackColor = Color.FromArgb(34, 68, 196);
                    break;
                case ButtonRole.Danger:
                    button.BackColor = Danger;
                    button.ForeColor = Color.White;
                    button.FlatAppearance.MouseOverBackColor = DangerDark;
                    button.FlatAppearance.MouseDownBackColor = Color.FromArgb(151, 43, 52);
                    break;
                case ButtonRole.Warning:
                    button.BackColor = Warning;
                    button.ForeColor = Color.White;
                    button.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 144, 48);
                    button.FlatAppearance.MouseDownBackColor = Color.FromArgb(188, 117, 28);
                    break;
                default:
                    button.BackColor = Surface;
                    button.ForeColor = Text;
                    button.FlatAppearance.MouseOverBackColor = SurfaceMuted;
                    button.FlatAppearance.MouseDownBackColor = Color.FromArgb(236, 239, 245);
                    break;
            }
        }

        public static void StyleNavButton(Button button, bool isLogout)
        {
            if (button == null) return;
            button.AutoSize = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.ForeColor = Color.White;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.Padding = new Padding(12, 0, 12, 0);
            button.BackColor = isLogout ? Danger : SidebarButton;
            button.FlatAppearance.MouseOverBackColor = isLogout ? DangerDark : SidebarButtonHover;
            button.FlatAppearance.MouseDownBackColor = isLogout ? Color.FromArgb(164, 48, 58) : Color.FromArgb(71, 89, 124);
            button.Cursor = Cursors.Hand;
            button.MinimumSize = new Size(0, 46);
            button.Height = Math.Max(button.Height, 46);
        }

        public static void ApplyToControl(Control control)
        {
            if (control == null) return;

            foreach (Control child in control.Controls)
            {
                if (child is DataGridView grid)
                {
                    StyleGrid(grid);
                }
                else if (child is GroupBox group)
                {
                    StyleGroupBox(group);
                }
                else if (child is Button button)
                {
                    StyleButton(button, DetectButtonRole(button));
                }
                else if (child is TextBox textBox)
                {
                    StyleTextBox(textBox);
                }
                else if (child is ComboBox comboBox)
                {
                    StyleComboBox(comboBox);
                }
                else if (child is DateTimePicker picker)
                {
                    StyleDateTimePicker(picker);
                }
                else if (child is CheckBox checkBox)
                {
                    checkBox.ForeColor = Text;
                }
                else if (child is Label label)
                {
                    StyleLabel(label);
                }
                else if (child is Panel panel)
                {
                    if (panel.BackColor == SystemColors.Control || panel.BackColor == Color.White)
                        panel.BackColor = Background;
                }
                else if (child is TableLayoutPanel tlp)
                {
                    tlp.BackColor = Background;
                }
                else if (child is FlowLayoutPanel flp)
                {
                    flp.BackColor = Color.Transparent;
                }
                else if (child is SplitContainer split)
                {
                    split.BackColor = Border;
                }

                ApplyToControl(child);
            }
        }

        private static void StyleGroupBox(GroupBox group)
        {
            group.BackColor = Surface;
            group.ForeColor = Text;
            group.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            group.Padding = new Padding(12);
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToResizeRows = false;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            var header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = GridHeader;
            header.ForeColor = Text;
            header.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            header.SelectionBackColor = GridHeader;
            header.SelectionForeColor = Text;
            header.WrapMode = DataGridViewTriState.False;

            var rows = grid.DefaultCellStyle;
            rows.BackColor = Surface;
            rows.ForeColor = Text;
            rows.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            rows.SelectionBackColor = GridSelection;
            rows.SelectionForeColor = Text;
            rows.Padding = new Padding(4, 2, 4, 2);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 254);
            grid.RowTemplate.Height = 32;
        }

        private static void StyleTextBox(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Surface;
            textBox.ForeColor = Text;
            textBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        }

        private static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = Surface;
            comboBox.ForeColor = Text;
            comboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            comboBox.IntegralHeight = false;
            if (comboBox.DropDownHeight < 220) comboBox.DropDownHeight = 220;
        }

        private static void StyleDateTimePicker(DateTimePicker picker)
        {
            picker.CalendarForeColor = Text;
            picker.CalendarMonthBackground = Surface;
            picker.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        }

        private static void StyleLabel(Label label)
        {
            if (label.Name.StartsWith("lblSectionTitle", StringComparison.OrdinalIgnoreCase) ||
                label.Name.StartsWith("lblTitle", StringComparison.OrdinalIgnoreCase) ||
                label.Name.StartsWith("lblAppTitle", StringComparison.OrdinalIgnoreCase))
            {
                label.ForeColor = Text;
                label.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
                return;
            }

            if (label.Name.EndsWith("Value", StringComparison.OrdinalIgnoreCase))
            {
                label.ForeColor = Text;
                label.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
                return;
            }

            if (label.Name.IndexOf("Subtitle", StringComparison.OrdinalIgnoreCase) >= 0 ||
                label.Name.IndexOf("Description", StringComparison.OrdinalIgnoreCase) >= 0 ||
                label.Name.IndexOf("Info", StringComparison.OrdinalIgnoreCase) >= 0 ||
                label.Name.IndexOf("Hint", StringComparison.OrdinalIgnoreCase) >= 0 ||
                label.Name.IndexOf("UserInfo", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                label.ForeColor = MutedText;
            }
            else if (label.ForeColor == Color.Black || label.ForeColor == SystemColors.ControlText)
            {
                label.ForeColor = Text;
            }
        }

        private static ButtonRole DetectButtonRole(Button button)
        {
            string text = (button.Text ?? string.Empty).ToLowerInvariant();
            string name = (button.Name ?? string.Empty).ToLowerInvariant();

            if (text.Contains("выйти") || text.Contains("удал") || text.Contains("отмен") || name.Contains("logout"))
                return ButtonRole.Danger;

            if (text.Contains("найти") || text.Contains("добав") || text.Contains("созд") || text.Contains("войти") || text.Contains("постро") || text.Contains("засел") || text.Contains("сохран"))
                return ButtonRole.Primary;

            if (text.Contains("вкл") || text.Contains("выкл") || text.Contains("оплачен"))
                return ButtonRole.Warning;

            return ButtonRole.Secondary;
        }
    }

    public enum ButtonRole
    {
        Secondary,
        Primary,
        Danger,
        Warning
    }
}
