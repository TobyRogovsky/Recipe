namespace RecipeMAUI;

using Microsoft.Data.SqlClient;
using RecipeSystem;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
        var connection = new SqlConnectionStringBuilder(App.ConnstringSetting);
        UserNameTxt.Text = connection.UserID;
        PasswordTxt.Text = connection.Password;
    }

    private async void LoginBtn_Clicked(object sender, EventArgs e)
    {
        try
        {
            MessageLbl.Text = "";
            DBManager.SetConnectionString(App.ConnstringSetting, UserNameTxt.Text, PasswordTxt.Text);
            App.Loggedin = true;
            await Navigation.PopModalAsync();
        }
        catch (Exception ex)
        {
            MessageLbl.Text = ex.Message;
        }

    }

    private void CancelBtn_Clicked(object sender, EventArgs e)
    {
        Application.Current!.Quit();
    }
    
}
