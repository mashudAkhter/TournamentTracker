using TrackerLibrary.Models;

namespace TrackerLibrary.DataAccess
{
    public class TEXTConnector : IDataConnection
    {
        //TODO - Wire up the CreatePrize for the text files
        public PrizeModel CreatePrize(PrizeModel model)
        {
            model.PrizeId = 1;
            return model;
        }
    }
}
