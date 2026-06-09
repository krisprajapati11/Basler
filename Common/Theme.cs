using System;
using System.Drawing;
using System.Windows.Forms;

namespace ConfigEditor.Common
{
    /// <summary>
    /// Centralised palette + styling helpers used across the app. Every form
    /// should pull colours and applied-styles from here so the brand look
    /// stays consistent — no scattered RGB literals in Designer files.
    ///
    /// Reference colour: the muted dark-teal/forest green shown on the
    /// Tracksure brand splash (the ✔ "ok" button in the original screenshot).
    /// </summary>
    internal static class Theme
    {
        /// <summary>Primary brand colour — muted dark teal/forest green (~#2D4A48). Used for buttons, tabs, headers.</summary>
        public static readonly Color PrimaryDark = Color.FromArgb(45, 74, 72); // #2D4A48

        /// <summary>Hover / selected accent — slightly lighter than PrimaryDark.</summary>
        public static readonly Color PrimaryAccent = Color.FromArgb(62, 96, 93); // #3E605D

        /// <summary>Border highlight for focused/selected tab.</summary>
        public static readonly Color PrimaryHighlight = Color.FromArgb(85, 130, 125); // #55827D

        /// <summary>Subtle near-white surface used for cards that sit on top of PrimaryDark.</summary>
        public static readonly Color Surface = Color.FromArgb(245, 247, 248); // #F5F7F8

        /// <summary>White text — for content drawn on top of <see cref="PrimaryDark"/>.</summary>
        public static readonly Color TextOnDark = Color.White;

        /// <summary>Standard dark text on light backgrounds.</summary>
        public static readonly Color TextOnLight = Color.FromArgb(30, 40, 45);

        /// <summary>Soft danger tone — used for Delete to remain perceptually distinct without breaking the brand palette.</summary>
        public static readonly Color Danger = Color.FromArgb(150, 60, 60); // #963C3C

        // ===================================================================
        //  Button styling
        // ===================================================================

        /// <summary>
        /// Apply the standard brand look to a button: dark-teal background,
        /// white text/icon, flat style with a thin white border so the button
        /// stays clearly defined against the dark form background.
        /// </summary>
        public static void StylePrimaryButton(Button btn)
        {
            if (btn == null) return;
            btn.BackColor = PrimaryDark;
            btn.ForeColor = TextOnDark;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize  = 1;
            btn.FlatAppearance.BorderColor = TextOnDark; // white outline
            btn.FlatAppearance.MouseOverBackColor = PrimaryAccent;
            btn.FlatAppearance.MouseDownBackColor = PrimaryHighlight;
            btn.UseVisualStyleBackColor = false;
        }

        /// <summary>
        /// Walks the entire control tree under <paramref name="root"/> and
        /// applies the primary button style to every <see cref="Button"/>
        /// it finds — saves having to touch each Designer file individually.
        /// Skip controls whose <see cref="Control.Tag"/> equals "no-theme"
        /// if a caller ever needs an opt-out.
        /// </summary>
        public static void ApplyToAllButtons(Control root)
        {
            if (root == null) return;
            foreach (Control c in root.Controls)
            {
                if (c is Button b && !(b.Tag is string s && s == "no-theme"))
                    StylePrimaryButton(b);
                if (c.HasChildren)
                    ApplyToAllButtons(c);
            }
        }

        // ===================================================================
        //  Dark background recursion (forms, panels, group boxes, labels…)
        // ===================================================================

        /// <summary>
        /// Paint <paramref name="root"/> and every descendant with the brand
        /// dark palette. Touches container surfaces and text-bearing controls
        /// (Form / Panel / TabPage / GroupBox / Label / CheckBox / RadioButton
        /// / DataGridView) but deliberately leaves data-entry controls
        /// (TextBox / ComboBox) and visual controls (PictureBox / ProgressBar /
        /// Button) alone — those need their existing readability or are
        /// styled elsewhere (Buttons via <see cref="ApplyToAllButtons"/>).
        /// </summary>
        public static void ApplyDarkBackgroundRecursive(Control root)
        {
            if (root == null) return;
            PaintOne(root);
            foreach (Control c in root.Controls)
                ApplyDarkBackgroundRecursive(c);
        }

