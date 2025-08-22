using System.Net;

namespace TCPmultiClientProject
{
    public partial class HomePage : Form
    {
        Color colour;
        public HomePage()
        {
            InitializeComponent();
        }
        public async void GetLocalIP()
        {
            //Gets the users own IP
            var hostName = Dns.GetHostName();
            IPHostEntry localhost = await Dns.GetHostEntryAsync(hostName);
            IPAddress localIpAddress = localhost.AddressList[0];
            label1.Text = localIpAddress.ToString();
        }
        private void HomePage_Load(object sender, EventArgs e)
        {
            GetLocalIP();
        }
        private void Listen_Click(object sender, EventArgs e)
        {
            //Allows the user to choose a colour
            switch (comboBox1.Text)
            {
                case "Green":
                    colour = Color.FromArgb(56, 113, 33);
                    break;
                case "Red":
                    colour = Color.FromArgb(228, 8, 10);
                    break;
                case "Blue":
                    colour = Color.FromArgb(6, 2, 112);
                    break;
                case "Black":
                    colour = Color.FromArgb(0, 0, 0);
                    break;
                case "Yellow":
                    colour = Color.FromArgb(255, 222, 89);
                    break;
                case "Orange":
                    colour = Color.FromArgb(253, 155, 5);
                    break;
            }

            //Navigates too the main page
            MainPage form1 = new MainPage(true, label1.Text, colour);
            this.Hide();
            form1.Show();
        }
        private void Connect_Click(object sender, EventArgs e)
        {
            //Allows the user to choose a colour
            switch (comboBox1.Text)
            {
                case "Green":
                    colour = Color.FromArgb(56, 113, 33);
                    break;
                case "Red":
                    colour = Color.FromArgb(228, 8, 10);
                    break;
                case "Blue":
                    colour = Color.FromArgb(6, 2, 112);
                    break;
                case "Black":
                    colour = Color.FromArgb(0, 0, 0);
                    break;
                case "Yellow":
                    colour = Color.FromArgb(255, 222, 89);
                    break;
                case "Orange":
                    colour = Color.FromArgb(253, 155, 5);
                    break;
            }

            IPAddress check;
            //If the user enters an invaild IP address then the user is warned
            if (IPAddress.TryParse(textBox1.Text, out check))
            {
                //Navigates too the main page
                MainPage form1 = new MainPage(false, textBox1.Text, colour);
                this.Hide();
                form1.Show();
            }
            else
            {
                MessageBox.Show("IP invaild please try a different one","Ok");
            }
        }
    }
}