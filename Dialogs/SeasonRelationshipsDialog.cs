using System.Drawing;
using System.Windows.Forms;

namespace MediaDB.Dialogs
{
    public class SeasonRelationshipsDialog : Form
    {
        public SeasonRelationshipsDialog(DatabaseHelper db, int seasonId, string seasonTitle)
        {
            Text = $"Producers — {seasonTitle}";
            Size = new Size(600, 420);
            MinimumSize = new Size(480, 340);
            StartPosition = FormStartPosition.CenterParent;

            var picker = new RelationshipPickerPanel(
                "Producers",
                () => db.GetSeasonProducers(seasonId),
                () => db.GetPeopleDropdown(),
                p  => db.AddSeasonProducer(p, seasonId),
                p  => db.RemoveSeasonProducer(p, seasonId));

            var closeBtn = new Button
            {
                Text = "Close",
                DialogResult = DialogResult.OK,
                Width = 80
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

            Controls.Add(picker);
            Controls.Add(footer);
            AcceptButton = closeBtn;
        }
    }
}
