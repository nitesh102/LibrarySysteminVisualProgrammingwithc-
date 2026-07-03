using System.Security.Cryptography;
using System.Text;

namespace Libary_Managemenrt_system
{
    internal static class Theme
    {
        internal static bool SuppressSidebar;
        internal static readonly Color Primary = Color.FromArgb(44, 62, 80);
        internal static readonly Color PrimaryDark = Color.FromArgb(52, 73, 94);
        internal static readonly Color Accent = Color.FromArgb(52, 152, 219);
        internal static readonly Color Background = Color.FromArgb(236, 240, 241);
        internal static readonly Color Surface = Color.White;
        internal static readonly Color Border = Color.FromArgb(189, 195, 199);
        internal static readonly Color TextPrimary = Color.FromArgb(44, 62, 80);
        internal static readonly Color TextSecondary = Color.FromArgb(127, 140, 141);
        internal static readonly Color DGVHeaderBg = Color.White;
        internal static readonly Color DGVRowAlt = Color.White;
        internal static readonly Color DGVSelection = Color.White;
        internal static readonly Color BtnAdd = Color.FromArgb(39, 174, 96);
        internal static readonly Color BtnAddHover = Color.FromArgb(46, 204, 113);
        internal static readonly Color BtnEdit = Color.FromArgb(243, 156, 18);
        internal static readonly Color BtnEditHover = Color.FromArgb(241, 196, 15);
        internal static readonly Color BtnSave = Color.FromArgb(41, 128, 185);
        internal static readonly Color BtnSaveHover = Color.FromArgb(52, 152, 219);
        internal static readonly Color BtnDelete = Color.FromArgb(231, 76, 60);
        internal static readonly Color BtnDeleteHover = Color.FromArgb(236, 112, 99);
        internal static readonly Color BtnCancel = Color.FromArgb(149, 165, 166);
        internal static readonly Color BtnCancelHover = Color.FromArgb(189, 195, 199);
        internal static readonly Color BtnSearch = Color.FromArgb(22, 160, 133);
        internal static readonly Color BtnSearchHover = Color.FromArgb(26, 188, 156);

        internal static void SetPlaceholder(TextBox tb, string text)
        {
            tb.Text = text;
            tb.ForeColor = Color.Gray;
            tb.Enter += (_, _) => { if (tb.Text == text) { tb.Text = ""; tb.ForeColor = Color.Black; } };
            tb.Leave += (_, _) => { if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = text; tb.ForeColor = Color.Gray; } };
        }

        internal static void SetupSearch(TextBox txt, Button btn, string placeholder, Action<string> onSearch)
        {
            SetPlaceholder(txt, placeholder);
            txt.BackColor = Color.White;
            RepositionSearchControls(txt, btn);
            if (txt.FindForm() is Form form)
            {
                form.Load += (_, _) => RepositionSearchControls(txt, btn);
                form.Shown += (_, _) => RepositionSearchControls(txt, btn);
                form.Resize += (_, _) => RepositionSearchControls(txt, btn);
            }
        }

        internal static void RepositionSearchControls(TextBox txt, Button btn)
        {
            if (txt.IsDisposed || btn.IsDisposed) return;
            if (txt.Parent is Panel pnl && txt.Parent == btn.Parent)
            {
                txt.Left = Math.Max(0, pnl.ClientSize.Width - txt.Width - btn.Width - 25);
                btn.Left = Math.Max(0, pnl.ClientSize.Width - btn.Width - 12);
                txt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }
        }

