using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MediaDB.Dialogs;

namespace MediaDB
{
    public class MainForm : Form
    {
        private readonly DatabaseHelper _db;
        private TabControl _tabs = null!;
        private DataGridView _filmGrid = null!, _seriesGrid = null!,
            _seasonGrid = null!, _episodeGrid = null!, _personGrid = null!;

        public MainForm()
        {
            _db = new DatabaseHelper();
            BuildUI();
            LoadAll();
        }

        //  UI Construction 

        private void BuildUI()
        {
            Text = "Media Database Manager";
            Size = new Size(960, 600);
            MinimumSize = new Size(720, 460);

            _tabs = new TabControl { Dock = DockStyle.Fill };
            Controls.Add(_tabs);

            _tabs.TabPages.Add(BuildFilmsTab());
            _tabs.TabPages.Add(BuildSeriesTab());
            _tabs.TabPages.Add(BuildSeasonsTab());
            _tabs.TabPages.Add(BuildEpisodesTab());
            _tabs.TabPages.Add(BuildPeopleTab());
        }

        private TabPage BuildFilmsTab()
        {
            _filmGrid = MakeGrid();
            _filmGrid.CellDoubleClick += (_, __) => EditFilm();

            var bar = MakeBar(
                ("➕ Add Film",          (_,__) => AddFilm()),
                ("✏️ Edit Film",         (_,__) => EditFilm()),
                ("🗑️ Delete Film",       (_,__) => DeleteFilm()),
                ("🎬 Cast & Crew",       (_,__) => ManageFilmRelationships()));

            return MakeTab("Films", _filmGrid, bar);
        }

        private TabPage BuildSeriesTab()
        {
            _seriesGrid = MakeGrid();
            _seriesGrid.CellDoubleClick += (_, __) => EditSeries();

            var bar = MakeBar(
                ("➕ Add Series",        (_,__) => AddSeries()),
                ("✏️ Edit Series",       (_,__) => EditSeries()),
                ("🗑️ Delete Series",     (_,__) => DeleteSeries()));

            return MakeTab("Series", _seriesGrid, bar);
        }

        private TabPage BuildSeasonsTab()
        {
            _seasonGrid = MakeGrid();
            _seasonGrid.CellDoubleClick += (_, __) => EditSeason();

            var bar = MakeBar(
                ("➕ Add Season",        (_,__) => AddSeason()),
                ("✏️ Edit Season",       (_,__) => EditSeason()),
                ("🗑️ Delete Season",     (_,__) => DeleteSeason()),
                ("👥 Producers",         (_,__) => ManageSeasonProducers()));

            return MakeTab("Seasons", _seasonGrid, bar);
        }

        private TabPage BuildEpisodesTab()
        {
            _episodeGrid = MakeGrid();
            _episodeGrid.CellDoubleClick += (_, __) => EditEpisode();

            var bar = MakeBar(
                ("➕ Add Episode",       (_,__) => AddEpisode()),
                ("✏️ Edit Episode",      (_,__) => EditEpisode()),
                ("🗑️ Delete Episode",    (_,__) => DeleteEpisode()),
                ("🎬 Cast & Crew",       (_,__) => ManageEpisodeRelationships()));

            return MakeTab("Episodes", _episodeGrid, bar);
        }

        private TabPage BuildPeopleTab()
        {
            _personGrid = MakeGrid();
            _personGrid.CellDoubleClick += (_, __) => EditPerson();

            var bar = MakeBar(
                ("➕ Add Person",        (_,__) => AddPerson()),
                ("✏️ Edit Person",       (_,__) => EditPerson()),
                ("🗑️ Delete Person",     (_,__) => DeletePerson()));

            return MakeTab("People", _personGrid, bar);
        }

        //  Helpers for building tabs 

        private static DataGridView MakeGrid() => new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
            BorderStyle = BorderStyle.None
        };

