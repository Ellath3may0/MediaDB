using System.Drawing;
using System.Windows.Forms;

namespace MediaDB.Dialogs
{
    /// <summary>
    /// Base class for all add/edit dialogs.
    /// Provides layout helpers and a standard OK/Cancel footer.
    /// </summary>
    public abstract class BaseDialog : Form
    {
        protected BaseDialog(string title)
        {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
        }

        /// <summary>Builds the TableLayoutPanel form body and wires OK/Cancel.</summary>
        protected TableLayoutPanel BuildLayout(int rows)
        {
            var layout = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = rows,
                AutoSize = true,
                Padding = new Padding(14),
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(layout);
            return layout;
        }

        protected void AddOkCancel(TableLayoutPanel layout, int row,
            System.EventHandler okAction)
        {
            var ok     = new Button { Text = "OK",     Width = 80, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", Width = 80, DialogResult = DialogResult.Cancel };
            ok.Click += okAction;
            AcceptButton = ok;
            CancelButton = cancel;

            var flow = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                Anchor = AnchorStyles.Right
            };
            flow.Controls.AddRange(new Control[] { cancel, ok });

            layout.SetColumnSpan(flow, 2);
            layout.Controls.Add(flow, 0, row);
        }

        protected static Label Lbl(string text) => new Label
        {
            Text = text,
            AutoSize = true,
            Margin = new Padding(0, 7, 8, 0),
            TextAlign = System.Drawing.ContentAlignment.MiddleRight
        };

        protected static TextBox Txt(string value = "", int width = 260) => new TextBox
        {
            Text = value,
            Width = width,
            Margin = new Padding(0, 4, 0, 4)
        };

        protected static NumericUpDown Num(int value, int min = 1888, int max = 2100)
        {
            var n = new NumericUpDown();
            n.Minimum = min;
            n.Maximum = max;
            n.Value = value;

            return n;
        }

        protected static void Error(string msg) =>
            MessageBox.Show(msg, "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
