using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace login
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        string toconecttoDB = "Data Source=R103-PC07;Initial Catalog=loginnewDB;User ID=sa;Password=sap;Encrypt=False ";
        public MainPage()
        {
            this.InitializeComponent();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsernameTextBox.Text == "" && PasswordBox.Password == "")
            {
                await new Windows.UI.Popups.MessageDialog("Please enter username and password").ShowAsync();
                return;
            }else if (UsernameTextBox.Text == "")
            {
                await new Windows.UI.Popups.MessageDialog("Please enter username").ShowAsync();
                return;

            }else if (PasswordBox.Password == "")
            {
                await new Windows.UI.Popups.MessageDialog("Please enter password").ShowAsync();
                return; 

            }
            //link to database through the connection string
            SqlConnection con = new SqlConnection(toconecttoDB);
            //to manipulate the database we need to open the connection
            con.Open();
            //to write queries to the database we need to use a command
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
           // cmd.CommandText = "select *from login_tbl where employeeName='" + UsernameTextBox.Text + "' and Employee_Password='" + PasswordBox.Password + "'";
           cmd.CommandText = "select *from login_tbl where employeeName=@username and Employee_Password=@password";
            SqlParameter uname = new SqlParameter("@username", System.Data.SqlDbType.VarChar);
            SqlParameter pass = new SqlParameter("@password", System.Data.SqlDbType.VarChar);

            uname.Value = UsernameTextBox.Text;
            pass.Value = PasswordBox.Password;

            cmd.Parameters.Add(uname);
            cmd.Parameters.Add(pass);


            SqlDataReader reader = cmd.ExecuteReader();
            //if whatever am reading from the database is correct  then i will be able to read it and move to  the next page
            if (reader.Read())
            {
                Frame.Navigate(typeof(dashboard));
                await new Windows.UI.Popups.MessageDialog("Login successful").ShowAsync();
            }
            else
            {
                await new Windows.UI.Popups.MessageDialog("wrong credentials").ShowAsync();
            }


            }
    }
}