        private static Panel MakeBar(params (string label, EventHandler handler)[] buttons)
        {
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(4, 2, 4, 2),
                WrapContents = false
            };
            foreach (var (label, handler) in buttons)
            {
                var btn = new Button
                {
                    Text = label,
                    AutoSize = true,
                    Margin = new Padding(0, 0, 6, 0)
                };
                btn.Click += handler;
                flow.Controls.Add(btn);
            }
            var panel = new Panel { Dock = DockStyle.Bottom, Height = 38 };
            panel.Controls.Add(flow);
            return panel;
        }

        private static TabPage MakeTab(string name, DataGridView grid, Panel bar)
        {
            var tab = new TabPage(name);
            tab.Controls.Add(grid);
            tab.Controls.Add(bar);
            return tab;
        }

        //  Film actions 

        private void AddFilm()
        {
            using var dlg = new FilmDialog(_db);
            if (dlg.ShowDialog() == DialogResult.OK) LoadFilms();
        }

        private void EditFilm()
        {
            if (SelectedId(_filmGrid) is not int id) return;
            var row = _filmGrid.CurrentRow!;
            using var dlg = new FilmDialog(_db,
                id, row.Cells["Title"].Value.ToString()!,
                Convert.ToInt32(row.Cells["Year"].Value));
            if (dlg.ShowDialog() == DialogResult.OK) LoadFilms();
        }

        private void DeleteFilm()
        {
            if (SelectedId(_filmGrid) is not int id) return;
            if (Confirm($"Delete \"{_filmGrid.CurrentRow!.Cells["Title"].Value}\"?"))
            {
                _db.DeleteFilm(id);
                LoadFilms();
            }
        }

        private void ManageFilmRelationships()
        {
            if (SelectedId(_filmGrid) is not int id) return;
            using var dlg = new FilmRelationshipsDialog(
                _db, id, _filmGrid.CurrentRow!.Cells["Title"].Value.ToString()!);
            dlg.ShowDialog();
        }

        //  Series actions 

        private void AddSeries()
        {
            using var dlg = new SeriesDialog(_db);
            if (dlg.ShowDialog() == DialogResult.OK) LoadSeries();
        }

        private void EditSeries()
        {
            if (SelectedId(_seriesGrid) is not int id) return;
            var row = _seriesGrid.CurrentRow!;
            using var dlg = new SeriesDialog(_db,
                id, row.Cells["Title"].Value.ToString()!,
                Convert.ToInt32(row.Cells["Year"].Value));
            if (dlg.ShowDialog() == DialogResult.OK) LoadSeries();
        }

        private void DeleteSeries()
        {
            if (SelectedId(_seriesGrid) is not int id) return;
            if (Confirm($"Delete \"{_seriesGrid.CurrentRow!.Cells["Title"].Value}\" and all its seasons/episodes?"))
            {
                _db.DeleteSeries(id);
                LoadSeries();
            }
        }

        //  Season actions 

        private void AddSeason()
        {
            using var dlg = new SeasonDialog(_db);
            if (dlg.ShowDialog() == DialogResult.OK) LoadSeasons();
        }

        private void EditSeason()
        {
            if (SelectedId(_seasonGrid) is not int id) return;
            var row = _seasonGrid.CurrentRow!;
            using var dlg = new SeasonDialog(_db,
                id,
                Convert.ToInt32(row.Cells["SeriesID"].Value),
                Convert.ToInt32(row.Cells["sIndex"].Value),
                row.Cells["Title"].Value.ToString()!,
                Convert.ToInt32(row.Cells["Year"].Value));
            if (dlg.ShowDialog() == DialogResult.OK) LoadSeasons();
        }

        private void DeleteSeason()
        {
            if (SelectedId(_seasonGrid) is not int id) return;
            if (Confirm($"Delete \"{_seasonGrid.CurrentRow!.Cells["Title"].Value}\" and all its episodes?"))
            {
                _db.DeleteSeason(id);
                LoadSeasons();
            }
        }

        private void ManageSeasonProducers()
        {
            if (SelectedId(_seasonGrid) is not int id) return;
            using var dlg = new SeasonRelationshipsDialog(
                _db, id, _seasonGrid.CurrentRow!.Cells["Title"].Value.ToString()!);
            dlg.ShowDialog();
        }

        //  Episode actions 

        private void AddEpisode()
        {
            using var dlg = new EpisodeDialog(_db);
            if (dlg.ShowDialog() == DialogResult.OK) LoadEpisodes();
        }

        private void EditEpisode()
        {
            if (SelectedId(_episodeGrid) is not int id) return;
            var row = _episodeGrid.CurrentRow!;
            using var dlg = new EpisodeDialog(_db,
                id,
                Convert.ToInt32(row.Cells["SeasonID"].Value),
                Convert.ToInt32(row.Cells["eIndex"].Value),
                row.Cells["Title"].Value.ToString()!,
                Convert.ToInt32(row.Cells["Year"].Value));
            if (dlg.ShowDialog() == DialogResult.OK) LoadEpisodes();
        }

        private void DeleteEpisode()
        {
            if (SelectedId(_episodeGrid) is not int id) return;
            if (Confirm($"Delete \"{_episodeGrid.CurrentRow!.Cells["Title"].Value}\"?"))
            {
                _db.DeleteEpisode(id);
                LoadEpisodes();
            }
        }

        private void ManageEpisodeRelationships()
        {
            if (SelectedId(_episodeGrid) is not int id) return;
            using var dlg = new EpisodeRelationshipsDialog(
                _db, id, _episodeGrid.CurrentRow!.Cells["Title"].Value.ToString()!);
            dlg.ShowDialog();
        }

        //  Person actions 

        private void AddPerson()
        {
            using var dlg = new PersonDialog(_db);
            if (dlg.ShowDialog() == DialogResult.OK) LoadPeople();
        }

        private void EditPerson()
        {
            if (SelectedId(_personGrid) is not int id) return;
            var row = _personGrid.CurrentRow!;
            using var dlg = new PersonDialog(_db,
                id,
                row.Cells["fName"].Value.ToString()!,
                row.Cells["lName"].Value.ToString()!);
            if (dlg.ShowDialog() == DialogResult.OK) LoadPeople();
        }

        private void DeletePerson()
        {
            if (SelectedId(_personGrid) is not int id) return;
            var name = $"{_personGrid.CurrentRow!.Cells["fName"].Value} {_personGrid.CurrentRow.Cells["lName"].Value}";
            if (Confirm($"Delete \"{name}\" and all their credits?"))
            {
                _db.DeletePerson(id);
                LoadPeople();
            }
        }

        //  Data loading 

        private void LoadAll() { LoadFilms(); LoadSeries(); LoadSeasons(); LoadEpisodes(); LoadPeople(); }

        private void LoadFilms()
        {
            _filmGrid.DataSource = _db.GetFilms();
        }

        private void LoadSeries()
        {
            _seriesGrid.DataSource = _db.GetSeries();
        }

        private void LoadSeasons()
        {
            _seasonGrid.DataSource = _db.GetSeasons();
            HideColumns(_seasonGrid, "SeriesID");
            RenameColumn(_seasonGrid, "SeriesTitle", "Series");
        }

        private void LoadEpisodes()
        {
            _episodeGrid.DataSource = _db.GetEpisodes();
            HideColumns(_episodeGrid, "SeasonID");
            RenameColumn(_episodeGrid, "SeasonLabel", "Season");
        }

        private void LoadPeople() =>
            _personGrid.DataSource = _db.GetPeople();

        private static void HideColumns(DataGridView grid, params string[] names)
        {
            foreach (var n in names)
                if (grid.Columns.Contains(n))
                    grid.Columns[n].Visible = false;
        }

        private static void RenameColumn(DataGridView grid, string name, string header)
        {
            if (grid.Columns.Contains(name))
                grid.Columns[name].HeaderText = header;
        }

        //  Utility 

        private static int? SelectedId(DataGridView grid)
        {
            if (grid.CurrentRow == null) return null;
            return Convert.ToInt32(grid.CurrentRow.Cells["ID"].Value);
        }

        private static bool Confirm(string msg) =>
            MessageBox.Show(msg, "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
    }
}
