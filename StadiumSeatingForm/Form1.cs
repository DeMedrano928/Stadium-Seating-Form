namespace StadiumSeatingForm
{
    public partial class Form1 : Form
    {
        // Defines all the prices for each type of seat
        private const int A_Cost = 15;
        private const int B_Cost = 12;
        private const int C_Cost = 9;

        public Form1()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, EventArgs e)
        {
            // Gets all inputted data and converts it into an int
            int totalASeats = int.Parse(TicketABox.Text);
            int totalBSeats = int.Parse(TicketBBox.Text);
            int totalCSeats = int.Parse(TicketCBox.Text);
            
            // Calculates all revenue for each class of seats and the total revenue
            int totalARevenue = totalASeats * A_Cost;
            int totalBRevenue = totalBSeats * B_Cost;
            int totalCRevenue = totalCSeats * C_Cost;
            int totalRevenue = totalARevenue + totalBRevenue + totalCRevenue;

            // Displays all the calculations
            RevenueABox.Text = totalARevenue.ToString("c");
            RevenueBBox.Text = totalBRevenue.ToString("c");
            RevenueCBox.Text = totalCRevenue.ToString("c");
            TotalBox.Text = totalRevenue.ToString("c");
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            // Clears all text boxes
            RevenueABox.Text = "";
            RevenueBBox.Text = "";
            RevenueCBox.Text = "";
            TicketABox.Text = "";
            TicketBBox.Text = "";
            TicketCBox.Text = "";
            TotalBox.Text = "";
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            // Closes the application when the exit button is pressed.
            this.Close();
        }
    }
}
