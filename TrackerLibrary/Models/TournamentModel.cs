
namespace TrackerLibrary.Models
{
    public class TournamentModel
    {
        public string? TournamentName { get; set; }
        public double EntreeFee { get; set; }
        public List<TeamModel>? EntredTeam { get; set; } = new List<TeamModel>();
        public List<PrizeModel>? Prizes { get; set; } = new List<PrizeModel>();

        public List<List<MatchupModel>>? Rounds { get; set; } = new List<List<MatchupModel>>();
    }
}
