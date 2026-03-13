using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;

public static class SQLiteHelper
{

    private static string _dbPropertiesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Properties.db");
    private static string _PropertiesconnectionString = $"Data Source={_dbPropertiesPath};Version=3;";

    static SQLiteHelper()
    {
        if (!File.Exists(_dbPropertiesPath))
        {
            SQLiteConnection.CreateFile(_dbPropertiesPath);
            using (var conn = new SQLiteConnection(_PropertiesconnectionString))
            {
                conn.Open();
                string tableSql = @"CREATE TABLE IF NOT EXISTS Properties (
                                    Id TEXT PRIMARY KEY,
                                    Name TEXT NOT NULL,
                                    XPaths TEXT NOT NULL,
                                    Properties TEXT
                                    );
                                      ";
                new SQLiteCommand(tableSql, conn).ExecuteNonQuery();
            }
        }
    }

    public static void createTable()
    {
        if (!File.Exists(_dbPropertiesPath))
        {
            SQLiteConnection.CreateFile(_dbPropertiesPath);
            using (var conn = new SQLiteConnection(_PropertiesconnectionString))
            {
                conn.Open();
                string tableSql = @"CREATE TABLE IF NOT EXISTS Properties (
                                    Id TEXT PRIMARY KEY,
                                    Name TEXT NOT NULL,
                                    XPaths TEXT NOT NULL,
                                    Properties TEXT
                                    );
                                      ";
                new SQLiteCommand(tableSql, conn).ExecuteNonQuery();
            }
        }
    }

    public static void InsertProperty(string uuid,string name,string xPaths, string properties)
    {
       Debug.WriteLine("----> Property"+ name);
        
        using (var conn = new SQLiteConnection(_PropertiesconnectionString))
        {
            conn.Open();
            string sql = "INSERT INTO Properties (Id, Name ,XPaths, Properties) VALUES (@id, @name ,@xpaths ,@properties)";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", uuid);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@xpaths", xPaths);
                cmd.Parameters.AddWithValue("@properties", properties);

                cmd.ExecuteNonQuery();
            }
        }
    }

    public static List<(string Name, string Type, string Value)> GetProperties(string fieldId)
    {
        var properties = new List<(string, string, string)>();

        using (var conn = new SQLiteConnection(_PropertiesconnectionString))
        {
            conn.Open();
            string sql = "SELECT Name, Type, Value FROM Properties WHERE FieldId = @fieldId";

            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@fieldId", fieldId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string name = reader.IsDBNull(0) ? null : reader.GetString(0);
                        string type = reader.IsDBNull(1) ? null : reader.GetString(1);
                        string value = reader.IsDBNull(2) ? null : reader.GetString(2);

                        properties.Add((name, type, value));
                    }
                }
            }
        }

        return properties;
    }




}

