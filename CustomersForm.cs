
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace GospelLink
{
    public partial class CustomersForm : Form
    {
        // ---------- colors ----------
        private static readonly Color Navy = Color.FromArgb(24, 25, 52);
        private static readonly Color Indigo = Color.FromArgb(82, 65, 235);
        private static readonly Color IndigoSoft = Color.FromArgb(238, 240, 255);
        private static readonly Color Background = Color.FromArgb(246, 247, 251);
        private static readonly Color CardColor = Color.White;
        private static readonly Color HeaderBackground = Color.FromArgb(249, 250, 252);
        private static readonly Color TextColor = Color.FromArgb(35, 38, 55);
        private static readonly Color Muted = Color.FromArgb(120, 125, 145);
        private static readonly Color BorderColor = Color.FromArgb(225, 228, 238);
        private static readonly Color Green = Color.FromArgb(16, 145, 105);
        private static readonly Color GreenBackground = Color.FromArgb(230, 248, 241);
        private static readonly Color Amber = Color.FromArgb(205, 104, 0);
        private static readonly Color AmberBackground = Color.FromArgb(255, 247, 230);
        private static readonly Color Soft = Color.FromArgb(242, 243, 247);

        private static Font F(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", size, style);
        }

        const int PageSize = 5;

        static readonly string[] Tabs =
        {
            "All Customers",
            "Church & Ministry",
            "Walk-In Patrons",
            "Seminary Students",
            "Pastoral VIP"
        };

        // ---------- sample data ----------
        class RecentOrder
        {
            public string Title = "", Meta = "", Status = "";
            public decimal Amount;
        }

        class Customer
        {
            public string Id = "", Name = "", Initials = "", Email = "",
                Phone = "", Affiliation = "", City = "", Type = "",
                Tier = null, Address = "";

            public int Orders;
            public decimal Spend, Credit;
            public bool Verified, TaxExempt;
            public List<RecentOrder> Recent = new List<RecentOrder>();
        }

        static RecentOrder O(string title, string meta, decimal amount, string status)
        {
            return new RecentOrder
            {
                Title = title,
                Meta = meta,
                Amount = amount,
                Status = status
            };
        }

        static Customer C(
            int num, string name, string initials, string email,
            string phone, string affiliation, string city, string type,
            int orders, decimal spend, decimal credit, bool verified,
            bool taxExempt, string tier, string address,
            params RecentOrder[] recent)
        {
            var c = new Customer
            {
                Id = "CST-" + num,
                Name = name,
                Initials = initials,
                Email = email,
                Phone = phone,
                Affiliation = affiliation,
                City = city,
                Type = type,
                Orders = orders,
                Spend = spend,
                Credit = credit,
                Verified = verified,
                TaxExempt = taxExempt,
                Tier = tier,
                Address = address
            };

            c.Recent.AddRange(recent);
            return c;
        }

        static readonly List<Customer> Customers = new List<Customer>
        {
            C(1021, "Pastor Marcus Bell", "MB", "p.marcus@gracechapel.org",
                "+63 917 555 0122", "Grace Community Chapel", "Quezon City, NCR",
                "Pastoral VIP", 34, 84250m, 3450m, true, true, "VIP Tier 1",
                "Grace Chapel Ministry Center, 142 Katipunan Ave, Loyola Heights, Quezon City",
                O("ESV Pew Bibles (Box of 24)", "Inv #ORD-8942 • Today, 11:42 AM", 11200m, "Delivered"),
                O("Spurgeon Study Commentary", "Inv #ORD-8810 • Oct 28", 4850m, "Completed")),

            C(1022, "Maria Santos", "MS", "maria.santos@gmail.com",
                "+63 918 555 0198", "Independent Bible Study Group", "Pasig City",
                "Retail Patron", 12, 14250m, 0m, false, false, null,
                "Unit 5B, Rosewood Residences, Ortigas Ave, Pasig City",
                O("The Purpose Driven Life (x2)", "Inv #ORD-8491 • Today, 11:15 AM", 900m, "Delivered"),
                O("Daily Devotional Set", "Inv #ORD-8302 • Oct 12", 1350m, "Completed")),

            C(1023, "Dr. Julian Evans", "JE", "jevans@manilaseminary.edu",
                "+63 920 555 0147", "Manila Theological Seminary", "Systematic Theology Dept",
                "Faculty Account", 22, 62400m, 1200m, true, true, "Faculty",
                "Manila Theological Seminary, 28 Taft Ave, Malate, Manila",
                O("Systematic Theology (Box of 12)", "Inv #ORD-8760 • Nov 02", 14400m, "Delivered"),
                O("Greek-English Lexicon", "Inv #ORD-8655 • Oct 21", 3200m, "Completed")),

            C(1024, "Faith Academy Library", "FA", "library@faithacademy.edu.ph",
                "+63 2 8555 0166", "Faith Academy Int'l", "Resource Center",
                "Institutional", 48, 215600m, 5600m, true, true, "Institution",
                "Faith Academy, Km 22 Aguinaldo Hwy, Cavite",
                O("Curriculum Set (x18)", "Inv #ORD-8489 • Today, 09:15 AM", 9800m, "Pending"),
                O("Reference Shelf Restock", "Inv #ORD-8420 • Oct 30", 22400m, "Completed")),

            C(1025, "David Kim", "DK", "david.kim@cornerstonefellowship.ph",
                "+63 917 555 0111", "Cornerstone Youth Fellowship", "Mandaluyong",
                "Youth Leader", 6, 9800m, 0m, false, false, null,
                "Cornerstone Fellowship Hall, 9 Shaw Blvd, Mandaluyong",
                O("Steps to Christ (x40)", "Inv #ORD-8488 • Yesterday", 7200m, "Delivered"),
                O("Youth Study Guides", "Inv #ORD-8277 • Oct 08", 2600m, "Completed")),

            C(1026, "Rev. Anna Reyes", "AR", "anna.reyes@pasiggospel.org",
                "+63 919 555 0133", "Pasig Gospel Church", "Pasig City",
                "Pastoral VIP", 19, 41800m, 900m, true, true, "VIP Tier 2",
                "Pasig Gospel Church, 15 Caruncho Ave, Pasig City",
                O("Pulpit Bibles (x6)", "Inv #ORD-8701 • Oct 31", 8700m, "Delivered"),
                O("Sermon Resource Pack", "Inv #ORD-8566 • Oct 15", 3100m, "Completed")),

            C(1027, "Joshua Tan", "JT", "joshua.tan@gmail.com",
                "+63 917 555 0175", "Walk-in Patron", "Makati City",
                "Retail Patron", 3, 2150m, 0m, false, false, null,
                "Salcedo Village, Makati City",
                O("Mere Christianity", "Inv #ORD-8390 • Oct 26", 395m, "Completed"),
                O("Knowing God", "Inv #ORD-8312 • Oct 14", 520m, "Completed")),

            C(1028, "Grace Lim", "GL", "grace.lim@asmin.edu",
                "+63 918 555 0188", "Asian Seminary of Christian Ministries", "Makati City",
                "Seminary Student", 8, 6400m, 300m, false, false, null,
                "ASCM Student Housing, Pasong Tamo, Makati City",
                O("Church History Textbook", "Inv #ORD-8644 • Oct 22", 1850m, "Completed"),
                O("Hebrew Grammar", "Inv #ORD-8530 • Oct 11", 980m, "Completed")),

            C(1029, "Hope Chapel Ministries", "HC", "office@hopechapel.ph",
                "+63 2 8555 0140", "Hope Chapel Ministries", "Cebu City",
                "Institutional", 27, 98500m, 2100m, true, true, "Institution",
                "Hope Chapel, 21 Osmena Blvd, Cebu City",
                O("Hymnals (Box of 50)", "Inv #ORD-8598 • Oct 18", 17500m, "Delivered"),
                O("Children's Bibles (x30)", "Inv #ORD-8460 • Oct 03", 6900m, "Completed")),

            C(1030, "Samuel Cruz", "SC", "samuel.cruz@yahoo.com",
                "+63 920 555 0102", "Walk-in Patron", "Quezon City",
                "Retail Patron", 5, 3200m, 0m, false, false, null,
                "Project 4, Quezon City",
                O("Steps to Christ", "Inv #ORD-8350 • Oct 20", 180m, "Completed"),
                O("The Cost of Discipleship", "Inv #ORD-8201 • Oct 05", 580m, "Completed"))
        };

        // ---------- state ----------
        Panel _content;
        DataGridView _grid;
        Label _showing;
        FlowLayoutPanel _pager;
        Panel _foot;
        CustomerCard _tabStrip, _detailHost;
        TextBox _searchBox;

        string _tab = Tabs[0], _query = "";
        int _page = 1;

        Customer _selected;
        List<Customer> _rows = new List<Customer>();

        readonly List<Action<int>> _detailLayout = new List<Action<int>>();
        Font _bold;

        public CustomersForm()
        {
            Text = "GospelLink - Customers";
            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            Dock = DockStyle.Fill;
            Font = F(9);
            BackColor = Background;

            Build();
        }

        void Build()
        {
            SuspendLayout();

            if (_content != null)
            {
                Controls.Remove(_content);
                _content.Dispose();
            }

            _bold = F(9, FontStyle.Bold);

            if (_selected == null)
                _selected = Customers[0];

            _content = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Background,
                Padding = new Padding(24, 12, 24, 24)
            };

            Control[] sections =
            {
                BuildTitleRow(),
                BuildKpis(),
                BuildMain()
            };

            for (int i = sections.Length - 1; i >= 0; i--)
                _content.Controls.Add(sections[i]);

            Controls.Add(_content);

            RenderTabs();
            FillGrid();
            RenderDetail();

            ResumeLayout(true);
        }

        // ---------- helpers ----------
        static Label Lbl(
            string text, float size, Color color,
            FontStyle style = FontStyle.Regular,
            int x = 0, int y = 0, Control parent = null)
        {
            var l = new Label
            {
                Text = text,
                UseMnemonic = false,
                AutoSize = true,
                Font = F(size, style),
                ForeColor = color,
                BackColor = Color.Transparent,
                Location = new Point(x, y)
            };

            parent?.Controls.Add(l);
            return l;
        }

        static Label Ellipsis(
            string text, float size, Color color,
            FontStyle style, int x, int y, Control parent)
        {
            var l = new Label
            {
                Text = text,
                UseMnemonic = false,
                AutoEllipsis = true,
                AutoSize = false,
                Font = F(size, style),
                ForeColor = color,
                BackColor = Color.Transparent,
                Location = new Point(x, y),
                Size = new Size(100, (int)(size * 2.1f) + 4)
            };

            parent.Controls.Add(l);
            return l;
        }

        static Button Btn(string text, bool primary, int w, int h = 38)
        {
            var b = new Button
            {
                Text = text,
                UseMnemonic = false,
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = F(9, FontStyle.Bold),
                BackColor = primary ? Indigo : CardColor,
                ForeColor = primary ? Color.White : TextColor
            };

            b.FlatAppearance.BorderColor = primary ? Indigo : BorderColor;
            return b;
        }

        static Panel Wrap(Control inner, int height)
        {
            var p = new Panel
            {
                Dock = DockStyle.Top,
                Height = height,
                Padding = new Padding(0, 8, 0, 8),
                BackColor = Color.Transparent
            };

            inner.Dock = DockStyle.Fill;
            p.Controls.Add(inner);
            return p;
        }

        static string Money(decimal v)
        {
            return "₱" + v.ToString("N0");
        }

        static void Soon(string what)
        {
            MessageBox.Show(
                what + " will be connected in the next development phase.",
                "GospelLink Customers",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        static void TypeColors(string type, out Color fore, out Color back)
        {
            switch (type)
            {
                case "Pastoral VIP":
                    fore = Color.FromArgb(126, 34, 206);
                    back = Color.FromArgb(243, 232, 255);
                    break;

                case "Retail Patron":
                    fore = Muted;
                    back = Soft;
                    break;

                case "Faculty Account":
                case "Institutional":
                    fore = Color.FromArgb(3, 105, 161);
                    back = Color.FromArgb(224, 242, 254);
                    break;

                case "Youth Leader":
                    fore = Amber;
                    back = AmberBackground;
                    break;

                default:
                    fore = Green;
                    back = GreenBackground;
                    break;
            }
        }

        // ---------- title row ----------
        Control BuildTitleRow()
        {
            var row = new Panel
            {
                Dock = DockStyle.Top,
                Height = 130,
                BackColor = Color.Transparent
            };

            var title = Lbl(
                "Customers & Ministry\nPartners",
                20, TextColor, FontStyle.Bold, 0, 8, row);

            row.Controls.Add(new CustomerChip(
                "850 Total", IndigoSoft, Indigo, 28)
            {
                Location = new Point(title.PreferredWidth + 20, 22)
            });

            Lbl(
                "Directory of registered church patrons, seminary libraries, retail\nbuyers, and parish accounts",
                9, Muted, FontStyle.Regular, 0, 88, row);

            var export = Btn("Export Directory (CSV)", false, 190, 38);
            var bulk = Btn("Send Bulk Ministry Announcement", false, 250, 38);
            var add = Btn("+  Add Customer", true, 150, 38);

            export.Click += (_, _) => Soon("Exporting the directory");
            bulk.Click += (_, _) => Soon("Bulk announcements");
            add.Click += (_, _) => Soon("Adding a customer");

            foreach (var b in new[] { export, bulk, add })
            {
                b.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                row.Controls.Add(b);
            }

            row.Resize += (_, _) =>
            {
                add.Location = new Point(row.Width - add.Width, 24);
                bulk.Location = new Point(add.Left - bulk.Width - 10, 24);
                export.Location = new Point(bulk.Left - export.Width - 10, 24);
            };

            return row;
        }

        // ---------- KPI cards ----------
        Control BuildKpis()
        {
            var t = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 4; i++)
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            void Card(
                int col, string caption, string glyph,
                string value, string badge, bool growth, string note)
            {
                var c = new CustomerCard
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(
                        col == 0 ? 0 : 8,
                        0,
                        col == 3 ? 0 : 8,
                        0)
                };

                Lbl(caption, 7.5f, Muted, FontStyle.Bold, 22, 24, c);

                var icon = new CustomerCard
                {
                    Size = new Size(36, 36),
                    Fill = IndigoSoft,
                    Stroke = Color.Transparent,
                    Radius = 8
                };

                Lbl(glyph, 11, Indigo, FontStyle.Bold, 9, 7, icon);
                c.Controls.Add(icon);

                c.Resize += (_, _) =>
                    icon.Location = new Point(c.Width - icon.Width - 18, 16);

                Lbl(value, 24, TextColor, FontStyle.Bold, 20, 54, c);

                var chip = growth
                    ? new CustomerChip(badge, GreenBackground, Green, 22)
                    : new CustomerChip(badge, IndigoSoft, Indigo, 22);

                chip.Location = new Point(22, 108);
                c.Controls.Add(chip);

                Lbl(note, 8, Muted, FontStyle.Regular, chip.Right + 6, 111, c);

                t.Controls.Add(c, col, 0);
            }

            Card(0, "TOTAL ACCOUNTS", "☺", "850", "↑ +10%", true,
                "registered patrons this month");

            Card(1, "ACTIVE CHURCH ACCOUNTS", "⌂", "64", "↑ +4", true,
                "fellowship libraries & ministries");

            Card(2, "PASTORAL PASS HOLDERS", "✦", "128", "15% discount", false,
                "verified ministers & elders");

            Card(3, "LIFETIME COMMUNITY VALUE", "₱", "₱1.85M", "↑ +15%", true,
                "total community circulation");

            return Wrap(t, 176);
        }

        // ---------- list + detail ----------
        Control BuildMain()
        {
            var t = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };

            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var left = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 8, 8)
            };

            left.Controls.Add(BuildList());

            var right = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(8, 8, 0, 8)
            };

            var steward = BuildStewardship();
            steward.Dock = DockStyle.Top;

            _detailHost = new CustomerCard
            {
                Dock = DockStyle.Top,
                Height = 760
            };

            _detailHost.Resize += (_, _) => RunDetailLayout();

            right.Controls.Add(steward);
            right.Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 16,
                BackColor = Color.Transparent
            });

            right.Controls.Add(_detailHost);

            t.Controls.Add(left, 0, 0);
            t.Controls.Add(right, 1, 0);

            return Wrap(t, 1050);
        }

        Control BuildList()
        {
            var card = new CustomerCard
            {
                Dock = DockStyle.Top,
                Height = 616
            };

            _tabStrip = new CustomerCard
            {
                Radius = 10,
                Fill = HeaderBackground,
                Stroke = Color.Transparent,
                Location = new Point(20, 20),
                Height = 42
            };

            card.Controls.Add(_tabStrip);

            var search = new CustomerCard
            {
                Radius = 8,
                Location = new Point(20, 76),
                Size = new Size(320, 38)
            };

            Lbl("⌕", 11, Muted, FontStyle.Regular, 10, 8, search);

            _searchBox = new TextBox
            {
                PlaceholderText = "Search name, church, email...",
                BorderStyle = BorderStyle.None,
                Font = F(9.5f),
                ForeColor = TextColor,
                BackColor = CardColor,
                Location = new Point(34, 10),
                Width = 276
            };

            _searchBox.Text = _query;

            _searchBox.TextChanged += (_, _) =>
            {
                _query = _searchBox.Text;
                _page = 1;
                FillGrid();
            };

            search.Controls.Add(_searchBox);
            card.Controls.Add(search);

            _grid = new DataGridView
            {
                BorderStyle = BorderStyle.None,
                BackgroundColor = CardColor,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = BorderColor,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 44,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = F(9),
                ScrollBars = ScrollBars.None
            };

            _grid.RowTemplate.Height = 72;

            _grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBackground;
            _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderBackground;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            _grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            _grid.ColumnHeadersDefaultCellStyle.Font = F(7.5f, FontStyle.Bold);

            _grid.DefaultCellStyle.BackColor = CardColor;
            _grid.DefaultCellStyle.ForeColor = TextColor;
            _grid.DefaultCellStyle.SelectionBackColor = IndigoSoft;
            _grid.DefaultCellStyle.SelectionForeColor = TextColor;
            _grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            foreach (var (h, w) in new[]
            {
                ("MEMBER ID", 11),
                ("PATRON NAME & CONTACT", 28),
                ("MINISTRY AFFILIATION", 24),
                ("ACCOUNT TYPE", 14),
                ("ORDERS", 8),
                ("LIFETIME SPEND", 15)
            })
            {
                _grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = h,
                    FillWeight = w,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });
            }

            _grid.Columns[4].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            _grid.Columns[5].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            _grid.Columns[5].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            _grid.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= _rows.Count)
                    return;

                Customer c = _rows[e.RowIndex];
                bool sel = c == _selected;

                if (sel)
                {
                    e.CellStyle.BackColor = IndigoSoft;
                    e.CellStyle.SelectionBackColor = IndigoSoft;
                }

                switch (e.ColumnIndex)
                {
                    case 0:
                        e.CellStyle.ForeColor = sel ? Indigo : Muted;
                        e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;

                        if (sel)
                            e.CellStyle.Font = _bold;

                        break;

                    case 3:
                        {
                            TypeColors(c.Type, out Color fore, out Color back);

                            e.CellStyle.ForeColor = fore;
                            e.CellStyle.BackColor = back;
                            e.CellStyle.SelectionForeColor = fore;
                            e.CellStyle.SelectionBackColor = back;
                            break;
                        }

                    case 5:
                        e.CellStyle.Font = _bold;
                        break;
                }
            };

            _grid.CellPainting += (_, e) =>
            {
                if (e.ColumnIndex != 0 ||
                    e.RowIndex < 0 ||
                    e.RowIndex >= _rows.Count ||
                    _rows[e.RowIndex] != _selected)
                    return;

                e.Paint(e.CellBounds, DataGridViewPaintParts.All);

                using (var br = new SolidBrush(Indigo))
                {
                    e.Graphics.FillRectangle(
                        br,
                        e.CellBounds.X,
                        e.CellBounds.Y,
                        4,
                        e.CellBounds.Height);
                }

                e.Handled = true;
            };

            _grid.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= _rows.Count)
                    return;

                _selected = _rows[e.RowIndex];
                _grid.Invalidate();
                RenderDetail();
            };

            card.Controls.Add(_grid);

            _foot = new Panel
            {
                BackColor = CardColor
            };

            _showing = Lbl("", 8.5f, Muted, FontStyle.Regular, 20, 24, _foot);

            _pager = new FlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent
            };

            _foot.Controls.Add(_pager);

            _foot.Resize += (_, _) =>
            {
                _pager.Location = new Point(
                    _foot.Width - _pager.PreferredSize.Width - 20,
                    16);
            };

            card.Controls.Add(_foot);

            card.Resize += (_, _) =>
            {
                _tabStrip.Width = Math.Max(100, card.Width - 40);

                _grid.SetBounds(
                    1, 132,
                    Math.Max(100, card.Width - 2),
                    44 + PageSize * 72);

                _foot.SetBounds(
                    1,
                    132 + 44 + PageSize * 72,
                    Math.Max(100, card.Width - 2),
                    66);
            };

            return card;
        }

        void RenderTabs()
        {
            if (_tabStrip == null)
                return;

            _tabStrip.SuspendLayout();

            while (_tabStrip.Controls.Count > 0)
            {
                Control old = _tabStrip.Controls[0];
                _tabStrip.Controls.RemoveAt(0);
                old.Dispose();
            }

            int x = 6;

            foreach (string tab in Tabs)
            {
                bool active = tab == _tab;

                Font f = F(
                    8.5f,
                    active ? FontStyle.Bold : FontStyle.Regular);

                int w = TextRenderer.MeasureText(tab, f).Width + 30;

                var pill = new CustomerCard
                {
                    Radius = 7,
                    Fill = active ? CardColor : HeaderBackground,
                    Stroke = active ? BorderColor : Color.Transparent,
                    Location = new Point(x, 5),
                    Size = new Size(w, 32),
                    Cursor = Cursors.Hand
                };

                var lbl = new Label
                {
                    Text = tab,
                    UseMnemonic = false,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = f,
                    ForeColor = active ? Indigo : TextColor,
                    BackColor = Color.Transparent,
                    Dock = DockStyle.Fill,
                    Cursor = Cursors.Hand
                };

                pill.Controls.Add(lbl);

                string picked = tab;

                EventHandler pick = (_, _) =>
                    BeginInvoke(new Action(() =>
                    {
                        _tab = picked;
                        _page = 1;
                        RenderTabs();
                        FillGrid();
                    }));

                pill.Click += pick;
                lbl.Click += pick;

                _tabStrip.Controls.Add(pill);
                x += w + 4;
            }

            _tabStrip.ResumeLayout(true);
        }

        static bool InTab(Customer c, string tab)
        {
            switch (tab)
            {
                case "Church & Ministry":
                    return c.Type == "Pastoral VIP" ||
                           c.Type == "Institutional" ||
                           c.Type == "Youth Leader";

                case "Walk-In Patrons":
                    return c.Type == "Retail Patron";

                case "Seminary Students":
                    return c.Type == "Faculty Account" ||
                           c.Type == "Seminary Student";

                case "Pastoral VIP":
                    return c.Type == "Pastoral VIP";

                default:
                    return true;
            }
        }

        void FillGrid()
        {
            if (_grid == null || _showing == null)
                return;

            string q = (_query ?? "").Trim().ToLowerInvariant();

            List<Customer> filtered = Customers
                .Where(c =>
                    InTab(c, _tab) &&
                    (q == "" ||
                    (c.Name + " " + c.Email + " " +
                     c.Affiliation + " " + c.Id)
                    .ToLowerInvariant().Contains(q)))
                .ToList();

            int pages = Math.Max(
                1,
                (int)Math.Ceiling(filtered.Count / (double)PageSize));

            _page = Math.Max(1, Math.Min(_page, pages));

            _rows = filtered
                .Skip((_page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            _grid.Rows.Clear();

            foreach (Customer c in _rows)
            {
                _grid.Rows.Add(
                    c.Id,
                    c.Name + (c.Verified ? "  ✔" : "") + "\n" + c.Email,
                    c.Affiliation + "\n" + c.City,
                    c.Type,
                    c.Orders,
                    Money(c.Spend));
            }

            _grid.ClearSelection();

            int first = filtered.Count == 0
                ? 0
                : (_page - 1) * PageSize + 1;

            int last = (_page - 1) * PageSize + _rows.Count;

            _showing.Text =
                "Showing " + first + " - " + last +
                " of " + filtered.Count + " accounts";

            RebuildPager(pages);
        }

        void RebuildPager(int pages)
        {
            if (_pager == null)
                return;

            _pager.SuspendLayout();

            while (_pager.Controls.Count > 0)
            {
                Control old = _pager.Controls[0];
                _pager.Controls.RemoveAt(0);
                old.Dispose();
            }

            void Add(string text, bool active, int w, bool enabled, int target)
            {
                var b = Btn(text, active, w, 32);

                b.Margin = new Padding(0, 0, 6, 0);

                if (!active)
                    b.ForeColor = enabled ? TextColor : Muted;

                b.Enabled = enabled;

                b.Click += (_, _) =>
                    BeginInvoke(new Action(() =>
                    {
                        _page = target;
                        FillGrid();
                    }));

                _pager.Controls.Add(b);
            }

            Add("Previous", false, 86, _page > 1, _page - 1);

            var nums = new SortedSet<int>(
                new[] { 1, _page - 1, _page, _page + 1, pages }
                .Where(n => n >= 1 && n <= pages));

            int prev = 0;

            foreach (int n in nums)
            {
                if (n - prev > 1)
                {
                    _pager.Controls.Add(new Label
                    {
                        Text = "…",
                        AutoSize = true,
                        ForeColor = Muted,
                        BackColor = Color.Transparent,
                        Margin = new Padding(4, 8, 10, 0)
                    });
                }

                Add(n.ToString(), n == _page, 36, true, n);
                prev = n;
            }

            Add("Next", false, 60, _page < pages, _page + 1);

            _pager.ResumeLayout(true);

            if (_foot != null)
            {
                _pager.Location = new Point(
                    _foot.Width - _pager.PreferredSize.Width - 20,
                    16);
            }
        }

        // ---------- selected customer detail ----------
        void RunDetailLayout()
        {
            if (_detailHost == null)
                return;

            int w = _detailHost.Width;

            foreach (Action<int> a in _detailLayout)
                a(w);
        }

        void RenderDetail()
        {
            if (_detailHost == null)
                return;

            Customer c = _selected;

            _detailHost.SuspendLayout();

            while (_detailHost.Controls.Count > 0)
            {
                Control old = _detailHost.Controls[0];
                _detailHost.Controls.RemoveAt(0);
                old.Dispose();
            }

            _detailLayout.Clear();

            if (c == null)
            {
                _detailHost.ResumeLayout(true);
                return;
            }

            void Fit(Control ctl, int x, int y, int height)
            {
                ctl.Location = new Point(x, y);
                ctl.Height = height;

                _detailLayout.Add(w =>
                    ctl.Width = Math.Max(50, w - 2 * x));
            }

            // header
            var avatar = new CustomerCard
            {
                Size = new Size(48, 48),
                Location = new Point(22, 22),
                Fill = Indigo,
                Stroke = Color.Transparent,
                Radius = 24
            };

            var ini = Lbl(
                c.Initials, 11, Color.White,
                FontStyle.Bold, 0, 0, avatar);

            ini.Location = new Point(
                (48 - ini.PreferredWidth) / 2,
                13);

            _detailHost.Controls.Add(avatar);

            CustomerChip tier = null;

            if (c.Tier != null)
            {
                tier = new CustomerChip(c.Tier, IndigoSoft, Indigo, 26);
                _detailHost.Controls.Add(tier);
            }

            var name = Ellipsis(
                c.Name, 12.5f, TextColor,
                FontStyle.Bold, 82, 20, _detailHost);

            var sub = Ellipsis(
                c.Id + " • " + c.Affiliation,
                8.5f, Muted, FontStyle.Regular,
                82, 50, _detailHost);

            _detailLayout.Add(w =>
            {
                if (tier != null)
                    tier.Location = new Point(w - tier.Width - 22, 22);

                name.Width = Math.Max(
                    40,
                    w - 82 - (tier != null ? tier.Width + 34 : 22));

                sub.Width = Math.Max(40, w - 82 - 22);
            });

            int y = 96;

            // tax-exempt banner
            if (c.TaxExempt)
            {
                var tax = new CustomerCard
                {
                    Radius = 8,
                    Fill = GreenBackground,
                    Stroke = Color.FromArgb(90, Green)
                };

                Lbl("⛨", 14, Green, FontStyle.Bold, 14, 20, tax);

                Lbl(
                    "Ministry Tax-Exempt Validated",
                    8.5f, Green, FontStyle.Bold, 46, 16, tax);

                Lbl(
                    "BIR Form 2303 on file • 0% VAT on\nScriptural texts",
                    8, Green, FontStyle.Regular, 46, 38, tax);

                _detailHost.Controls.Add(tax);

                Fit(tax, 22, y, 86);
                y += 102;
            }

            // two stat boxes
            var boxL = new CustomerCard
            {
                Radius = 8,
                Fill = HeaderBackground,
                Stroke = Color.Transparent,
                Height = 104,
                Location = new Point(22, y)
            };

            Lbl("Lifetime Spend", 8, Muted, FontStyle.Regular, 14, 14, boxL);
            Lbl(Money(c.Spend), 14, TextColor, FontStyle.Bold, 12, 36, boxL);
            Lbl(c.Orders + " total orders", 8, Green, FontStyle.Regular, 14, 72, boxL);

            var boxR = new CustomerCard
            {
                Radius = 8,
                Fill = HeaderBackground,
                Stroke = Color.Transparent,
                Height = 104,
                Location = new Point(0, y)
            };

            Lbl("Store Credit / Balance", 8, Muted, FontStyle.Regular, 14, 14, boxR);
            Lbl("₱" + c.Credit.ToString("N2"), 14, Indigo, FontStyle.Bold, 12, 36, boxR);
            Lbl("Available to apply", 8, Muted, FontStyle.Regular, 14, 72, boxR);

            _detailHost.Controls.Add(boxL);
            _detailHost.Controls.Add(boxR);

            _detailLayout.Add(w =>
            {
                int bw = Math.Max(60, (w - 44 - 10) / 2);

                boxL.Width = bw;
                boxR.Width = bw;
                boxR.Left = 22 + bw + 10;
            });

            y += 122;

            // contact lines
            Fit(
                Ellipsis("✉   " + c.Email, 9, TextColor,
                    FontStyle.Regular, 22, y, _detailHost),
                22, y, 24);

            y += 28;

            Fit(
                Ellipsis("☏   " + c.Phone + " (Mobile / Viber)", 9,
                    TextColor, FontStyle.Regular, 22, y, _detailHost),
                22, y, 24);

            y += 28;

            var addr = new Label
            {
                Text = "⌖   " + c.Address,
                UseMnemonic = false,
                AutoSize = false,
                Font = F(9),
                ForeColor = TextColor,
                BackColor = Color.Transparent
            };

            _detailHost.Controls.Add(addr);
            Fit(addr, 22, y, 52);

            y += 66;

            var line = new Panel
            {
                BackColor = BorderColor
            };

            _detailHost.Controls.Add(line);
            Fit(line, 22, y, 1);

            y += 18;

            // recent orders
            Lbl(
                "RECENT LITERATURE ORDERS",
                7.5f, Muted, FontStyle.Bold,
                22, y, _detailHost);

            var viewAll = Lbl(
                "View All", 8.5f, Indigo,
                FontStyle.Bold, 0, y - 1, _detailHost);

            viewAll.Cursor = Cursors.Hand;
            viewAll.Click += (_, _) => Soon("The full order history");

            _detailLayout.Add(w =>
                viewAll.Left = w - viewAll.Width - 22);

            y += 26;

            foreach (RecentOrder o in c.Recent.Take(2))
            {
                var item = new CustomerCard
                {
                    Radius = 8,
                    Height = 80
                };

                var icon = new CustomerCard
                {
                    Size = new Size(36, 36),
                    Location = new Point(12, 22),
                    Fill = IndigoSoft,
                    Stroke = Color.Transparent,
                    Radius = 8
                };

                Lbl("▤", 11, Indigo, FontStyle.Bold, 9, 7, icon);
                item.Controls.Add(icon);

                var oTitle = Ellipsis(
                    o.Title, 8.5f, TextColor,
                    FontStyle.Bold, 58, 16, item);

                var oMeta = Ellipsis(
                    o.Meta, 7.5f, Muted,
                    FontStyle.Regular, 58, 44, item);

                var amount = Lbl(
                    Money(o.Amount), 9.5f,
                    TextColor, FontStyle.Bold, 0, 14, item);

                CustomerChip st =
                    o.Status == "Delivered"
                    ? new CustomerChip(o.Status, GreenBackground, Green, 20)
                    : o.Status == "Pending"
                        ? new CustomerChip(o.Status, AmberBackground, Amber, 20)
                        : new CustomerChip(o.Status, Soft, Muted, 20);

                item.Controls.Add(st);

                item.Resize += (_, _) =>
                {
                    amount.Left = item.Width - amount.Width - 12;

                    st.Location = new Point(
                        item.Width - st.Width - 12,
                        42);

                    oTitle.Width = Math.Max(40, amount.Left - 66);
                    oMeta.Width = Math.Max(40, st.Left - 66);
                };

                _detailHost.Controls.Add(item);
                Fit(item, 22, y, 80);

                y += 90;
            }

            // actions
            var create = Btn("Create Ministry Order", true, 100, 44);
            create.Click += (_, _) => Soon("Creating a ministry order");

            var edit = Btn("✎", false, 44, 44);
            edit.Click += (_, _) => Soon("Editing this customer");

            _detailHost.Controls.Add(create);
            _detailHost.Controls.Add(edit);

            int by = y + 8;

            _detailLayout.Add(w =>
            {
                edit.Location = new Point(
                    w - edit.Width - 22,
                    by);

                create.SetBounds(
                    22,
                    by,
                    Math.Max(80, w - 44 - edit.Width - 10),
                    44);
            });

            _detailHost.ResumeLayout(true);
            RunDetailLayout();
        }

        // ---------- Ministry Stewardship card ----------
        Control BuildStewardship()
        {
            var card = new CustomerCard
            {
                Radius = 14,
                Fill = Navy,
                Stroke = Color.Transparent,
                Height = 232
            };

            var chip = new CustomerChip(
                "MINISTRY STEWARDSHIP",
                Color.FromArgb(50, 56, 130),
                Color.FromArgb(196, 202, 255),
                24);

            chip.Location = new Point(22, 22);
            card.Controls.Add(chip);

            var glyph = Lbl(
                "⌂", 16, Color.FromArgb(220, 224, 245),
                FontStyle.Regular, 0, 20, card);

            Lbl(
                "Parish Accounts Growth",
                14, Color.White, FontStyle.Bold,
                22, 62, card);

            var quote = new Label
            {
                Text = "\"Each of you should use whatever gift you have received to serve others, as faithful stewards of God's grace.\"",
                UseMnemonic = false,
                AutoSize = false,
                Font = F(9),
                ForeColor = Color.FromArgb(214, 218, 238),
                BackColor = Color.Transparent,
                Location = new Point(22, 96),
                Height = 66
            };

            card.Controls.Add(quote);

            var divider = new Panel
            {
                Height = 1,
                BackColor = Color.FromArgb(60, 66, 120)
            };

            card.Controls.Add(divider);

            var cite = Lbl(
                "Scripture Citation:",
                8.5f, Color.FromArgb(180, 186, 215),
                FontStyle.Regular, 22, 0, card);

            var verse = Lbl(
                "1 Peter 4:10",
                9, Color.FromArgb(150, 160, 255),
                FontStyle.Bold, 0, 0, card);

            card.Resize += (_, _) =>
            {
                glyph.Left = card.Width - glyph.Width - 22;

                quote.Width = Math.Max(60, card.Width - 44);

                divider.SetBounds(
                    22,
                    card.Height - 58,
                    Math.Max(40, card.Width - 44),
                    1);

                cite.Top = card.Height - 40;

                verse.Location = new Point(
                    card.Width - verse.Width - 22,
                    card.Height - 40);
            };

            return card;
        }
    }

    // =========================================================
    // LOCAL CUSTOMER CARD
    // Replaces the CatalogCard dependency.
    // =========================================================
    public class CustomerCard : Panel
    {
        public Color Fill { get; set; } = Color.White;
        public Color Stroke { get; set; } = Color.FromArgb(225, 228, 238);
        public int Radius { get; set; } = 12;

        public CustomerCard()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(
                0, 0,
                Math.Max(0, Width - 1),
                Math.Max(0, Height - 1));

            using (GraphicsPath path = Round(rect, Radius))
            using (SolidBrush brush = new SolidBrush(Fill))
            using (Pen pen = new Pen(Stroke))
            {
                e.Graphics.FillPath(brush, path);

                if (Stroke != Color.Transparent)
                    e.Graphics.DrawPath(pen, path);
            }
        }

        public static GraphicsPath Round(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();

            int d = Math.Max(1, radius * 2);

            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }
    }

    // =========================================================
    // LOCAL CUSTOMER CHIP
    // Replaces the Catalog Chip dependency.
    // =========================================================
    public class CustomerChip : Panel
    {
        private readonly string _text;
        private readonly Color _fill;
        private readonly Color _fore;
        private readonly int _chipHeight;

        public CustomerChip(
            string text,
            Color fill,
            Color fore,
            int height = 24)
        {
            _text = text;
            _fill = fill;
            _fore = fore;
            _chipHeight = height;

            AutoSize = true;
            Height = height;
            Width = TextRenderer.MeasureText(
                text,
                new Font("Segoe UI", 8, FontStyle.Bold)).Width + 20;

            BackColor = Color.Transparent;
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(
                0, 0,
                Math.Max(0, Width - 1),
                Math.Max(0, _chipHeight - 1));

            using (GraphicsPath path = CustomerCard.Round(
                rect, _chipHeight / 2))
            using (SolidBrush brush = new SolidBrush(_fill))
            using (Font font = new Font(
                "Segoe UI", 8, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(_fore))
            {
                e.Graphics.FillPath(brush, path);

                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                e.Graphics.DrawString(
                    _text,
                    font,
                    textBrush,
                    rect,
                    sf);
            }
        }
    }
}
