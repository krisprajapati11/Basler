using System;
using System.Windows.Forms;
using ConfigEditor.Common;
using ConfigEditor.Models;

namespace ConfigEditor
{
    /// <summary>
    /// Modal dialog used by the Product Config tab's Add and Edit buttons.
    ///
    /// Caller flow:
    ///   * For Add: <c>new ProductWeightDialog()</c> — opens with empty fields.
    ///   * For Edit: <c>new ProductWeightDialog(existing)</c> — opens pre-filled.
    /// On <see cref="DialogResult.OK"/> the caller reads <see cref="Value"/> and
    /// inserts/updates the row in the grid. Save-to-database happens only when
    /// the user clicks the main "Save to Database" button on the tab.
    ///
    /// Product Class behavior:
    ///   The Class field auto-derives from Product Name by uppercasing and
    ///   replacing spaces with underscores (e.g. "Full Cream Milk 500ml" ->
    ///   "FULL_CREAM_MILK_500ML"). Once the user manually edits the Class
    ///   field, auto-derivation stops so we don't clobber their override.
    /// </summary>
    public partial class ProductWeightDialog : Form
    {
        // True once the user has typed/edited the Class field by hand.
        // We track this so that subsequent edits to Product Name don't wipe
        // out an intentional override.
        private bool _classManuallyEdited;

        // Set to true while we're programmatically writing to txtClass so the
        // TextChanged handler doesn't mistake the change for a user edit.
        private bool _suppressClassChange;

        /// <summary>The product/class/min/max values currently in the dialog inputs.</summary>
        public WeightConfig Value
        {
            get => new WeightConfig
            {
                Product      = txtProduct.Text.Trim(),
                ProductClass = txtClass.Text.Trim(),
                MinWeight    = txtMin.Text.Trim(),
                MaxWeight    = txtMax.Text.Trim(),
            };
        }

        public ProductWeightDialog() : this(null) { }

        public ProductWeightDialog(WeightConfig? existing)
        {
            InitializeComponent();

            if (existing != null)
            {
                Text = "Edit Product Weight";
                SetClassProgrammatically(existing.ProductClass);
                txtProduct.Text = existing.Product;
                txtMin.Text     = existing.MinWeight;
                txtMax.Text     = existing.MaxWeight;
                // When editing an existing row that already has a class value,
                // treat it as user-set so we don't overwrite it if they tweak
                // the name. (If the class was empty, leave the auto flag off
                // so the derived value flows in as they type.)
                _classManuallyEdited = !string.IsNullOrWhiteSpace(existing.ProductClass);
            }
            else
            {
                Text = "Add Product Weight";
            }

            txtProduct.TextChanged += TxtProduct_TextChanged;
            txtClass.TextChanged   += TxtClass_TextChanged;

            // Brand palette: dark backdrop + white labels, plus button styling.
            Theme.ApplyDarkBackgroundRecursive(this);
            Theme.ApplyToAllButtons(this);
        }

        /// <summary>
        /// When Product Name changes, regenerate the Class field — unless the
        /// user has explicitly typed something into Class already.
        /// </summary>
        private void TxtProduct_TextChanged(object? sender, EventArgs e)
        {
            if (_classManuallyEdited) return;
            SetClassProgrammatically(WeightConfig.DeriveClassFromName(txtProduct.Text));
        }

        /// <summary>
        /// Any edit to Class that didn't come from us flips the manual flag,
        /// pinning the user's value against future Product-name changes.
        /// Clearing the field re-enables auto-derive.
        /// </summary>
        private void TxtClass_TextChanged(object? sender, EventArgs e)
        {
            if (_suppressClassChange) return;
            _classManuallyEdited = !string.IsNullOrWhiteSpace(txtClass.Text);
        }

        /// <summary>Set txtClass without flipping the manual-edit flag.</summary>
        private void SetClassProgrammatically(string value)
        {
            _suppressClassChange = true;
            try { txtClass.Text = value ?? string.Empty; }
            finally { _suppressClassChange = false; }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // Light validation — we don't enforce numeric Min/Max here because the
            // grid traditionally accepts arbitrary text and the legacy XML didn't
            // either. Empty Product is the only hard requirement.
            if (string.IsNullOrWhiteSpace(txtProduct.Text))
            {
                MessageBox.Show(this, "Product name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProduct.Focus();
                return;
            }

            // If the class is still blank (e.g. user cleared it), fill in the
            // derived value at OK time so we never persist an empty class.
            if (string.IsNullOrWhiteSpace(txtClass.Text))
                SetClassProgrammatically(WeightConfig.DeriveClassFromName(txtProduct.Text));

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
