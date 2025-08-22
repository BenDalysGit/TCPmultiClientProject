namespace TCPmultiClientProject
{
    public class UserClients
    {
        int x, y;
        public Rectangle r;
        public Pen pen = new Pen(Color.Green);
        public int ID;
        public UserClients(int id, Color color)
        {
            ID = id;
            x = id * 50;
            r = new Rectangle(x, y, 50, 50);
            pen.Color = color;
        }

        public void UpdateClient(int xPostion, int yPostion)
        {
            x = xPostion;
            y = yPostion;
        }
        public void DrawClient(PaintEventArgs e)
        {
            r = new Rectangle(x, y, 50, 50);
            e.Graphics.DrawRectangle(pen, r);
        }
    }
}