using System;
using System.Windows.Forms;

namespace MediaDB.Dialogs
{
    public class FilmDialog : BaseDialog
    {
        private readonly DatabaseHelper _db;
        private readonly int? _id;
        private readonly TextBox _title;
        private readonly NumericUpDown _year;

        // Add mode
        public FilmDialog(DatabaseHelper db) : this(db, null, "", DateTime.Now.Year) { }

        // Edit mode
        public FilmDialog(DatabaseHelper db, int id, string title, int year)
            : this(db, (int?)id, title, year) { }

        private FilmDialog(DatabaseHelper db, int? id, string title, int year)
            : base(id == null ? "Add Film" : "Edit Film")
        {
            _db    = db;
            _id    = id;
            _title = Txt(title);
            _year  = Num(year);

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
                _db.InsertFilm(_title.Text.Trim(), (int)_year.Value);
            else
                _db.UpdateFilm(_id.Value, _title.Text.Trim(), (int)_year.Value);
        }
    }
}
