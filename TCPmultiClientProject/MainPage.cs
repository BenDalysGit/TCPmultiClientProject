using System.Net;
using System.Net.Sockets;

namespace TCPmultiClientProject
{
    public partial class MainPage : Form
    {
        int x = 40, y = 40;
        List<UserClients> clients = new List<UserClients>();
        bool host;
        private static TcpListener? myTcpListener;
        IPEndPoint ipEndPoint;
        Color userColour;
        UserClients myClient = new UserClients(1, Color.Red);

        #region other
        public MainPage(bool hosting, string targetAdderess, Color colour)
        {
            //varables on this page are set to the values selected on the previous page
            InitializeComponent();
            ipEndPoint = new IPEndPoint(IPAddress.Parse(targetAdderess), 1100);
            host = hosting;
            userColour = colour;
        }

        private async void MainPage_Load(object sender, EventArgs e)
        {
            if (host)
            {
                StartTheServer();
            }
            else
            {
                ClientMain(ipEndPoint);
            }
            timer1.Start();
        }
        private void MainPage_Paint(object sender, PaintEventArgs e)
        {
            //Draws all of the clients in the list
            for (int i = 0; i < clients.Count; i++)
            {
                clients[i].DrawClient(e);
            }
            this.Update();
        }

        private void MainPage_KeyDown(object sender, KeyEventArgs e)
        {
            //Allows users too move there square
            if (e.KeyCode == Keys.A)
            {
                x = x - 10;
            }
            if (e.KeyCode == Keys.D)
            {
                x = x + 10;
            }
            if (e.KeyCode == Keys.W)
            {
                y = y - 10;
            }
            if (e.KeyCode == Keys.S)
            {
                y = y + 10;
            }
            myClient.UpdateClient(x, y);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //this allows the program too draw the squares
            this.Invalidate();
        }
        #endregion
        #region sever
        public async Task StartTheServer()
        {
            myTcpListener = new TcpListener(IPAddress.Any, 1100);
            myTcpListener.Start();
            TcpClient client;
            //The user is added to the client list to allow it too be drawn
            myClient = new UserClients(0, userColour);
            clients.Add(myClient);
            myClient.UpdateClient(x, y);
            label1.Text = "Sever";
            while (true)
            {
                //When the connection to clients is made the user is 
                client = await myTcpListener.AcceptTcpClientAsync();
                this.Invoke(() => HandleNewClient(client));
            }
        }

