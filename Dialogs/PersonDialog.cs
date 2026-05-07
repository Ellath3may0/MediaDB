using System;
using System.Windows.Forms;

namespace MediaDB.Dialogs
{
    public class PersonDialog : BaseDialog
    {
        private readonly DatabaseHelper _db;
        private readonly int? _id;
        private readonly TextBox _fName;
        private readonly TextBox _lName;

        // Add mode
        public PersonDialog(DatabaseHelper db) : this(db, null, "", "") { }

        // Edit mode
        public PersonDialog(DatabaseHelper db, int id, string fName, string lName)
            : this(db, (int?)id, fName, lName) { }

        private PersonDialog(DatabaseHelper db, int? id, string fName, string lName)
            : base(id == null ? "Add Person" : "Edit Person")
        {
            _db    = db;
            _id    = id;
            _fName = Txt(fName);
            _lName = Txt(lName);

            var layout = BuildLayout(3);
            layout.Controls.Add(Lbl("First Name:"), 0, 0); layout.Controls.Add(_fName, 1, 0);
            layout.Controls.Add(Lbl("Last Name:"),  0, 1); layout.Controls.Add(_lName, 1, 1);
            AddOkCancel(layout, 2, OnOk);
        }

        private void OnOk(object? s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_fName.Text) || string.IsNullOrWhiteSpace(_lName.Text))
            {
                Error("Both first and last name are required.");
                DialogResult = DialogResult.None;
                return;
            }

            if (_id == null)
                _db.InsertPerson(_fName.Text.Trim(), _lName.Text.Trim());
            else
                _db.UpdatePerson(_id.Value, _fName.Text.Trim(), _lName.Text.Trim());
        }
    }
}
