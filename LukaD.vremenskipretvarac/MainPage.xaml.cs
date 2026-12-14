
namespace LukaD.vremenskipretvarac;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        ErrorLabel.Text = "";

        if (!int.TryParse(MinutesEntry.Text, out int totalMinutes)
            || totalMinutes < 0)
        {
            ErrorLabel.Text = "Unesi ispravan pozitivan broj minuta!";
            return;
        }

        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        HoursLabel.Text = hours.ToString();
        MinutesLabel.Text = minutes.ToString();

        ResultLabel.Text = $"{hours} sati i {minutes} minuta";
    }
}
