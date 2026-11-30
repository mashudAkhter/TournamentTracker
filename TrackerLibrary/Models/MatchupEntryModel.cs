
namespace TrackerLibrary.Models
{
    public class MatchupEntryModel
    {
        /// <summary>
        /// Represnts one team in the matchup
        /// </summary>
        public TeamModel? TeamCompeting {  get; set; }
        /// <summary>
        /// Represent the score for this perticular team
        /// </summary>
        public double Score { get; set; }
        /// <summary>
        /// Represent the matchup that this came from as the winner
        /// </summary>
        public MatchupModel? ParentMatchup { get; set; }
    }
}
