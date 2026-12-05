
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GospelLink
{
    public partial class SignInForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private CheckBox chkRemember;
        private RoundedButton btnSignIn;
        private Button btnShowPassword;
        private RoundedPanel card;
        private GradientPanel leftPanel;

        public SignInForm()
        {
            InitializeComponent();

            try
            {
                DatabaseHelper.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database initialization failed:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                throw;
            }

            BuildUI();
        }

        private void BuildUI()
        {
            // FORM SETTINGS
            Text = "GospelLink - Sign In";
            Size = new Size(900, 650);
            MinimumSize = new Size(750, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(233, 227, 218);
            DoubleBuffered = true;

            // MAIN CARD
            card = new RoundedPanel();
            card.Size = new Size(700, 440);
            card.Radius = 20;
            card.BackColor = Color.White;

            // LEFT PANEL
            leftPanel = new GradientPanel();
            leftPanel.Location = new Point(0, 0);
            leftPanel.Size = new Size(350, 440);
            leftPanel.StartColor = Color.FromArgb(184, 177, 168);
            leftPanel.EndColor = Color.FromArgb(12, 17, 25);

            // RIGHT PANEL
            Panel rightPanel = new Panel();
            rightPanel.Location = new Point(350, 0);
            rightPanel.Size = new Size(350, 440);
            rightPanel.BackColor = Color.White;

            // WELCOME BACK
            Label welcome = new Label();
            welcome.Text = "Welcome Back!";
            welcome.Font = new Font("Segoe UI", 21, FontStyle.Bold);
            welcome.ForeColor = Color.FromArgb(15, 29, 49);
            welcome.Location = new Point(42, 95);
            welcome.AutoSize = true;

            // DESCRIPTION
            Label signInSubtitle = new Label();
            signInSubtitle.Text = "Sign in to continue to GospelLink";
            signInSubtitle.Font = new Font("Segoe UI", 9);
            signInSubtitle.ForeColor = Color.Gray;
            signInSubtitle.Location = new Point(44, 133);
            signInSubtitle.AutoSize = true;

            // USERNAME LABEL
            Label usernameLabel = new Label();
            usernameLabel.Text = "Username";
            usernameLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            usernameLabel.Location = new Point(44, 180);
            usernameLabel.AutoSize = true;

            // USERNAME TEXTBOX
            txtUsername = new TextBox();
            txtUsername.Font = new Font("Segoe UI", 10);
            txtUsername.Location = new Point(44, 202);
            txtUsername.Size = new Size(260, 30);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.PlaceholderText = "Enter your username";

            // PASSWORD LABEL
            Label passwordLabel = new Label();
            passwordLabel.Text = "Password";
            passwordLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            passwordLabel.Location = new Point(44, 245);
            passwordLabel.AutoSize = true;

            // PASSWORD TEXTBOX
            txtPassword = new TextBox();
            txtPassword.Font = new Font("Segoe UI", 10);
            txtPassword.Location = new Point(44, 267);
            txtPassword.Size = new Size(260, 30);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.UseSystemPasswordChar = true;

            // SHOW / HIDE PASSWORD
            btnShowPassword = new Button();
            btnShowPassword.Text = "Show";
            btnShowPassword.Font = new Font("Segoe UI", 8);
            btnShowPassword.Location = new Point(254, 268);
            btnShowPassword.Size = new Size(48, 27);
            btnShowPassword.FlatStyle = FlatStyle.Flat;
            btnShowPassword.FlatAppearance.BorderSize = 0;
            btnShowPassword.BackColor = Color.White;
            btnShowPassword.ForeColor = Color.FromArgb(75, 70, 190);
            btnShowPassword.Cursor = Cursors.Hand;

            btnShowPassword.Click += (s, e) =>
            {
                txtPassword.UseSystemPasswordChar =
                    !txtPassword.UseSystemPasswordChar;

                btnShowPassword.Text =
                    txtPassword.UseSystemPasswordChar ? "Show" : "Hide";
            };

            // REMEMBER ME
            chkRemember = new CheckBox();
            chkRemember.Text = "Remember Me";
            chkRemember.Font = new Font("Segoe UI", 8);
            chkRemember.ForeColor = Color.FromArgb(65, 75, 95);
            chkRemember.Location = new Point(44, 310);
            chkRemember.AutoSize = true;

    

            // SIGN IN BUTTON
            btnSignIn = new RoundedButton();
            btnSignIn.Text = "Sign In";
            btnSignIn.Location = new Point(44, 345);
            btnSignIn.Size = new Size(260, 40);
            btnSignIn.BackColor = Color.FromArgb(62, 57, 205);
            btnSignIn.ForeColor = Color.White;
            btnSignIn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSignIn.Radius = 9;
            btnSignIn.Cursor = Cursors.Hand;
            btnSignIn.Click += BtnSignIn_Click;

            // REGISTER LINK
            Label register = new Label();
            register.Text = "Don't have an account? Register here";
            register.Font = new Font("Segoe UI", 8);
            register.ForeColor = Color.FromArgb(65, 75, 105);
            register.Location = new Point(75, 397);
            register.AutoSize = true;
            register.Cursor = Cursors.Hand;

            register.Click += (s, e) =>
            {
                this.Hide();

                using (RegisterForm registerForm = new RegisterForm())
                {
                    registerForm.ShowDialog();
                }

                this.Show();
            };

            // ADD CONTROLS TO RIGHT PANEL
            rightPanel.Controls.Add(welcome);
            rightPanel.Controls.Add(signInSubtitle);
            rightPanel.Controls.Add(usernameLabel);
            rightPanel.Controls.Add(txtUsername);
            rightPanel.Controls.Add(passwordLabel);
            rightPanel.Controls.Add(txtPassword);
            rightPanel.Controls.Add(btnShowPassword);
            rightPanel.Controls.Add(chkRemember);
            rightPanel.Controls.Add(btnSignIn);
            rightPanel.Controls.Add(register);

            // ADD PANELS TO CARD
            card.Controls.Add(leftPanel);
            card.Controls.Add(rightPanel);

            Controls.Add(card);

            CenterCard();
            Resize += (s, e) => CenterCard();
        }

        private void CenterCard()
        {
            if (card != null)
            {
                card.Location = new Point(
                    (ClientSize.Width - card.Width) / 2,
                    (ClientSize.Height - card.Height) / 2
                );
            }
        }

        // SIGN IN VALIDATION USING SQLITE
        private void BtnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                bool isValid = DatabaseHelper.ValidateLogin(
                    username,
                    password
                );

                if (isValid)
                {
                    MessageBox.Show(
                        "Welcome to GospelLink!",
                        "Login Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.Hide();

                    using (DashboardForm dashboard = new DashboardForm())
                    {
                        dashboard.ShowDialog();
                    }

                    // Return to Sign In after Dashboard closes
                    this.Show();

                    txtPassword.Clear();
                    txtUsername.Clear();
                }
                else
                {
                    MessageBox.Show(
                        "Invalid username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to connect to the database: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }

    // ROUNDED PANEL
    public class RoundedPanel : Panel
    {
        public int Radius { get; set; } = 20;

        public RoundedPanel()
        {
            DoubleBuffered = true;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (Width <= 0 || Height <= 0)
                return;

            using (GraphicsPath path = new GraphicsPath())
            {
                int r = Math.Min(Radius, Math.Min(Width, Height) / 2);

                path.AddArc(0, 0, r * 2, r * 2, 180, 90);
                path.AddArc(Width - r * 2, 0, r * 2, r * 2, 270, 90);
                path.AddArc(
                    Width - r * 2, Height - r * 2,
                    r * 2, r * 2, 0, 90);
                path.AddArc(
                    0, Height - r * 2,
                    r * 2, r * 2, 90, 90);

                path.CloseFigure();
                Region = new Region(path);
            }
        }
    }

    // GRADIENT PANEL

    public class GradientPanel : Panel
    {
        public Color StartColor { get; set; }
        public Color EndColor { get; set; }

        public GradientPanel()
        {
            DoubleBuffered = true;
            StartColor = Color.FromArgb(190, 182, 171);
            EndColor = Color.FromArgb(12, 14, 18);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (Width <= 0 || Height <= 0)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint =
                System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // BACKGROUND GRADIENT
            using (LinearGradientBrush brush =
                new LinearGradientBrush(
                    ClientRectangle,
                    StartColor,
                    EndColor,
                    90F))
            {
                ColorBlend blend = new ColorBlend();

                blend.Colors = new Color[]
                {
                Color.FromArgb(190, 182, 171),
                Color.FromArgb(105, 101, 96),
                Color.FromArgb(24, 27, 31),
                Color.FromArgb(12, 14, 18)
                };

                blend.Positions = new float[]
                {
                0.0f, 0.28f, 0.62f, 1.0f
                };

                brush.InterpolationColors = blend;
                g.FillRectangle(brush, ClientRectangle);
            }

            // CENTER ALIGNMENT
            StringFormat center = new StringFormat();
            center.Alignment = StringAlignment.Center;
            center.LineAlignment = StringAlignment.Center;

            // LOGO WHITE ROUNDED SQUARE
            Rectangle logoRect = new Rectangle(
                (Width - 44) / 2, 34, 44, 44);

            using (GraphicsPath logoPath = RoundedRectangle(
                logoRect, 13))
            using (SolidBrush white = new SolidBrush(Color.White))
            {
                g.FillPath(white, logoPath);
            }

            // PURPLE BOOK LOGO
            using (SolidBrush purple = new SolidBrush(
                Color.FromArgb(76, 64, 220)))
            {
                Point[] book =
                {
                new Point(logoRect.Left + 14, logoRect.Top + 14),
                new Point(logoRect.Left + 22, logoRect.Top + 16),
                new Point(logoRect.Left + 29, logoRect.Top + 14),
                new Point(logoRect.Left + 29, logoRect.Top + 29),
                new Point(logoRect.Left + 22, logoRect.Top + 27),
                new Point(logoRect.Left + 14, logoRect.Top + 29)
            };

                g.FillPolygon(purple, book);
            }

            // GOSPELLINK TITLE
            using (Font titleFont = new Font(
                "Segoe UI", 19, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(
                Color.FromArgb(17, 27, 45)))
            {
                g.DrawString(
                    "GospelLink",
                    titleFont,
                    titleBrush,
                    new RectangleF(0, 86, Width, 35),
                    center);
            }

            // SUBTITLE
            using (Font subtitleFont = new Font(
            "Segoe UI", 9, FontStyle.Bold))
            using (SolidBrush subtitleBrush = new SolidBrush(
                Color.FromArgb(48, 54, 68)))
            {
                g.DrawString(
                    "Christian Literature & Inventory Platform\nwith AI Assistance",
                    subtitleFont,
                    subtitleBrush,
                    new RectangleF(12, 121, Width - 24, 42),
                    center);
            }

            // SUBTLE CROSS
            using (SolidBrush crossBrush = new SolidBrush(
                Color.FromArgb(90, 20, 35, 76)))
            {
                int cx = Width / 2;

                g.FillRectangle(
                    crossBrush, cx - 4, 174, 8, 57);

                g.FillRectangle(
                    crossBrush, cx - 13, 190, 26, 8);
            }

            // WARM GLOW BEHIND THE BIBLE
            int glowX = Width / 2;
            int glowY = Height - 137;

            for (int i = 5; i >= 1; i--)
            {
                int alpha = 9 + (6 - i) * 5;

                using (SolidBrush glow = new SolidBrush(
                    Color.FromArgb(alpha, 255, 174, 76)))
                {
                    g.FillEllipse(
                        glow,
                        glowX - 90 + (i * 5),
                        glowY - 42 + (i * 3),
                        180 - (i * 10),
                        75 - (i * 6));
                }
            }

            // OPEN BIBLE
            DrawOpenBible(g, glowX, glowY);

            // BIBLE VERSE
            using (Font verseFont = new Font(
                "Segoe UI", 8, FontStyle.Italic))
            using (SolidBrush verseBrush = new SolidBrush(
                Color.FromArgb(225, 230, 238)))
            {
                g.DrawString(
                    "\"For I can do everything through Christ,\nwho gives me strength.\"",
                    verseFont,
                    verseBrush,
                    new RectangleF(18, Height - 78, Width - 36, 34),
                    center);
            }

            // VERSE REFERENCE
            using (Font referenceFont = new Font(
                "Segoe UI", 7, FontStyle.Bold))
            using (SolidBrush referenceBrush = new SolidBrush(
                Color.FromArgb(155, 164, 180)))
            {
                g.DrawString(
                    "— PHILIPPIANS 4:13",
                    referenceFont,
                    referenceBrush,
                    new RectangleF(0, Height - 45, Width, 18),
                    center);
            }

            center.Dispose();
        }

        private void DrawOpenBible(Graphics g, int x, int y)
        {
            GraphicsState state = g.Save();

            // LEFT PAGE
            using (GraphicsPath leftPage = new GraphicsPath())
            {
                leftPage.AddBezier(
                    x, y - 5,
                    x - 19, y - 12,
                    x - 40, y - 13,
                    x - 61, y - 9);

                leftPage.AddLine(
                    x - 61, y - 9,
                    x - 61, y + 7);

                leftPage.AddBezier(
                    x - 61, y + 7,
                    x - 40, y + 4,
                    x - 18, y + 7,
                    x, y + 13);

                leftPage.CloseFigure();

                using (LinearGradientBrush pageBrush =
                    new LinearGradientBrush(
                        new Rectangle(x - 65, y - 15, 65, 35),
                        Color.White,
                        Color.FromArgb(205, 195, 177),
                        90F))
                {
                    g.FillPath(pageBrush, leftPage);
                }

                using (Pen pagePen = new Pen(
                    Color.FromArgb(180, 153, 135), 1))
                {
                    g.DrawPath(pagePen, leftPage);
                }
            }

            // RIGHT PAGE
            using (GraphicsPath rightPage = new GraphicsPath())
            {
                rightPage.AddBezier(
                    x, y - 5,
                    x + 19, y - 12,
                    x + 40, y - 13,
                    x + 61, y - 9);

                rightPage.AddLine(
                    x + 61, y - 9,
                    x + 61, y + 7);

                rightPage.AddBezier(
                    x + 61, y + 7,
                    x + 40, y + 4,
                    x + 18, y + 7,
                    x, y + 13);

                rightPage.CloseFigure();

                using (LinearGradientBrush pageBrush =
                    new LinearGradientBrush(
                        new Rectangle(x, y - 15, 65, 35),
                        Color.White,
                        Color.FromArgb(205, 195, 177),
                        90F))
                {
                    g.FillPath(pageBrush, rightPage);
                }

                using (Pen pagePen = new Pen(
                    Color.FromArgb(180, 153, 135), 1))
                {
                    g.DrawPath(pagePen, rightPage);
                }
            }

            // CENTER BOOK SPINE
            using (Pen spine = new Pen(
                Color.FromArgb(130, 130, 35, 35), 2))
            {
                g.DrawLine(
                    spine, x, y - 5, x, y + 12);
            }

            // PAGE DETAILS
            using (Pen lines = new Pen(
                Color.FromArgb(115, 158, 148, 135), 0.7f))
            {
                for (int i = 0; i < 3; i++)
                {
                    int yy = y - 3 + (i * 4);

                    g.DrawLine(lines,
                        x - 48, yy,
                        x - 17, yy + 2);

                    g.DrawLine(lines,
                        x + 17, yy + 2,
                        x + 48, yy);
                }
            }

            g.Restore(state);
        }

        private GraphicsPath RoundedRectangle(
            Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            int diameter = radius * 2;

            path.AddArc(
                rect.X, rect.Y,
                diameter, diameter, 180, 90);

            path.AddArc(
                rect.Right - diameter, rect.Y,
                diameter, diameter, 270, 90);

            path.AddArc(
                rect.Right - diameter,
                rect.Bottom - diameter,
                diameter, diameter, 0, 90);

            path.AddArc(
                rect.X, rect.Bottom - diameter,
                diameter, diameter, 90, 90);

            path.CloseFigure();

            return path;
        }
    }


    // ROUNDED BUTTON
    public class RoundedButton : Button
    {
        public int Radius { get; set; } = 8;

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (Width <= 0 || Height <= 0)
                return;

            using (GraphicsPath path = new GraphicsPath())
            {
                int r = Math.Min(Radius, Math.Min(Width, Height) / 2);

                path.AddArc(0, 0, r * 2, r * 2, 180, 90);
                path.AddArc(Width - r * 2, 0, r * 2, r * 2, 270, 90);
                path.AddArc(
                    Width - r * 2, Height - r * 2,
                    r * 2, r * 2, 0, 90);
                path.AddArc(
                    0, Height - r * 2,
                    r * 2, r * 2, 90, 90);

                path.CloseFigure();
                Region = new Region(path);
            }
        }
    }
}
