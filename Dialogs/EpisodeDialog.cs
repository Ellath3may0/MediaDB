using System;
using System.Data;
using System.Windows.Forms;

namespace MediaDB.Dialogs
{
    public class EpisodeDialog : BaseDialog
    {
        private readonly DatabaseHelper _db;
        private readonly int? _id;
        private readonly ComboBox _seasonCb;
        private readonly NumericUpDown _index;
        private readonly TextBox _title;
        private readonly NumericUpDown _year;

        // Add mode
        public EpisodeDialog(DatabaseHelper db) : this(db, null, null, 1, "", DateTime.Now.Year) { }

        // Edit mode
        public EpisodeDialog(DatabaseHelper db, int id, int seasonId, int index, string title, int year)
            : this(db, (int?)id, (int?)seasonId, index, title, year) { }

        private EpisodeDialog(DatabaseHelper db, int? id, int? currentSeasonId,
            int index, string title, int year)
            : base(id == null ? "Add Episode" : "Edit Episode")
        {
            _db       = db;
            _id       = id;
            _index    = Num(index, 1, 9999);
            _title    = Txt(title);
            _year     = Num(year == 0 ? DateTime.Now.Year : year);
            _seasonCb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width         = 260,
                Margin        = new System.Windows.Forms.Padding(0, 4, 0, 4)
            };

            LoadSeasons(currentSeasonId);

            var layout = BuildLayout(5);
            layout.Controls.Add(Lbl("Season:"), 0, 0); layout.Controls.Add(_seasonCb, 1, 0);
            layout.Controls.Add(Lbl("Index:"),  0, 1); layout.Controls.Add(_index,    1, 1);
            layout.Controls.Add(Lbl("Title:"),  0, 2); layout.Controls.Add(_title,    1, 2);
            layout.Controls.Add(Lbl("Year:"),   0, 3); layout.Controls.Add(_year,     1, 3);
            AddOkCancel(layout, 4, OnOk);
        }

        private void LoadSeasons(int? selectedId)
        {
            var dt = _db.GetSeasonsDropdown();
            _seasonCb.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                var item = new IdItem(Convert.ToInt32(row["ID"]), row["Label"].ToString()!);
                _seasonCb.Items.Add(item);
                if (selectedId.HasValue && item.Id == selectedId.Value)
                    _seasonCb.SelectedItem = item;
            }
            if (_seasonCb.SelectedItem == null && _seasonCb.Items.Count > 0)
                _seasonCb.SelectedIndex = 0;
        }

        private void OnOk(object? s, EventArgs e)
        {
            if (_seasonCb.SelectedItem is not IdItem season)
            {
                Error("Please select a season. Add one in the Seasons tab first.");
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
                _db.InsertEpisode(season.Id, (int)_index.Value, _title.Text.Trim(), (int)_year.Value);
            else
                _db.UpdateEpisode(_id.Value, season.Id, (int)_index.Value, _title.Text.Trim(), (int)_year.Value);
        }
    }
}
