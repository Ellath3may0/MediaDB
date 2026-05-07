using System.Drawing;
using System.Windows.Forms;

namespace MediaDB.Dialogs
{
    public class FilmRelationshipsDialog : Form
    {
        public FilmRelationshipsDialog(DatabaseHelper db, int filmId, string filmTitle)
        {
            Text = $"Cast & Crew — {filmTitle}";
            Size = new Size(640, 480);
            MinimumSize = new Size(500, 380);
            StartPosition = FormStartPosition.CenterParent;

            var tabs = new TabControl { Dock = DockStyle.Fill };

            tabs.TabPages.Add(MakeTab("🎬 Directors", new RelationshipPickerPanel(
                "Directors",
                () => db.GetFilmDirectors(filmId),
                () => db.GetPeopleDropdown(),
                p  => db.AddFilmDirector(p, filmId),
                p  => db.RemoveFilmDirector(p, filmId))));

            tabs.TabPages.Add(MakeTab("🎥 Producers", new RelationshipPickerPanel(
                "Producers",
                () => db.GetFilmProducers(filmId),
                () => db.GetPeopleDropdown(),
                p  => db.AddFilmProducer(p, filmId),
                p  => db.RemoveFilmProducer(p, filmId))));

            tabs.TabPages.Add(MakeTab("🌟 Actors", new RelationshipPickerPanel(
                "Actors",
                () => db.GetFilmActors(filmId),
                () => db.GetPeopleDropdown(),
                p  => db.AddFilmActor(p, filmId),
                p  => db.RemoveFilmActor(p, filmId))));

            var closeBtn = new Button
            {
                Text   = "Close",
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                DialogResult = DialogResult.OK,
                Width  = 80
            };
            var footer = new Panel { Dock = DockStyle.Bottom, Height = 38 };
            var flow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding       = new Padding(4, 2, 4, 2)
            };
            flow.Controls.Add(closeBtn);
            footer.Controls.Add(flow);

            Controls.Add(tabs);
            Controls.Add(footer);
            AcceptButton = closeBtn;
        }

        private static TabPage MakeTab(string name, RelationshipPickerPanel panel)
        {
            var tab = new TabPage(name) { Padding = new Padding(8) };
            tab.Controls.Add(panel);
            return tab;
        }
    }
}
