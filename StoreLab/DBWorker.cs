using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.Windows.Forms;

namespace StoreLab
{
    internal class DBWorker
    {
        private string connection_string;
        private string db_provider;
        private List<object> fields_lst;
        private string query;

        public DBWorker(string db_filename)
        {
            connection_string = $"Data Source = {db_filename};";
            query = $"CREATE TABLE IF NOT EXISTS Store (id INTEGER PRIMARY KEY AUTOINCREMENT ";
            fields_lst = new List<object>();
        }

        public void initDB_sqlite(params object[] _fields)
        {
            for (int i = 0; i < _fields.Length; i++)
            {
                query += $", column_{i} BLOB ";
                fields_lst.Add(_fields[i]);
            }
            query += ");";
            using (SQLiteConnection conn = new SQLiteConnection(connection_string))
            {
                conn.Open();
                SQLiteCommand cmd_init = new SQLiteCommand(query, conn);
                cmd_init.ExecuteNonQuery();
            }
        }

        public void SaveWordsToTable(string[] words)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connection_string))
            {
                conn.Open();

                string columns = "id";
                string values = "NULL";

                for (int i = 0; i < words.Length; i++)
                {
                    columns += $", column_{i}";
                    values += $", @word{i}";
                }

                string query = $"INSERT INTO Store ({columns}) VALUES ({values})";

                SQLiteCommand cmd = new SQLiteCommand(query, conn);

                for (int i = 0; i < words.Length; i++)
                {
                    cmd.Parameters.AddWithValue($"@word{i}", words[i]);
                }

                cmd.ExecuteNonQuery();
            }
        }

        public string GetTableData()
        {
            StringBuilder result = new StringBuilder();

            using (SQLiteConnection conn = new SQLiteConnection(connection_string))
            {
                conn.Open();
                string query = "SELECT * FROM Store";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                SQLiteDataReader reader = cmd.ExecuteReader();

                result.AppendLine("Данные в таблице:");
                while (reader.Read())
                {
                    result.AppendLine($"ID: {reader["id"]}");
                    for (int i = 0; i < reader.FieldCount - 1; i++)
                    {
                        string columnName = $"column_{i}";
                        if (!reader.IsDBNull(reader.GetOrdinal(columnName)))
                        {
                            result.AppendLine($"{columnName}: {reader[columnName]}");
                        }
                    }
                    result.AppendLine("---");
                }
            }

            return result.ToString();
        }
    }
}
