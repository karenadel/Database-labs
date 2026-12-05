using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Lab5DB
{
    public class Controller
    {
        DBManager dbMan;
        public Controller()
        {
            dbMan = new DBManager();
        }

        public int DeletePlayer(int id)
        {
            return dbMan.ExecuteNonQuery($"delete from Player where PlayerID={id};");
        }
        public DataTable getPlayers()
        {
            string query = "SELECT * FROM Player";
            DataTable dt = dbMan.ExecuteReader(query);
            return dt;
        }
        public DataTable getTeams()
        {
            string query = "SELECT * FROM Team";
            DataTable dt = dbMan.ExecuteReader(query);
            return dt;
        }
        public int InsertMatch(int team1, int team2, int score1, int score2) 
        {
            return dbMan.ExecuteNonQuery($"insert into Match values({team1},{team2},{score1},{score2});");
        }
        public int updateRank(int id, int rank)
        {
            return dbMan.ExecuteNonQuery($"update player set rank={rank} where PlayerID={id};");
        }
        public DataTable getTeamPlayers(int teamid) 
        {
            string query = $"SELECT p.PlayerID, p.Name, p.Position, p.Rank FROM Player p, [Team-Players] t where p.PlayerID=t.PlayerID and t.TeamID={teamid};";
            DataTable dt = dbMan.ExecuteReader(query);
            return dt;
        }
        public DataTable getavgrank(int teamid)
        {
            return dbMan.ExecuteReader(
                $"SELECT p.Rank FROM Player p, [Team-Players] t " +
                $"WHERE p.PlayerID=t.PlayerID AND t.TeamID={teamid};"
            );
        }
        public DataTable teamsandscores()
        {
            string query = "SELECT T.Name, AVG(TS.Score * 1.0) AS AverageScore " +
                "FROM Team T, Team_Scores TS " +
                "WHERE T.TeamID = TS.TeamID " +
                "GROUP BY T.TeamID, T.Name";

            return dbMan.ExecuteReader(query);

        }
        //public DataTable isThereAMatch(int id1, int id2) 
        //{

        //}
    }
}
