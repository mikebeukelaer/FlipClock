using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace FlipClock
{

    public partial class Form1 : Form
    {

        public const int GWL_EXSTYLE = -20;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        private Bitmap _bitmap;
        

        public Form1()
        {
            InitializeComponent();

            InitializeComponent();
            this.SetStyle(ControlStyles.SupportsTransparentBackColor |
                ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.UserPaint, true);
            this.BackColor = Color.Black;
            SetLocation();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            IntPtr handle = this.Handle;
            int exStyle = GetWindowLong(handle, GWL_EXSTYLE);
            SetWindowLong(handle, GWL_EXSTYLE, exStyle | WS_EX_TOOLWINDOW);
            
        }
        private void DrawClock()
        {
           if(_bitmap == null) 
                _bitmap = new Bitmap(this.ClientRectangle.Width, this.ClientRectangle.Height);
            
            var graphics = Graphics.FromImage(_bitmap);
            var ampm = "am";
            var hours = DateTime.Now.Hour;
            var hour = hours % 12;
            if (hour == 0)
            {
                hour = 12;
                ampm = "pm";
            }

            var minutes = DateTime.Now.Minute;
            var seconds = DateTime.Now.Second;
            var output = $"{hour.ToString("00")}:{minutes.ToString("00")}:{seconds.ToString("00")}";
            
            graphics.Clear(Color.Transparent);
            graphics.FillRectangle(new SolidBrush(Color.FromArgb(25, 255, 255, 255)), this.ClientRectangle );
            //new Rectangle(0, 0, 200, 75));

            var textwidth =
                TextRenderer.MeasureText(output,
                new Font("Calculator", 45, FontStyle.Bold)).Width;
            var textheight = TextRenderer.MeasureText(output,
                new Font("Calculator", 45, FontStyle.Bold)).Height;
            var heightpos = (this.ClientRectangle.Height / 2) - (textheight / 2);
            var leftpos = 39; // this.ClientRectangle.Width / 2 - ( textwidth / 2); // looks better when the text does not shift, keep it hardcoded
            graphics.DrawString(output, new Font("Calculator", 45, FontStyle.Bold), new SolidBrush(Color.White),leftpos, heightpos );
            

        }

        private void DrawClockII()
        {
            if (_bitmap == null)
                _bitmap = new Bitmap(this.ClientRectangle.Width, this.ClientRectangle.Height);

            var graphics = Graphics.FromImage(_bitmap);
            var ampm = "am";
            var hours = DateTime.Now.Hour;
            var hour = hours % 12;
            if (hour == 0)
            {
                hour = 12;
                ampm = "pm";
            }

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);
            graphics.FillRectangle(new SolidBrush(Color.FromArgb(35, 255, 255, 255)), this.ClientRectangle);

            var radius = 6;
            var left = 0;
            var digitSize = 40;
            var spacer = 1;
            var colonSize = 5;

            var minutes = DateTime.Now.Minute;
            var seconds = DateTime.Now.Second;
            var output = $"{hour.ToString("00")}:{minutes.ToString("00")}:{seconds.ToString("00")}";

            var outputHours = hour.ToString("00");
            var l = outputHours[0];
            var r = outputHours[1];

            var rect = new Rectangle(left, 0, digitSize,70);
            var rectf = new RectangleF(left, 0, digitSize, 70);
            FillRoundedRectangle(graphics, new SolidBrush(Color.Black), rect, radius);
            graphics.DrawString(l.ToString(), new Font("Calculator", 45, FontStyle.Bold), new SolidBrush(Color.White), rectf);

            left = left + digitSize + spacer;

            rect = new Rectangle(left, 0, digitSize, 70);
            rectf = new RectangleF(left, 0, digitSize, 70);
            FillRoundedRectangle(graphics, new SolidBrush(Color.Black), rect, radius);
            graphics.DrawString(r.ToString(), new Font("Calculator", 45, FontStyle.Bold), new SolidBrush(Color.White), rectf,new StringFormat { Alignment = StringAlignment.Center});

            rect = new Rectangle(left + digitSize + spacer, 25, colonSize, 5);
            graphics.FillRectangle(new SolidBrush(Color.White), rect);

            rect = new Rectangle(left + digitSize + spacer, 45, colonSize, 5);
            graphics.FillRectangle(new SolidBrush(Color.White), rect);

            left = left + digitSize + spacer + colonSize + spacer;

            var outputMins = minutes.ToString("00");
            l = outputMins[0];
            r = outputMins[1];

            rect = new Rectangle(left, 0, digitSize, 70);
            rectf = new RectangleF(left, 0, digitSize, 70);
            FillRoundedRectangle(graphics, new SolidBrush(Color.Black), rect, radius);
            graphics.DrawString(l.ToString(), new Font("Calculator", 45, FontStyle.Bold), new SolidBrush(Color.White), rectf,new StringFormat { Alignment = StringAlignment.Center});

            left = left + digitSize + spacer;

            rect = new Rectangle(left, 0,digitSize, 70);
            rectf = new RectangleF(left, 0, digitSize, 70);
            FillRoundedRectangle(graphics, new SolidBrush(Color.Black), rect, radius);
            graphics.DrawString(r.ToString(), new Font("Calculator", 45, FontStyle.Bold), new SolidBrush(Color.White), rectf, new StringFormat { Alignment = StringAlignment.Center });

            rect = new Rectangle(left + digitSize + spacer, 25, colonSize, 5);
            graphics.FillRectangle(new SolidBrush(Color.White), rect);

            rect = new Rectangle(left + digitSize + spacer, 45, colonSize, 5);
            graphics.FillRectangle(new SolidBrush(Color.White), rect);

            left = left + digitSize + spacer + colonSize;

            var outputSeconds = seconds.ToString("00");
            l = outputSeconds[0];
            r = outputSeconds[1];

            rect = new Rectangle(left, 0, digitSize, 70);
            rectf = new RectangleF(left, 0, digitSize, 70);
            FillRoundedRectangle(graphics, new SolidBrush(Color.Black), rect, radius);
            graphics.DrawString(l.ToString(), new Font("Calculator", 45, FontStyle.Bold), new SolidBrush(Color.White), rectf, new StringFormat { Alignment = StringAlignment.Center });

            left = left + digitSize + spacer;

            rect = new Rectangle(left, 0, digitSize, 70);
            rectf = new RectangleF(left, 0, digitSize, 70);
            FillRoundedRectangle(graphics, new SolidBrush(Color.Black), rect, radius);
            graphics.DrawString(r.ToString(), new Font("Calculator", 45, FontStyle.Bold), new SolidBrush(Color.White), rectf, new StringFormat { Alignment = StringAlignment.Center });
            graphics.Dispose();
        }
        private void SetShape()
        {
            
            
            
            
            //if (_bitmap == null)
            //    _bitmap = new Bitmap(this.ClientRectangle.Width, this.ClientRectangle.Height);

            //var graphics = Graphics.FromImage(_bitmap);
            var ampm = "am";
            var hours = DateTime.Now.Hour;
            var hour = hours % 12;
            if (hour == 0)
            {
                hour = 12;
                ampm = "pm";
            }


            //graphics.Clear(Color.Transparent);
            //graphics.FillRectangle(new SolidBrush(Color.FromArgb(35, 255, 255, 255)), this.ClientRectangle);

            var radius = 5;
            var left = 0;
            var digitSize = 40;
            var spacer = 1;
            var colonSize = 5;

            var minutes = DateTime.Now.Minute;
            var seconds = DateTime.Now.Second;
            var output = $"{hour.ToString("00")}:{minutes.ToString("00")}:{seconds.ToString("00")}";

            var outputHours = hour.ToString("00");
            var l = outputHours[0];
            var r = outputHours[1];

            var rect = new Rectangle(left, 0, digitSize, 70);
            var rectf = new RectangleF(left, 0, digitSize, 70);
           
            var graphicsPath = new GraphicsPath();
            graphicsPath.AddPath( RoundedRect( rect,radius),false);
            

            left = left + digitSize + spacer;
            rect = new Rectangle(left, 0, digitSize, 70);
            graphicsPath.AddPath(RoundedRect(rect, radius), false);

            rectf = new RectangleF(left + digitSize + spacer, 25, colonSize, 5);
            graphicsPath.AddRectangle(rectf);

            rectf = new RectangleF(left + digitSize + spacer, 45, colonSize, 5);
            graphicsPath.AddRectangle(rectf);

            left = left + digitSize + spacer + colonSize;

            var outputMins = minutes.ToString("00");
            l = outputMins[0];
            r = outputMins[1];

            rect = new Rectangle(left, 0, digitSize, 70);
            rectf = new RectangleF(left, 0, digitSize, 70);
            graphicsPath.AddPath(RoundedRect(rect, radius), false);

            left = left + digitSize + spacer;
            rect = new Rectangle(left, 0, digitSize, 70);
            rectf = new RectangleF(left, 0, digitSize, 70);
            graphicsPath.AddPath(RoundedRect(rect, radius), false);

            rectf = new RectangleF(left + digitSize + spacer, 25, colonSize, 5);
            graphicsPath.AddRectangle(rectf);

            rectf = new RectangleF(left + digitSize + spacer, 45, colonSize, 5);
            graphicsPath.AddRectangle(rectf);

            left = left + digitSize + spacer + colonSize;

            var outputSeconds = seconds.ToString("00");
            l = outputSeconds[0];
            r = outputSeconds[1];

            rect = new Rectangle(left, 0, digitSize, 70);
            graphicsPath.AddPath(RoundedRect(rect, radius), false);

            left = left + digitSize + spacer;

            rect = new Rectangle(left, 0, digitSize, 70);
            rectf = new RectangleF(left, 0, digitSize, 70);

            graphicsPath.AddPath(RoundedRect(rect, radius), false);

            this.Region = new Region(graphicsPath);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_bitmap != null)
            {

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawImage(_bitmap, 0, 0);
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //  var p = RoundedRect(this.ClientRectangle, 10);
            //  this.Region = new Region(p);
            SetShape();
            timer1.Tick += Timer1_Tick;
            timer1.Interval = 1000;
            timer1.Start();
        }

        private void Timer1_Tick(object? sender, EventArgs e)
        {
            DrawClockII();
            Invalidate();
        }

        private void FillRoundedRectangle(Graphics graphics, Brush brush, Rectangle bounds, int cornerRadius)
        {
            if (graphics == null)
                throw new ArgumentNullException(nameof(graphics));
            if (brush == null)
                throw new ArgumentNullException(nameof(brush));

            using (GraphicsPath path = RoundedRect(bounds, cornerRadius))
            {
                graphics.FillPath(brush, path);
            }
        }

        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            // top left arc  
            path.AddArc(arc, 180, 90);

            // top right arc  
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            // bottom right arc  
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // bottom left arc 
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
        protected override void WndProc(ref Message m)
        {
            const int RESIZE_HANDLE_SIZE = 10;

            switch (m.Msg)
            {
                case 0x0084/*NCHITTEST*/ :
                    base.WndProc(ref m);

                    if ((int)m.Result == 0x01/*HTCLIENT*/)
                    {
                        Point screenPoint = new Point(m.LParam.ToInt32());
                        Point clientPoint = this.PointToClient(screenPoint);
                        if (clientPoint.Y <= RESIZE_HANDLE_SIZE)
                        {
                            if (clientPoint.X <= RESIZE_HANDLE_SIZE)
                                m.Result = (IntPtr)13/*HTTOPLEFT*/ ;
                            else if (clientPoint.X < (Size.Width - RESIZE_HANDLE_SIZE))
                                m.Result = (IntPtr)12/*HTTOP*/ ;
                            else
                                m.Result = (IntPtr)14/*HTTOPRIGHT*/ ;
                        }
                        else if (clientPoint.Y <= (Size.Height - RESIZE_HANDLE_SIZE))
                        {
                            if (clientPoint.X <= RESIZE_HANDLE_SIZE)
                                m.Result = (IntPtr)10/*HTLEFT*/ ;
                            else if (clientPoint.X < (Size.Width - RESIZE_HANDLE_SIZE))
                                m.Result = (IntPtr)2/*HTCAPTION*/ ;
                            else
                                m.Result = (IntPtr)11/*HTRIGHT*/ ;
                        }
                        else
                        {
                            if (clientPoint.X <= RESIZE_HANDLE_SIZE)
                                m.Result = (IntPtr)16/*HTBOTTOMLEFT*/ ;
                            else if (clientPoint.X < (Size.Width - RESIZE_HANDLE_SIZE))
                                m.Result = (IntPtr)15/*HTBOTTOM*/ ;
                            else
                                m.Result = (IntPtr)17/*HTBOTTOMRIGHT*/ ;
                        }
                    }
                    return;
            }
            base.WndProc(ref m);
        }
        private void SetLocation()
        {
            // Check location to see if it is offscreen
            //
            var savedLocation = Properties.Settings.Default.Location;
            //var savedSize = Properties.Settings.Default.Size;



            if (savedLocation.X >= 0 && savedLocation.Y >= 0)
            {
                // Ensure the saved location is visible on any connected screen
                if (IsLocationVisible(savedLocation, this.Size))
                {
                    this.StartPosition = FormStartPosition.Manual;
                    this.Location = savedLocation;
                }
                else
                {
                    // If not visible, center on primary screen
                    this.StartPosition = FormStartPosition.CenterScreen;
                }
            }


        }
        private void SaveLocation()
        {
            Properties.Settings.Default.Location = Location;
            
            Properties.Settings.Default.Save();
        }
        private bool IsLocationVisible(Point location, Size size)
        {
            Rectangle formRect = new Rectangle(location, size);
            return Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(formRect));
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveLocation();
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }


       






    }
}