        private static void PaintOne(Control c)
        {
            switch (c)
            {
                case Form form:
                    form.BackColor = PrimaryDark;
                    form.ForeColor = TextOnDark;
                    break;

                case TabPage tabPage:
                    // VisualStyles overrides BackColor unless we opt out.
                    tabPage.UseVisualStyleBackColor = false;
                    tabPage.BackColor = PrimaryDark;
                    tabPage.ForeColor = TextOnDark;
                    break;

                case Panel panel:
                    panel.BackColor = PrimaryDark;
                    panel.ForeColor = TextOnDark;
                    break;

                case GroupBox grp:
                    grp.BackColor = PrimaryDark;
                    grp.ForeColor = TextOnDark;
                    break;

                case Label lbl:
                    lbl.BackColor = Color.Transparent;
                    lbl.ForeColor = TextOnDark;
                    break;

                case CheckBox chk:
                    chk.BackColor = Color.Transparent;
                    chk.ForeColor = TextOnDark;
                    break;

                case RadioButton rdo:
                    rdo.BackColor = Color.Transparent;
                    rdo.ForeColor = TextOnDark;
                    break;

                case DataGridView dgv:
                    StyleDataGridView(dgv);
                    break;

                // TextBox, ComboBox, PictureBox, ProgressBar, Button —
                // intentionally left at their existing palette.
            }
        }

        /// <summary>
        /// Repaint a <see cref="DataGridView"/> to match the brand reference:
        /// a clean light "card" sitting on top of the dark backdrop. Cells use
        /// white background with dark text (highly readable), headers are a
        /// slight grey for subtle separation, selection uses a soft teal tint
        /// derived from the brand accent.
        ///
        /// <c>EnableHeadersVisualStyles</c> is turned off so the OS theme
        /// stops overriding our header colours.
        /// </summary>
        public static void StyleDataGridView(DataGridView dgv)
        {
            if (dgv == null) return;

            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor           = Color.White;
            dgv.GridColor                 = Color.FromArgb(220, 225, 228); // soft light-grey lines
            dgv.BorderStyle               = BorderStyle.FixedSingle;

            // Columns fill the available width proportionally. Existing
            // <c>Width</c> values defined in the Designer become FillWeights —
            // so a 240/240/170/170 layout keeps the same ratio just stretched
            // to whatever real estate the grid has after the form is resized.
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Cells — white, dark text. Selection picks up the brand accent
            // but stays light enough that the highlighted row text remains
            // readable (we keep dark text on a tinted background).
            dgv.DefaultCellStyle.BackColor          = Color.White;
            dgv.DefaultCellStyle.ForeColor          = TextOnLight;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(205, 225, 222); // pale teal tint
            dgv.DefaultCellStyle.SelectionForeColor = TextOnLight;

            // Column headers — a touch darker than rows so they read as a
            // separate band, while still in the light palette.
            dgv.ColumnHeadersDefaultCellStyle.BackColor          = Color.FromArgb(235, 238, 240);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor          = TextOnLight;
            dgv.ColumnHeadersDefaultCellStyle.Font               = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 238, 240);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextOnLight;

            // Row headers (the little column on the left)
            dgv.RowHeadersDefaultCellStyle.BackColor          = Color.FromArgb(235, 238, 240);
            dgv.RowHeadersDefaultCellStyle.ForeColor          = TextOnLight;
            dgv.RowHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(205, 225, 222);
            dgv.RowHeadersDefaultCellStyle.SelectionForeColor = TextOnLight;
        }

        // ===================================================================
        //  Tab styling
        // ===================================================================

