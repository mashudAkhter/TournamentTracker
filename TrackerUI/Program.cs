using TrackerLibrary;

namespace TrackerUI
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            //Initialize The Database Connection
            TrackerLibrary.GlobalConfig.InitializeConnections(DatabaseType.Sql);

            Application.Run(new CreatePrizeForm());
        }
    }
}