        internal static void StyleDGV(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Surface;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.GridColor = Color.FromArgb(220, 220, 220);
            dgv.RowTemplate.Height = 36;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 30, 30),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Padding = new Padding(0, 6, 0, 6),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 40;
            foreach (DataGridViewColumn col in dgv.Columns)
                col.HeaderCell.Style = new DataGridViewCellStyle
                {
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(30, 30, 30),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Padding = new Padding(0, 6, 0, 6),
                    Alignment = DataGridViewContentAlignment.MiddleLeft
                };
            dgv.Invalidate();
            dgv.RowsDefaultCellStyle.BackColor = Surface;
            dgv.RowsDefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
            dgv.RowsDefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgv.RowsDefaultCellStyle.SelectionBackColor = DGVSelection;
            dgv.RowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 30, 30);
            dgv.RowsDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = DGVRowAlt;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
            dgv.AlternatingRowsDefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = DGVSelection;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 30, 30);
            dgv.AlternatingRowsDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
        }

        internal static void SetupSNColumn(DataGridView dgv)
        {
            dgv.RowHeadersVisible = true;
            dgv.RowHeadersWidth = 50;
            dgv.TopLeftHeaderCell.Value = "S.N.";
            dgv.RowHeadersDefaultCellStyle.BackColor = DGVHeaderBg;
            dgv.RowHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
            dgv.RowHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.RowHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.RowPostPaint += (s, e) =>
            {
                using var brush = new SolidBrush(Color.FromArgb(30, 30, 30));
                e.Graphics.DrawString((e.RowIndex + 1).ToString(), new Font("Segoe UI", 10F), brush,
                    e.RowBounds.Location.X + 16, e.RowBounds.Location.Y + 8);
            };
        }

        internal enum Action { Add, Edit, Save, Delete, Cancel, Search, Logout, Nav, Primary }

        private static void StyleButton(Button btn, Color backColor, Color hoverColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.MouseEnter += (_, _) => btn.BackColor = hoverColor;
            btn.MouseLeave += (_, _) => btn.BackColor = backColor;
        }

        internal static void StyleActionButton(Button btn, Action action)
        {
            switch (action)
            {
                case Action.Add:    StyleButton(btn, BtnAdd, BtnAddHover); break;
                case Action.Edit:   StyleButton(btn, BtnEdit, BtnEditHover); break;
                case Action.Save:   StyleButton(btn, BtnSave, BtnSaveHover); break;
                case Action.Delete: StyleButton(btn, BtnDelete, BtnDeleteHover); break;
                case Action.Cancel: StyleButton(btn, BtnCancel, BtnCancelHover); break;
                case Action.Search: StyleButton(btn, BtnSearch, BtnSearchHover); break;
                case Action.Logout: StyleButton(btn, Color.FromArgb(230, 230, 230), Color.FromArgb(200, 200, 200)); btn.ForeColor = Color.FromArgb(30, 30, 30); break;
                case Action.Nav:
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = Surface;
                    btn.ForeColor = TextPrimary;
                    btn.Font = new Font("Segoe UI", 9F);
                    btn.Cursor = Cursors.Hand;
                    btn.TextAlign = ContentAlignment.MiddleLeft;
                    btn.UseVisualStyleBackColor = false;
                    btn.MouseEnter += (_, _) => { btn.BackColor = Color.FromArgb(52, 152, 219); btn.ForeColor = Color.White; };
                    btn.MouseLeave += (_, _) => { btn.BackColor = Surface; btn.ForeColor = TextPrimary; };
                    break;
                case Action.Primary:
                    StyleButton(btn, Accent, Color.FromArgb(41, 128, 185));
                    break;
            }
        }

        internal static bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return true;
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email.Trim();
            }
            catch { return false; }
        }

        internal static bool IsValidYear(string? year, out int y)
        {
            return int.TryParse(year, out y) && y >= 1900 && y <= 2100;
        }

        internal static bool IsPositiveDecimal(string? s, out decimal d)
        {
            return decimal.TryParse(s, out d) && d > 0;
        }

        internal static bool IsNonNegativeDecimal(string? s, out decimal d)
        {
            return decimal.TryParse(s, out d) && d >= 0;
        }

        internal static bool IsPositiveInt(string? s, out int i)
        {
            return int.TryParse(s, out i) && i > 0;
        }

        internal static void Name_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        internal static void DigitsOnly_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        internal static void Decimal_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;
            if (e.KeyChar == '.' && sender is TextBox tb && tb.Text.Contains('.'))
                e.Handled = true;
        }

        internal static void InjectSidebar(Form form)
        {
            if (SuppressSidebar) return;
            var sidebar = new SidebarControl();
            form.Controls.Add(sidebar);

            var list = new Control[form.Controls.Count];
            form.Controls.CopyTo(list, 0);
            foreach (var ctrl in list)
            {
                if (ctrl == sidebar) continue;

                if (ctrl is Panel { Dock: DockStyle.Top } pnl)
                {
                    pnl.BackColor = Color.FromArgb(52, 73, 94);
                    foreach (Control child in pnl.Controls)
                    {
                        if (child is Label lbl && lbl.Font.Bold)
                            lbl.ForeColor = Color.FromArgb(30, 30, 30);
                    }
                }

                if (ctrl.Dock == DockStyle.None)
                    ctrl.Left += SidebarControl.WIDTH;
            }
        }

        internal static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, 100_000, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        internal static bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split(':');
            if (parts.Length != 2) return false;
            try
            {
                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] hash = Convert.FromBase64String(parts[1]);
                byte[] test = Rfc2898DeriveBytes.Pbkdf2(
                    password, salt, 100_000, HashAlgorithmName.SHA256, 32);
                return CryptographicOperations.FixedTimeEquals(hash, test);
            }
            catch { return false; }
        }
    }
}
