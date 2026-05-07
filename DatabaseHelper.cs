using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace MediaDB
{
    public class DatabaseHelper
    {
        private readonly string _connStr;

        public DatabaseHelper() =>
            _connStr = "datasource=mscsdb.uwstout.edu;port=3306;database=dbproject31;" +
                       "username=userdbproject31;password=dbuser@uw!55!;";

        // Opens a connection to the MySQL server
        private MySqlConnection Open()
        {
            var conn = new MySqlConnection(_connStr);
            conn.Open();
            return conn;
        }

        private static void BindParams(MySqlCommand cmd, Dictionary<string, object>? p)
        {
            if (p == null) return;
            foreach (var kv in p)
                cmd.Parameters.AddWithValue(kv.Key, kv.Value ?? DBNull.Value);
        }

        public DataTable Query(string sql, Dictionary<string, object>? p = null)
        {
            using var conn = Open();
            using var cmd  = conn.CreateCommand();
            cmd.CommandText = sql;
            BindParams(cmd, p);
            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            return dt;
        }

        public void Execute(string sql, Dictionary<string, object>? p = null)
        {
            using var conn = Open();
            using var cmd  = conn.CreateCommand();
            cmd.CommandText = sql;
            BindParams(cmd, p);
            cmd.ExecuteNonQuery();
        }

        public long Insert(string sql, Dictionary<string, object>? p = null)
        {
            using var conn = Open();
            using var cmd  = conn.CreateCommand();
            cmd.CommandText = sql;
            BindParams(cmd, p);
            cmd.ExecuteNonQuery();
            cmd.CommandText = "SELECT LAST_INSERT_ID()";
            cmd.Parameters.Clear();
            return Convert.ToInt64(cmd.ExecuteScalar()!);
        }

        //  Film 

        public DataTable GetFilms() =>
            Query("SELECT ID, Title, Year FROM Film ORDER BY Title");

        public void InsertFilm(string title, int year) =>
            Insert("INSERT INTO Film (Title, Year) VALUES (@t,@y)",
                new() { ["@t"] = title, ["@y"] = year });

        public void UpdateFilm(int id, string title, int year) =>
            Execute("UPDATE Film SET Title=@t, Year=@y WHERE ID=@id",
                new() { ["@t"] = title, ["@y"] = year, ["@id"] = id });

        public void DeleteFilm(int id)
        {
            Execute("DELETE FROM DirectedFilm WHERE Film=@id", new() { ["@id"] = id });
            Execute("DELETE FROM ProducedFilm  WHERE Film=@id", new() { ["@id"] = id });
            Execute("DELETE FROM ActedInFilm   WHERE Film=@id", new() { ["@id"] = id });
            Execute("DELETE FROM Film WHERE ID=@id",            new() { ["@id"] = id });
        }

        //  Series 

        public DataTable GetSeries() =>
            Query("SELECT ID, Title, Year FROM Series ORDER BY Title");

        public void InsertSeries(string title, int year) =>
            Insert("INSERT INTO Series (Title, Year) VALUES (@t,@y)",
                new() { ["@t"] = title, ["@y"] = year });

        public void UpdateSeries(int id, string title, int year) =>
            Execute("UPDATE Series SET Title=@t, Year=@y WHERE ID=@id",
                new() { ["@t"] = title, ["@y"] = year, ["@id"] = id });

        public void DeleteSeries(int id)
        {
            Execute(@"DELETE FROM DirectedEpisode WHERE Episode IN (
                        SELECT e.ID FROM Episode e
                        JOIN Season s ON e.Season = s.ID WHERE s.Series=@id)",
                new() { ["@id"] = id });
            Execute(@"DELETE FROM ActedInEpisode WHERE Episode IN (
                        SELECT e.ID FROM Episode e
                        JOIN Season s ON e.Season = s.ID WHERE s.Series=@id)",
                new() { ["@id"] = id });
            Execute(@"DELETE FROM Episode WHERE Season IN (
                        SELECT ID FROM Season WHERE Series=@id)",
                new() { ["@id"] = id });
            Execute("DELETE FROM ProducedSeason WHERE Season IN (SELECT ID FROM Season WHERE Series=@id)",
                new() { ["@id"] = id });
            Execute("DELETE FROM Season WHERE Series=@id", new() { ["@id"] = id });
            Execute("DELETE FROM Series WHERE ID=@id",     new() { ["@id"] = id });
        }

        //  Season 

        public DataTable GetSeasons() => Query(@"
            SELECT se.ID, se.Series AS SeriesID, sr.Title AS SeriesTitle,
                   se.sIndex, se.Title, se.Year
            FROM Season se JOIN Series sr ON se.Series = sr.ID
            ORDER BY sr.Title, se.sIndex");

        public void InsertSeason(int seriesId, int index, string title, int year) =>
            Insert("INSERT INTO Season (Series, sIndex, Title, Year) VALUES (@s,@i,@t,@y)",
                new() { ["@s"] = seriesId, ["@i"] = index, ["@t"] = title, ["@y"] = year });

        public void UpdateSeason(int id, int seriesId, int index, string title, int year) =>
            Execute("UPDATE Season SET Series=@s, sIndex=@i, Title=@t, Year=@y WHERE ID=@id",
                new() { ["@s"] = seriesId, ["@i"] = index,
                        ["@t"] = title, ["@y"] = year, ["@id"] = id });

        public void DeleteSeason(int id)
        {
            Execute("DELETE FROM DirectedEpisode WHERE Episode IN (SELECT ID FROM Episode WHERE Season=@id)",
                new() { ["@id"] = id });
            Execute("DELETE FROM ActedInEpisode WHERE Episode IN (SELECT ID FROM Episode WHERE Season=@id)",
                new() { ["@id"] = id });
            Execute("DELETE FROM Episode WHERE Season=@id",        new() { ["@id"] = id });
            Execute("DELETE FROM ProducedSeason WHERE Season=@id", new() { ["@id"] = id });
            Execute("DELETE FROM Season WHERE ID=@id",             new() { ["@id"] = id });
        }

        //  Episode 

        public DataTable GetEpisodes() => Query(@"
            SELECT e.ID, e.Season AS SeasonID,
                   CONCAT(sr.Title, ' - S', s.sIndex) AS SeasonLabel,
                   e.eIndex, e.Title, e.Year
            FROM Episode e
            JOIN Season s  ON e.Season = s.ID
            JOIN Series sr ON s.Series = sr.ID
            ORDER BY sr.Title, s.sIndex, e.eIndex");

        public void InsertEpisode(int seasonId, int index, string title, int year) =>
            Insert("INSERT INTO Episode (Season, eIndex, Title, Year) VALUES (@s,@i,@t,@y)",
                new() { ["@s"] = seasonId, ["@i"] = index, ["@t"] = title, ["@y"] = year });

        public void UpdateEpisode(int id, int seasonId, int index, string title, int year) =>
            Execute("UPDATE Episode SET Season=@s, eIndex=@i, Title=@t, Year=@y WHERE ID=@id",
                new() { ["@s"] = seasonId, ["@i"] = index,
                        ["@t"] = title, ["@y"] = year, ["@id"] = id });

        public void DeleteEpisode(int id)
        {
            Execute("DELETE FROM DirectedEpisode WHERE Episode=@id", new() { ["@id"] = id });
            Execute("DELETE FROM ActedInEpisode  WHERE Episode=@id", new() { ["@id"] = id });
            Execute("DELETE FROM Episode WHERE ID=@id",              new() { ["@id"] = id });
        }

        //  Person 

        public DataTable GetPeople() =>
            Query("SELECT ID, fName, lName FROM Person ORDER BY lName, fName");

        public void InsertPerson(string fName, string lName) =>
            Insert("INSERT INTO Person (fName, lName) VALUES (@f,@l)",
                new() { ["@f"] = fName, ["@l"] = lName });

        public void UpdatePerson(int id, string fName, string lName) =>
            Execute("UPDATE Person SET fName=@f, lName=@l WHERE ID=@id",
                new() { ["@f"] = fName, ["@l"] = lName, ["@id"] = id });

        public void DeletePerson(int id)
        {
            Execute("DELETE FROM DirectedFilm    WHERE Person=@id", new() { ["@id"] = id });
            Execute("DELETE FROM DirectedEpisode WHERE Person=@id", new() { ["@id"] = id });
            Execute("DELETE FROM ProducedFilm    WHERE Person=@id", new() { ["@id"] = id });
            Execute("DELETE FROM ProducedSeason  WHERE Person=@id", new() { ["@id"] = id });
            Execute("DELETE FROM ActedInFilm     WHERE Person=@id", new() { ["@id"] = id });
            Execute("DELETE FROM ActedInEpisode  WHERE Person=@id", new() { ["@id"] = id });
            Execute("DELETE FROM Person WHERE ID=@id",              new() { ["@id"] = id });
        }

        //  Film relationships 

        public DataTable GetFilmDirectors(int filmId) => Query(@"
            SELECT p.ID, CONCAT(p.fName, ' ', p.lName) AS Name
            FROM DirectedFilm df JOIN Person p ON df.Person = p.ID
            WHERE df.Film=@id ORDER BY p.lName",
            new() { ["@id"] = filmId });

        public DataTable GetFilmProducers(int filmId) => Query(@"
            SELECT p.ID, CONCAT(p.fName, ' ', p.lName) AS Name
            FROM ProducedFilm pf JOIN Person p ON pf.Person = p.ID
            WHERE pf.Film=@id ORDER BY p.lName",
            new() { ["@id"] = filmId });

        public DataTable GetFilmActors(int filmId) => Query(@"
            SELECT p.ID, CONCAT(p.fName, ' ', p.lName) AS Name
            FROM ActedInFilm af JOIN Person p ON af.Person = p.ID
            WHERE af.Film=@id ORDER BY p.lName",
            new() { ["@id"] = filmId });

        public void AddFilmDirector(int personId, int filmId) =>
            Execute("INSERT IGNORE INTO DirectedFilm (Person, Film) VALUES (@p,@f)",
                new() { ["@p"] = personId, ["@f"] = filmId });

        public void RemoveFilmDirector(int personId, int filmId) =>
            Execute("DELETE FROM DirectedFilm WHERE Person=@p AND Film=@f",
                new() { ["@p"] = personId, ["@f"] = filmId });

        public void AddFilmProducer(int personId, int filmId) =>
            Execute("INSERT IGNORE INTO ProducedFilm (Person, Film) VALUES (@p,@f)",
                new() { ["@p"] = personId, ["@f"] = filmId });

        public void RemoveFilmProducer(int personId, int filmId) =>
            Execute("DELETE FROM ProducedFilm WHERE Person=@p AND Film=@f",
                new() { ["@p"] = personId, ["@f"] = filmId });

        public void AddFilmActor(int personId, int filmId) =>
            Execute("INSERT IGNORE INTO ActedInFilm (Person, Film) VALUES (@p,@f)",
                new() { ["@p"] = personId, ["@f"] = filmId });

        public void RemoveFilmActor(int personId, int filmId) =>
            Execute("DELETE FROM ActedInFilm WHERE Person=@p AND Film=@f",
                new() { ["@p"] = personId, ["@f"] = filmId });

        //  Season relationships 

        public DataTable GetSeasonProducers(int seasonId) => Query(@"
            SELECT p.ID, CONCAT(p.fName, ' ', p.lName) AS Name
            FROM ProducedSeason ps JOIN Person p ON ps.Person = p.ID
            WHERE ps.Season=@id ORDER BY p.lName",
            new() { ["@id"] = seasonId });

        public void AddSeasonProducer(int personId, int seasonId) =>
            Execute("INSERT IGNORE INTO ProducedSeason (Person, Season) VALUES (@p,@s)",
                new() { ["@p"] = personId, ["@s"] = seasonId });

        public void RemoveSeasonProducer(int personId, int seasonId) =>
            Execute("DELETE FROM ProducedSeason WHERE Person=@p AND Season=@s",
                new() { ["@p"] = personId, ["@s"] = seasonId });

        //  Episode relationships 

        public DataTable GetEpisodeDirectors(int episodeId) => Query(@"
            SELECT p.ID, CONCAT(p.fName, ' ', p.lName) AS Name
            FROM DirectedEpisode de JOIN Person p ON de.Person = p.ID
            WHERE de.Episode=@id ORDER BY p.lName",
            new() { ["@id"] = episodeId });

        public DataTable GetEpisodeActors(int episodeId) => Query(@"
            SELECT p.ID, CONCAT(p.fName, ' ', p.lName) AS Name
            FROM ActedInEpisode ae JOIN Person p ON ae.Person = p.ID
            WHERE ae.Episode=@id ORDER BY p.lName",
            new() { ["@id"] = episodeId });

        public void AddEpisodeDirector(int personId, int episodeId) =>
            Execute("INSERT IGNORE INTO DirectedEpisode (Person, Episode) VALUES (@p,@e)",
                new() { ["@p"] = personId, ["@e"] = episodeId });

        public void RemoveEpisodeDirector(int personId, int episodeId) =>
            Execute("DELETE FROM DirectedEpisode WHERE Person=@p AND Episode=@e",
                new() { ["@p"] = personId, ["@e"] = episodeId });

        public void AddEpisodeActor(int personId, int episodeId) =>
            Execute("INSERT IGNORE INTO ActedInEpisode (Person, Episode) VALUES (@p,@e)",
                new() { ["@p"] = personId, ["@e"] = episodeId });

        public void RemoveEpisodeActor(int personId, int episodeId) =>
            Execute("DELETE FROM ActedInEpisode WHERE Person=@p AND Episode=@e",
                new() { ["@p"] = personId, ["@e"] = episodeId });

        //  Dropdown data 

        public DataTable GetSeriesDropdown() =>
            Query("SELECT ID, Title FROM Series ORDER BY Title");

        public DataTable GetSeasonsDropdown() => Query(@"
            SELECT s.ID, CONCAT(sr.Title, ' - S', s.sIndex) AS Label
            FROM Season s JOIN Series sr ON s.Series = sr.ID
            ORDER BY sr.Title, s.sIndex");

        public DataTable GetPeopleDropdown() =>
            Query("SELECT ID, CONCAT(fName, ' ', lName) AS Name FROM Person ORDER BY lName, fName");
    }
}
