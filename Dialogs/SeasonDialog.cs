using System;
using System.Data;
using System.Windows.Forms;

namespace MediaDB.Dialogs
{
    public class SeasonDialog : BaseDialog
    {
        private readonly DatabaseHelper _db;
        private readonly int? _id;
        private readonly ComboBox _seriesCb;
        private readonly NumericUpDown _index;
        private readonly TextBox _title;
        private readonly NumericUpDown _year;

        // Add mode
        public SeasonDialog(DatabaseHelper db) : this(db, null, null, 1, "", DateTime.Now.Year) { }

        // Edit mode
        public SeasonDialog(DatabaseHelper db, int id, int seriesId, int index, string title, int year)
            : this(db, (int?)id, (int?)seriesId, index, title, year) { }

        private SeasonDialog(DatabaseHelper db, int? id, int? currentSeriesId,
            int index, string title, int year)
            : base(id == null ? "Add Season" : "Edit Season")
        {
            _db       = db;
            _id       = id;
            _index    = Num(index, 1, 999);
            _title    = Txt(title);
            _year     = Num(year == 0 ? DateTime.Now.Year : year);
            _seriesCb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width         = 260,
                Margin        = new Padding(0, 4, 0, 4)
            };

            LoadSeries(currentSeriesId);

            var layout = BuildLayout(5);
            layout.Controls.Add(Lbl("Series:"),  0, 0); layout.Controls.Add(_seriesCb, 1, 0);
            layout.Controls.Add(Lbl("Index:"),   0, 1); layout.Controls.Add(_index,    1, 1);
            layout.Controls.Add(Lbl("Title:"),   0, 2); layout.Controls.Add(_title,    1, 2);
            layout.Controls.Add(Lbl("Year:"),    0, 3); layout.Controls.Add(_year,     1, 3);
            AddOkCancel(layout, 4, OnOk);
        }

        private void LoadSeries(int? selectedId)
        {
            var dt = _db.GetSeriesDropdown();
            _seriesCb.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                var item = new IdItem(Convert.ToInt32(row["ID"]), row["Title"].ToString()!);
                _seriesCb.Items.Add(item);
                if (selectedId.HasValue && item.Id == selectedId.Value)
                    _seriesCb.SelectedItem = item;
            }
            if (_seriesCb.SelectedItem == null && _seriesCb.Items.Count > 0)
                _seriesCb.SelectedIndex = 0;
        }

        private void OnOk(object? s, EventArgs e)
        {
            if (_seriesCb.SelectedItem is not IdItem series)
            {
                Error("Please select a series. Add one in the Series tab first.");
                DialogResult = DialogResult.None;
                return;
            }
            if (string.IsNullOrWhiteSpace(_title.Text))
            {
                Error("Title is required.");
                DialogResult = DialogResult.None;
                return;
            }

            if (_id == null)
                _db.InsertSeason(series.Id, (int)_index.Value, _title.Text.Trim(), (int)_year.Value);
            else
                _db.UpdateSeason(_id.Value, series.Id, (int)_index.Value, _title.Text.Trim(), (int)_year.Value);
        }
    }

    // Helper to bind ID+label in a ComboBox
    internal class IdItem
    {
        public int    Id    { get; }
        public string Label { get; }
        public IdItem(int id, string label) { Id = id; Label = label; }
        public override string ToString() => Label;
    }


}
