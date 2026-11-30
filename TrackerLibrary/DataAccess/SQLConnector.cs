using Dapper;
using System.Data;
using TrackerLibrary.Models;

namespace TrackerLibrary.DataAccess
{
    public class SQLConnector : IDataConnection
    {
        //TODO - Make the CreatePrize method actually save to the database
        public PrizeModel CreatePrize(PrizeModel model)
        {
            using (IDbConnection connection = new System.Data.SqlClient.SqlConnection(GlobalConfig.ConnectionString))
            {
                var p = new DynamicParameters();
                p.Add("@PlaceNumber", model.PlaceNumber);
                p.Add("@PlaceName", model.PlaceName);
                p.Add("@PrizeAmount", model.PrizeAmount);
                p.Add("@PrizePercentange", model.PrizePercentage);
                p.Add("@PrizeId", 0, dbType:DbType.Int32, direction: ParameterDirection.Output);

                connection.Execute("dbo.CreatePrize", p, commandType: CommandType.StoredProcedure);

                model.PrizeId = p.Get<int>("@PrizeId");

                return model;
            }
        }
    }
}