        /// <summary>
        /// Switch a <see cref="TabControl"/> to owner-drawn mode and paint its
        /// tabs with the brand palette. Idempotent — calling twice is a no-op
        /// for the handler because we use a named method.
        /// </summary>
        public static void StyleTabControl(TabControl tabs)
        {
            if (tabs == null) return;
            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.ItemSize = new Size(180, 36);
            // Detach first so re-applying doesn't stack subscriptions.
            tabs.DrawItem -= TabControl_DrawItem;
            tabs.DrawItem += TabControl_DrawItem;
        }

        /// <summary>
        /// Style a step-process <see cref="TabControl"/> — same brand
        /// owner-drawing as <see cref="StyleTabControl"/>, but each tab fills
        /// an equal share of the strip width (so 2 step tabs sit at 50% each,
        /// 3 at 33%, etc.) and the headers use a larger, bold font.
        ///
        /// The tab width is recomputed on every SizeChanged so the layout
        /// holds when the form is maximised or resized later.
        /// </summary>
        public static void StyleStepTabControl(TabControl tabs)
        {
            if (tabs == null) return;
            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.SizeMode = TabSizeMode.Fixed;
            // Smaller font keeps the header strip from looking oversized on
            // wide monitors. Tab height is set in UpdateStepTabsWidth below.
            tabs.Font     = new Font("Segoe UI", 10F, FontStyle.Bold);
            UpdateStepTabsWidth(tabs);

            tabs.SizeChanged -= StepTabs_SizeChanged;
            tabs.SizeChanged += StepTabs_SizeChanged;
            tabs.DrawItem    -= TabControl_DrawItem;
            tabs.DrawItem    += TabControl_DrawItem;
        }

        private static void StepTabs_SizeChanged(object? sender, EventArgs e)
        {
            if (sender is TabControl tabs)
                UpdateStepTabsWidth(tabs);
        }

        /// <summary>
        /// Sets <see cref="TabControl.ItemSize"/> so each tab gets parent-width / tabCount.
        /// Public so callers can re-force the calc after Form.Shown (the
        /// SizeChanged event sometimes fires with the design-time size,
        /// which makes the strip look tiny when the form opens Maximized).
        /// </summary>
        public static void UpdateStepTabsWidth(TabControl tabs)
        {
            if (tabs == null) return;
            int count = tabs.TabPages.Count;
            if (count == 0) return;

            // Use the wider of Width / ClientSize.Width — different parents
            // populate one or the other depending on Dock/Anchor settings.
            int strip = Math.Max(tabs.Width, tabs.ClientSize.Width);
            // Subtract a small margin so the sum of tab widths is reliably less
            // than the strip width; otherwise rounding can push the layout one
            // pixel over and Windows shows the prev/next chevrons even when
            // every tab visibly fits.
            int width = Math.Max(80, (strip - 4) / count);
            const int height = 30;
            if (tabs.ItemSize.Width != width || tabs.ItemSize.Height != height)
            {
                tabs.ItemSize = new Size(width, height);
                // Force a repaint — Windows occasionally caches the previous
                // strip layout, especially when DrawMode=OwnerDrawFixed.
                tabs.Invalidate();
            }
        }

        private static void TabControl_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not TabControl tabs) return;
            if (e.Index < 0 || e.Index >= tabs.TabPages.Count) return;

            TabPage page = tabs.TabPages[e.Index];
            Rectangle rect = tabs.GetTabRect(e.Index);
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected
                            || tabs.SelectedIndex == e.Index;

            // Background fill — accent when selected, primary otherwise.
            using (var bg = new SolidBrush(selected ? PrimaryAccent : PrimaryDark))
                e.Graphics.FillRectangle(bg, rect);

            // Bottom highlight bar for the selected tab — white underline to
            // match the brand reference (clean affordance against the dark
            // teal tab strip, without relying on system theming).
            if (selected)
            {
                using var hi = new SolidBrush(TextOnDark);
                e.Graphics.FillRectangle(hi, new Rectangle(rect.Left, rect.Bottom - 3, rect.Width, 3));
            }

            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                tabs.Font,
                rect,
                TextOnDark,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }
}