        public async void HandleNewClient(TcpClient newClient)
        {
            using NetworkStream stream = newClient.GetStream();
            byte[] buffer = new byte[4];

            //Build Client
            int bytesReadR = await stream.ReadAsync(buffer, 0, buffer.Length);
            int r = BitConverter.ToInt32(buffer, 0);
            int bytesReadB = await stream.ReadAsync(buffer, 0, buffer.Length);
            int g = BitConverter.ToInt32(buffer, 0);
            int bytesReadG = await stream.ReadAsync(buffer, 0, buffer.Length);
            int b = BitConverter.ToInt32(buffer, 0);
            Color clientColor = Color.FromArgb(r, g, b);
            UserClients UserClients1 = new UserClients(clients.Count, clientColor);
            clients.Add(UserClients1);

            //Send sever details
            await stream.WriteAsync(BitConverter.GetBytes(Convert.ToInt32(userColour.R)), 0, BitConverter.GetBytes(Convert.ToInt32(userColour.R)).Length);
            await stream.WriteAsync(BitConverter.GetBytes(Convert.ToInt32(userColour.G)), 0, BitConverter.GetBytes(Convert.ToInt32(userColour.G)).Length);
            await stream.WriteAsync(BitConverter.GetBytes(Convert.ToInt32(userColour.B)), 0, BitConverter.GetBytes(Convert.ToInt32(userColour.B)).Length);
            await stream.WriteAsync(BitConverter.GetBytes(clients.Count), 0, BitConverter.GetBytes(clients.Count).Length);
            //Main loop
            try
            {
                while (true)
                {
                    //Loops through the list to make sure each client gets the data
                    for (int i = 0; i < clients.Count; i++)
                    {
                        //Number of clients in the sever is sent & the number of clients in the client is recived
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        int clientCount = BitConverter.ToInt32(buffer, 0);
                        await stream.WriteAsync(BitConverter.GetBytes(clients.Count), 0, BitConverter.GetBytes(clients.Count).Length);
                        
                        //Client ID is sent to make sure that the correct client is updated
                        await stream.WriteAsync(BitConverter.GetBytes(clients[i].ID), 0, BitConverter.GetBytes(clients[i].ID).Length);
                        //Makes sure that the number of clients are consistent on the sever & client sides
                        if (clientCount < clients.Count)
                        {
                            r = clients[i].pen.Color.R;
                            g = clients[i].pen.Color.G;
                            b = clients[i].pen.Color.B;
                            await stream.WriteAsync(BitConverter.GetBytes(r), 0, BitConverter.GetBytes(r).Length);
                            await stream.WriteAsync(BitConverter.GetBytes(g), 0, BitConverter.GetBytes(g).Length);
                            await stream.WriteAsync(BitConverter.GetBytes(b), 0, BitConverter.GetBytes(b).Length);
                        }

                        //X values are sent & received
                        bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        int xResponse = BitConverter.ToInt32(buffer, 0);
                        await stream.WriteAsync(BitConverter.GetBytes(clients[i].r.X), 0, BitConverter.GetBytes(clients[i].r.X).Length);

                        //Y values are sent & received
                        bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        int yResponse = BitConverter.ToInt32(buffer, 0);
                        await stream.WriteAsync(BitConverter.GetBytes(clients[i].r.Y), 0, BitConverter.GetBytes(clients[i].r.Y).Length);

                        UserClients1.UpdateClient(xResponse, yResponse); //Users postion is updated
                        
                        await Task.Delay(50);//Control the message rate
                    }
                }
            }
            catch (Exception ex)
            {
                clients.Remove(UserClients1);
            }
        }
        #endregion
        #region client
        public async void ClientMain(IPEndPoint ipEndPoint)
        {
            TcpClient tcpClient = new TcpClient();
            try
            {
                await tcpClient.ConnectAsync(ipEndPoint);
            }
            catch (Exception ex)
            {
                //Activated when connection to the server is broken
                DialogResult result = MessageBox.Show("Connection to sever failed returning to the home screen", "Ok", MessageBoxButtons.OK);

                if (result == DialogResult.OK)
                {
                    HomePage form1 = new HomePage();
                    this.Hide();
                    form1.Show();
                    return;
                }
            }

            using NetworkStream stream = tcpClient.GetStream();
            byte[] buffer = new byte[4];

            //Build existing clients
            await stream.WriteAsync(BitConverter.GetBytes(Convert.ToInt32(userColour.R)), 0, BitConverter.GetBytes(Convert.ToInt32(userColour.R)).Length);
            await stream.WriteAsync(BitConverter.GetBytes(Convert.ToInt32(userColour.G)), 0, BitConverter.GetBytes(Convert.ToInt32(userColour.G)).Length);
            await stream.WriteAsync(BitConverter.GetBytes(Convert.ToInt32(userColour.B)), 0, BitConverter.GetBytes(Convert.ToInt32(userColour.B)).Length);

            //Recive sever details & adds the severs details to the list
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            int red = BitConverter.ToInt32(buffer, 0);
            bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            int green = BitConverter.ToInt32(buffer, 0);
            bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            int blue = BitConverter.ToInt32(buffer, 0);
            Color severColor = Color.FromArgb(red, green, blue);
            UserClients UserClients1 = new UserClients(clients.Count + 1, severColor);
            clients.Add(UserClients1);

            //Recives the users position in the severside list 
            bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            int position = BitConverter.ToInt32(buffer, 0);
            x = position * 50;

            try
            {
                while (true)
                {
                    //Send & recive the number of clients on the client & sever sides
                    await stream.WriteAsync(BitConverter.GetBytes(clients.Count), 0, BitConverter.GetBytes(clients.Count).Length);
                    bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    int severcount = BitConverter.ToInt32(buffer, 0);

                    //Used to make sure that the correct client is updated
                    bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    int ID = BitConverter.ToInt32(buffer, 0);

                    //Compares the ammount of clients on the sever & client sides
                    if (severcount > clients.Count)
                    {
                        int ColourBytes = await stream.ReadAsync(buffer, 0, buffer.Length);
                        int r = BitConverter.ToInt32(buffer, 0);
                        ColourBytes = await stream.ReadAsync(buffer, 0, buffer.Length);
                        int g = BitConverter.ToInt32(buffer, 0);
                        ColourBytes = await stream.ReadAsync(buffer, 0, buffer.Length);
                        int b = BitConverter.ToInt32(buffer, 0);
                        Color clientColor = Color.FromArgb(r, g, b);

                        //Makes sure that the new client is inserted into the correct place
                        if (ID == clients.Count)
                        {
                            UserClients UserClients2 = new UserClients(ID, clientColor);
                            clients.Add(UserClients2);
                        }
                    }

                    //X values are sent & received
                    await stream.WriteAsync(BitConverter.GetBytes(x), 0, BitConverter.GetBytes(x).Length);
                    bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    int xResponse = BitConverter.ToInt32(buffer, 0);

                    //Y values are sent & received
                    await stream.WriteAsync(BitConverter.GetBytes(y), 0, BitConverter.GetBytes(y).Length);
                    bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    int yResponse = BitConverter.ToInt32(buffer, 0);
             
                    //Makes sure that the correct client is updated & prevents of of index errors
                    if (clients.Count >= severcount)
                    {
                        clients[ID].UpdateClient(xResponse, yResponse);
                    }

                    //Is used to inform the user
                    label1.Text = "Client position is "+position+" off "+ clients.Count.ToString() + " clients";

                    await Task.Delay(50); // Controlled message rate
                }
            }
            catch (Exception ex)
            {
                //Activated when connection to the server is broken
                DialogResult result = MessageBox.Show("Connection to sever failed returning to the home screen", "Ok", MessageBoxButtons.OK);

                if (result == DialogResult.OK)
                {
                    HomePage form1 = new HomePage();
                    this.Hide();
                    form1.Show();
                }
            }
        }
        #endregion
    }
}