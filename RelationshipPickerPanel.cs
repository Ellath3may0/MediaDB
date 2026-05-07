using MediaDB.Dialogs;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MediaDB
{
    
    public class RelationshipPickerPanel : Panel
    {
        private readonly ListBox _current;
        private readonly ListBox _available;
        private readonly Func<DataTable> _loadCurrent;
        private readonly Func<DataTable> _loadAll;
        private readonly Action<int> _add;
        private readonly Action<int> _remove;

        public RelationshipPickerPanel(
            string role,
            Func<DataTable> loadCurrent,
            Func<DataTable> loadAll,
            Action<int> add,
            Action<int> remove)
        {
            _loadCurrent = loadCurrent;
            _loadAll     = loadAll;
            _add         = add;
            _remove      = remove;

            _current   = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false };
            _available = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false };

            var leftPanel  = Pane(_current,   $"Current {role}");
            var rightPanel = Pane(_available, "All People");

            var addBtn = Btn("◄ Add", (_, __) => Transfer(_available, _current, _add));
            var removeBtn = Btn("Remove ►", (_, __) => Transfer(_current, _available, _remove));

            var midPanel = new Panel { Width = 100, Dock = DockStyle.None };
            midPanel.Controls.Add(removeBtn);
            midPanel.Controls.Add(addBtn);
            addBtn.Location    = new Point(10, 80);
            removeBtn.Location = new Point(10, 116);

            var split = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 3,
                RowCount    = 1
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            split.Controls.Add(leftPanel,  0, 0);
            split.Controls.Add(midPanel,   1, 0);
            split.Controls.Add(rightPanel, 2, 0);

            Dock = DockStyle.Fill;
            Controls.Add(split);

            Refresh();
        }

        public new void Refresh()
        {
            PopulateList(_current,   _loadCurrent);
            PopulateList(_available, _loadAll);

            // Remove already-assigned people from the available list
            var currentIds = new System.Collections.Generic.HashSet<int>();
            foreach (IdItem item in _current.Items)
                currentIds.Add(item.Id);

            for (int i = _available.Items.Count - 1; i >= 0; i--)
                if (_available.Items[i] is IdItem item && currentIds.Contains(item.Id))
                    _available.Items.RemoveAt(i);
        }

        private static void PopulateList(ListBox lb, Func<DataTable> load)
        {
            lb.Items.Clear();
            var dt = load();
            foreach (DataRow row in dt.Rows)
                lb.Items.Add(new IdItem(Convert.ToInt32(row["ID"]), row["Name"].ToString()!));
        }

        private void Transfer(ListBox source, ListBox dest, Action<int> dbAction)
        {
            if (source.SelectedItem is not IdItem item) return;
            dbAction(item.Id);
            source.Items.Remove(item);
            dest.Items.Add(item);
        }

        private static Panel Pane(ListBox lb, string caption)
        {
            var label = new Label
            {
                Text      = caption,
                Dock      = DockStyle.Top,
                Height    = 22,
                Font      = new Font(SystemFonts.DefaultFont, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var p = new Panel { Dock = DockStyle.Fill };
            p.Controls.Add(lb);
            p.Controls.Add(label);
            return p;
        }

        private static Button Btn(string text, EventHandler click)
        {
            var b = new Button { Text = text, Width = 80 };
            b.Click += click;
            return b;
        }
    }
}
