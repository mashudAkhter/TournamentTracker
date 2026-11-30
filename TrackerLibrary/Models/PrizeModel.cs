
namespace TrackerLibrary.Models
{
    public class PrizeModel
    {
        public int PrizeId { get; set; }
        public int PlaceNumber { get; set; }
        public string? PlaceName { get; set; }
        public double PrizeAmount { get; set; }
        public double PrizePercentage { get; set; }

        public PrizeModel()
        {
            
        }

        public PrizeModel(string placeNumber, string placeName, string prizeAmount, string prizePercentange)
        {
            int placeNumberValue = 0;
            int.TryParse(placeNumber, out placeNumberValue);
            PlaceNumber = placeNumberValue;

            PlaceName = placeName;

            double prizeAmountValue = 0;
            double.TryParse(prizeAmount, out prizeAmountValue);
            PrizeAmount = prizeAmountValue;

            double prizePercentangeValue = 0;
            double.TryParse(prizePercentange, out prizePercentangeValue);
            PrizePercentage = prizePercentangeValue;


        }
    }
}
