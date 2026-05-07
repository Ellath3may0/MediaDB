using System;
using System.Windows.Forms;

namespace MediaDB.Dialogs
{
    public class SeriesDialog : BaseDialog
    {
        private readonly DatabaseHelper _db;
        private readonly int? _id;
        private readonly TextBox _title;
        private readonly NumericUpDown _year;

        public SeriesDialog(DatabaseHelper db) : this(db, null, "", DateTime.Now.Year) { }

        public SeriesDialog(DatabaseHelper db, int id, string title, int year)
            : this(db, (int?)id, title, year) { }

        private SeriesDialog(DatabaseHelper db, int? id, string title, int year)
            : base(id == null ? "Add Series" : "Edit Series")
        {
            _db    = db;
            _id    = id;
            _title = Txt(title);
            _year  = Num(year == 0 ? DateTime.Now.Year : year);

            var layout = BuildLayout(3);
            layout.Controls.Add(Lbl("Title:"), 0, 0);
            layout.Controls.Add(_title,        1, 0);
            layout.Controls.Add(Lbl("Year:"),  0, 1);
            layout.Controls.Add(_year,         1, 1);
            AddOkCancel(layout, 2, OnOk);
        }

        private void OnOk(object? s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_title.Text))
            {
                Error("Title is required.");
                DialogResult = DialogResult.None;
                return;
            }

            if (_id == null)
                _db.InsertSeries(_title.Text.Trim(), (int)_year.Value);
            else
                _db.UpdateSeries(_id.Value, _title.Text.Trim(), (int)_year.Value);
        }
    }
}
