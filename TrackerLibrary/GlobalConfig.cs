using System.Configuration;
using TrackerLibrary.DataAccess;

namespace TrackerLibrary
{
    public static class GlobalConfig
    {
        public static IDataConnection? Connections { get; private set; }

        public static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["Tournaments"]?.ConnectionString
            ?? throw new InvalidOperationException(
                "Connection string 'Tournaments' was not found in the application configuration file.");

        public static void InitializeConnections(DatabaseType db)
        {
            if (db == DatabaseType.Sql)
            {
                // TODO: Create SQL connection.
                SQLConnector sql = new SQLConnector();
                Connections = sql;
            }
            else if (db == DatabaseType.Text)
            {
                // TODO: Create text connection.
                TEXTConnector text = new TEXTConnector();
                Connections = text;
            }
        }
    }
}