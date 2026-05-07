using System.Drawing;
using System.Windows.Forms;

namespace MediaDB.Dialogs
{
    public class EpisodeRelationshipsDialog : Form
    {
        public EpisodeRelationshipsDialog(DatabaseHelper db, int episodeId, string episodeTitle)
        {
            Text = $"Cast & Crew — {episodeTitle}";
            Size = new Size(640, 480);
            MinimumSize = new Size(500, 380);
            StartPosition = FormStartPosition.CenterParent;

            var tabs = new TabControl { Dock = DockStyle.Fill };

            tabs.TabPages.Add(MakeTab("🎬 Directors", new RelationshipPickerPanel(
                "Directors",
                () => db.GetEpisodeDirectors(episodeId),
                () => db.GetPeopleDropdown(),
                p  => db.AddEpisodeDirector(p, episodeId),
                p  => db.RemoveEpisodeDirector(p, episodeId))));

            tabs.TabPages.Add(MakeTab("🌟 Actors", new RelationshipPickerPanel(
                "Actors",
                () => db.GetEpisodeActors(episodeId),
                () => db.GetPeopleDropdown(),
                p  => db.AddEpisodeActor(p, episodeId),
                p  => db.RemoveEpisodeActor(p, episodeId))));

            var closeBtn = new Button
            {
                Text         = "Close",
                DialogResult = DialogResult.OK,
                Width        = 80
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
