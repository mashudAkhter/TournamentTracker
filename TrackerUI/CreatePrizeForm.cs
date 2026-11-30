using TrackerLibrary;
using TrackerLibrary.DataAccess;
using TrackerLibrary.Models;

namespace TrackerUI
{
    public partial class CreatePrizeForm : Form
    {
        public CreatePrizeForm()
        {
            InitializeComponent();
        }

        private void createPrizeButton_Click(object sender, EventArgs e)
        {
            if(ValidateForm())
            {
                PrizeModel prizeModel = new PrizeModel(
                    placeNumberValue.Text, 
                    placeNameValue.Text, 
                    prizeAmountValue.Text, 
                    prizePercentangeValue.Text);

                foreach(IDataConnection db in GlobalConfig.Connections)
                {
                    db.CreatePrize(prizeModel);
                }

                placeNumberValue.Text = "";
                placeNameValue.Text = "";
                prizeAmountValue.Text = "0";
                prizePercentangeValue.Text = "0";
            }
            else
            {
                MessageBox.Show("This form has invalid information. Please check it and try again.");
            }
        }

        private bool ValidateForm()
        {
            bool output = true;

            int placeNumber = 0;
            bool placeNumberValidNumber = int.TryParse(placeNumberValue.Text, out placeNumber);
            
            if(!placeNumberValidNumber)
            {
                output = false;
            }
                

            if(placeNumber < 1)
            {
                output = false;
            }
                
            if(placeNameValue.Text.Length == 0)
            {
                output = false;
            }

            double prizeAmount = 0;
            double prizePercentange = 0;

            bool prizeAmountValid = double.TryParse(prizeAmountValue.Text, out prizeAmount);
            bool prizePercentangeValid = double.TryParse(prizePercentangeValue.Text, out prizePercentange);

            if(prizeAmountValid == false || prizePercentangeValid == false)
            {
                output = false;
            }

            if(prizeAmount <= 0 && prizePercentange <= 0)
            {
                output = false;
            }

            if(prizeAmount == 0 || prizePercentange > 100)
            {
                output = false;
            }

            return output;
        }
    }
}
