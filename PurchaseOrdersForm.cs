
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GospelLink
{
    public partial class PurchaseOrdersForm : Form
    {
        const string AllSuppliers = "All Suppliers (All Publishers)";
        const int PageSize = 5;
        const decimal ApprovalThreshold = 50000m;

        // ---------- local light-theme colors ----------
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
        private static readonly Color Soft = Color.FromArgb(242, 243, 248);

        private static Font F(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", size, style);
        }

        Panel _content;
        bool _dirty;
        DataGridView _grid;
        Label _filterCount;
        Label _showing;
        FlowLayoutPanel _pager;
        Panel _foot;

        string _supplier = AllSuppliers;
        string _status = "All Statuses";
        string _range = "All time";

        int _page = 1;

        List<Po> _rows = new List<Po>();
        Font _bold;

        // ---------- sample data ----------
        class Po
        {
            public string Number = "";
            public string Supplier = "";
            public string SupplierEmail = "";
            public string Sku = "";
            public string ProductTitle = "";
            public string Terms = "Net 30";
            public string Status = "";
            public string Manifest = "";
            public string Destination = "Manila Central Hub";

            public int Units;
            public decimal TotalCost;

            public DateTime Created;
            public DateTime Expected;
            public DateTime? Received;

            public string ExpectedNote
            {
                get
                {
                    if (Status == "Received")
                        return "Fulfilled";

                    if (Status == "Pending Approval")
                        return "Awaiting approval";

                    int days = (Expected.Date - DateTime.Today).Days;

                    if (days < 0)
                        return "Overdue by " + (-days) + (days == -1 ? " day" : " days");

                    if (days == 0)
                        return "Arriving today";

                    if (days == 1)
                        return "Arriving tomorrow";

                    return "In " + days + " days";
                }
            }

            public bool IsLate
            {
                get
                {
                    if (Status == "Received")
                        return Received.HasValue && Received.Value.Date > Expected.Date;

                    return Status != "Pending Approval" && Expected.Date < DateTime.Today;
                }
            }
        }

        static Po MakePo(
            int num,
            string supplier,
            string email,
            string title,
            int units,
            decimal cost,
            string terms,
            string status,
            int createdDaysAgo,
            int expectedInDays,
            string manifest,
            string destination)
        {
            DateTime today = DateTime.Today;

            return new Po
            {
                Number = "PO-" + today.Year + "-" + num.ToString("000"),
                Supplier = supplier,
                SupplierEmail = email,
                ProductTitle = title,
                Units = units,
                TotalCost = cost,
                Terms = terms,
                Status = status,
                Created = today.AddDays(-createdDaysAgo),
                Expected = today.AddDays(expectedInDays),
                Received = status == "Received"
                    ? today.AddDays(expectedInDays)
                    : (DateTime?)null,
                Manifest = manifest,
                Destination = destination
            };
        }

        // Newest first
        static readonly List<Po> Pos = new List<Po>
        {
            MakePo(89, "Crossway Books Inc.", "orders@crossway.org",
                "The Cost of Discipleship", 150, 60000m, "Net 30",
                "Pending Approval", 1, 14, "#TR-9950", "Manila Central Hub"),

            MakePo(88, "Zondervan / HarperCollins Christian", "supply@harpercollins.com",
                "Knowing God", 150, 52500m, "Net 30",
                "Pending Approval", 2, 12, "#TR-9947", "Manila Central Hub"),

            MakePo(87, "Crossway Books Inc.", "orders@crossway.org",
                "ESV Study Bible & Devotional Bibles", 120, 78000m, "Net 30",
                "Shipped", 5, 4, "#TR-9941", "Manila Port Customs"),

            MakePo(86, "Zondervan / HarperCollins Christian", "supply@harpercollins.com",
                "NIV Reference & Journaling Sets", 85, 45500m, "Prepaid",
                "Shipped", 7, 1, "#TR-9938", "Quezon City Hub"),

            MakePo(85, "Baker Publishing Group", "dist@bakerpublishinggroup.com",
                "Commentary Series & Academic Texts", 40, 24200m, "Net 60",
                "Confirmed", 8, 9, "#TR-9920", "Grand Rapids Depot"),

            MakePo(84, "InterVarsity Press", "ivporders@ivpress.com",
                "Knowing God (50th Anniv.)", 60, 31800m, "Net 30",
                "Received", 12, -4, "#TR-9905", "Manila Central Hub"),

            MakePo(83, "Christian Art Media", "distribution@christianart.co.za",
                "Gift Bibles", 200, 112000m, "Net 45",
                "Received", 15, -9, "#TR-9889", "Manila Central Hub"),

            MakePo(82, "Review & Herald", "orders@reviewandherald.com",
                "Steps to Christ", 30, 3600m, "Prepaid",
                "Received", 20, -14, "#TR-9871", "Manila Central Hub")
        };

        public PurchaseOrdersForm()
        {
            Text = "GospelLink - Purchase Orders";
            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            Dock = DockStyle.Fill;
            Font = F(9);

            Build();

            VisibleChanged += (_, _) =>
            {
                if (Visible && _dirty)
                    RefreshIfDirty();
            };
        }

        void RefreshIfDirty()
        {
            if (!_dirty || IsDisposed)
                return;

            Point pos = _content != null
                ? _content.AutoScrollPosition
                : Point.Empty;

            Build();

            if (_content != null)
                _content.AutoScrollPosition = new Point(-pos.X, -pos.Y);
        }

        void Build()
        {
            SuspendLayout();

            _dirty = false;
            BackColor = Background;

            if (_content != null)
            {
                Controls.Remove(_content);
                _content.Dispose();
            }

            _bold = F(9, FontStyle.Bold);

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
                
                BuildFilters(),
                BuildTable(),
                BuildBottom()
            };

            for (int i = sections.Length - 1; i >= 0; i--)
                _content.Controls.Add(sections[i]);

            Controls.Add(_content);

            FillGrid();

            ResumeLayout(true);
        }

        // ---------- helpers ----------
        static Label Lbl(
            string text,
            float size,
            Color color,
            FontStyle style = FontStyle.Regular,
            int x = 0,
            int y = 0,
            Control parent = null)
        {
            var label = new Label
            {
                Text = text,
                UseMnemonic = false,
                AutoSize = true,
                Font = F(size, style),
                ForeColor = color,
                BackColor = Color.Transparent,
                Location = new Point(x, y)
            };

            parent?.Controls.Add(label);

            return label;
        }

        static Label Ellipsis(
            string text,
            float size,
            Color color,
            FontStyle style,
            int x,
            int y,
            Control parent)
        {
            var label = new Label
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

            parent.Controls.Add(label);

            return label;
        }

        static Button Btn(string text, bool primary, int width, int height = 38)
        {
            var button = new Button
            {
                Text = text,
                UseMnemonic = false,
                Size = new Size(width, height),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = F(9, FontStyle.Bold),
                BackColor = primary ? Indigo : CardColor,
                ForeColor = primary ? Color.White : TextColor
            };

            button.FlatAppearance.BorderColor = primary ? Indigo : BorderColor;

            return button;
        }

        static Panel Wrap(Control inner, int height)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Top,
                Height = height,
                Padding = new Padding(0, 8, 0, 8),
                BackColor = Color.Transparent
            };

            inner.Dock = DockStyle.Fill;
            panel.Controls.Add(inner);

            return panel;
        }

        static ComboBox Combo(int width, params string[] items)
        {
            var combo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = width,
                FlatStyle = FlatStyle.Flat,
                Font = F(9),
                BackColor = CardColor,
                ForeColor = TextColor
            };

            combo.Items.AddRange(items);
            combo.SelectedIndex = 0;

            return combo;
        }

        static string Money(decimal value)
        {
            return "₱" + value.ToString("N0");
        }

        static void Soon(string what)
        {
            MessageBox.Show(
                what + " will be connected in the next development phase.",
                "GospelLink Purchase Orders",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ---------- progress bar ----------
        static void AddBar(Control parent, double ratio, Color color, int y, int margin)
        {
            ratio = Math.Max(0, Math.Min(1, ratio));

            var track = new Panel
            {
                Height = 6,
                BackColor = BorderColor,
                Location = new Point(margin, y)
            };

            var fill = new Panel
            {
                Height = 6,
                BackColor = color,
                Dock = DockStyle.Left
            };

            track.Controls.Add(fill);
            parent.Controls.Add(track);

            void ResizeBar()
            {
                track.Width = Math.Max(20, parent.Width - margin * 2);
                fill.Width = (int)(track.Width * ratio);
            }

            parent.Resize += (_, _) => ResizeBar();

            ResizeBar();
        }

        // ---------- title row ----------
        Control BuildTitleRow()
        {
            var row = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                BackColor = Color.Transparent
            };

            var crumb = Lbl(
                "PROCUREMENT OPERATIONS",
                7.5f,
                Indigo,
                FontStyle.Bold,
                0,
                6,
                row
            );

            Lbl(
                "•  Q4 Fulfillment Manifest",
                7.5f,
                Muted,
                FontStyle.Regular,
                crumb.PreferredWidth + 8,
                6,
                row
            );

            Lbl(
                "Purchase Orders ",
                20,
                TextColor,
                FontStyle.Bold,
                0,
                28,
                row
            );

            Lbl(
                "Manage publisher orders, restocking manifests, vendor invoices, and\ninbound shipments.",
                9,
                Muted,
                FontStyle.Regular,
                0,
                104,
                row
            );

            var create = Btn("+  Create Purchase Order", false, 210, 38);

            create.Click += (_, _) => Soon("Creating purchase orders");

            // Add button to the panel
            row.Controls.Add(create);

            // Position button on the right
            row.Resize += (_, _) =>
            {
                create.Location = new Point(
                    row.Width - create.Width - 20,
                    24
                );
            };

            // Set initial position
            create.Location = new Point(
                row.Width - create.Width - 20,
                24
            );

            return row;
        }
        // ---------- KPI cards ----------
        Control BuildKpis()
        {
            List<Po> all = Pos;

            List<Po> active = all
                .Where(p => p.Status != "Received")
                .ToList();

            int shipped = all.Count(p => p.Status == "Shipped");

            int arriving = all.Count(p =>
                p.Status == "Shipped" &&
                (p.Expected.Date - DateTime.Today).Days <= 7);

            int awaiting = all.Count(p => p.Status == "Pending Approval");

            decimal spend = all
                .Where(p => (DateTime.Today - p.Created.Date).TotalDays <= 30)
                .Sum(p => p.TotalCost);

            var table = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 4; i++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            void Card(int col, string caption, string glyph, string value, string note)
            {
                var card = new PurchaseOrderCard
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(
                        col == 0 ? 0 : 8,
                        0,
                        col == 3 ? 0 : 8,
                        0)
                };

                Lbl(caption, 8, Muted, FontStyle.Regular, 22, 24, card);

                var icon = new PurchaseOrderCard
                {
                    Size = new Size(34, 34),
                    Fill = IndigoSoft,
                    Stroke = Color.Transparent,
                    Radius = 8
                };

                Lbl(glyph, 11, Indigo, FontStyle.Bold, 8, 6, icon);

                card.Controls.Add(icon);

                card.Resize += (_, _) =>
                {
                    icon.Location = new Point(
                        card.Width - icon.Width - 18,
                        16);
                };

                Lbl(value, 22, TextColor, FontStyle.Bold, 20, 56, card);
                Lbl(note, 8.5f, Muted, FontStyle.Regular, 22, 110, card);

                table.Controls.Add(card, col, 0);
            }

            Card(
                0,
                "Active Orders",
                "▤",
                active.Count + " POs",
                "↻  in progress  •  across " +
                active.Select(p => p.Supplier).Distinct().Count() +
                " publishers");

            Card(
                1,
                "Pending Delivery",
                "⛟",
                shipped + (shipped == 1 ? " Shipment" : " Shipments"),
                "◷  " + arriving + " arriving this week");

            Card(
                2,
                "Awaiting Approval",
                "✓",
                awaiting + (awaiting == 1 ? " Order" : " Orders"),
                "!  Review  •  over " + Money(ApprovalThreshold) + " threshold");

            Card(
                3,
                "Total Monthly Spend",
                "₱",
                Money(spend),
                "last 30 days  •  publisher restock");

            return Wrap(table, 168);
        }

        // ---------- inbound pipeline ----------
        

        // ---------- filters ----------
        Control BuildFilters()
        {
            var card = new PurchaseOrderCard();

            var suppliers = new List<string> { AllSuppliers };

            suppliers.AddRange(
                Pos.Select(p => p.Supplier)
                    .Distinct()
                    .OrderBy(s => s));

            if (!suppliers.Contains(_supplier))
                _supplier = AllSuppliers;

            var cmbSupplier = Combo(260, suppliers.ToArray());

            var cmbStatus = Combo(
                150,
                "All Statuses",
                "Pending Approval",
                "Confirmed",
                "Shipped",
                "Received");

            var cmbRange = Combo(
                150,
                "All time",
                "Last 30 days",
                "Last 90 days");

            cmbSupplier.Location = new Point(16, 21);
            cmbStatus.Location = new Point(cmbSupplier.Right + 12, 21);
            cmbRange.Location = new Point(cmbStatus.Right + 12, 21);

            cmbSupplier.SelectedItem = _supplier;
            cmbStatus.SelectedItem = _status;
            cmbRange.SelectedItem = _range;

            cmbSupplier.SelectedIndexChanged += (_, _) =>
            {
                _supplier = cmbSupplier.SelectedItem.ToString();
                _page = 1;
                FillGrid();
            };

            cmbStatus.SelectedIndexChanged += (_, _) =>
            {
                _status = cmbStatus.SelectedItem.ToString();
                _page = 1;
                FillGrid();
            };

            cmbRange.SelectedIndexChanged += (_, _) =>
            {
                _range = cmbRange.SelectedItem.ToString();
                _page = 1;
                FillGrid();
            };

            var reset = Btn("↻  Reset", false, 90, 32);

            reset.Location = new Point(cmbRange.Right + 12, 18);

            reset.Click += (_, _) =>
            {
                cmbSupplier.SelectedIndex = 0;
                cmbStatus.SelectedIndex = 0;
                cmbRange.SelectedIndex = 0;
            };

            _filterCount = Lbl(
                "",
                8,
                Muted,
                FontStyle.Regular,
                0,
                27,
                card);

            card.Controls.AddRange(new Control[]
            {
                cmbSupplier,
                cmbStatus,
                cmbRange,
                reset
            });

            card.Resize += (_, _) =>
            {
                _filterCount.Left = card.Width - _filterCount.Width - 20;
            };

            return Wrap(card, 92);
        }

        IEnumerable<Po> Filtered()
        {
            IEnumerable<Po> query = Pos;

            if (_supplier != AllSuppliers)
                query = query.Where(p => p.Supplier == _supplier);

            if (_status != "All Statuses")
                query = query.Where(p => p.Status == _status);

            if (_range == "Last 30 days")
            {
                query = query.Where(
                    p => (DateTime.Today - p.Created.Date).TotalDays <= 30);
            }
            else if (_range == "Last 90 days")
            {
                query = query.Where(
                    p => (DateTime.Today - p.Created.Date).TotalDays <= 90);
            }

            return query;
        }

        // ---------- purchase order table ----------
        Control BuildTable()
        {
            var card = new PurchaseOrderCard
            {
                Padding = new Padding(1)
            };

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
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
                Font = F(9)
            };

            _grid.RowTemplate.Height = 56;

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

            foreach (var column in new[]
            {
                ("PO NUMBER", 12),
                ("SUPPLIER NAME", 22),
                ("DATE CREATED", 11),
                ("EXPECTED DELIVERY", 14),
                ("TOTAL UNITS", 8),
                ("TOTAL COST", 11),
                ("TERMS", 8),
                ("STATUS", 12)
            })
            {
                _grid.Columns.Add(
                    new DataGridViewTextBoxColumn
                    {
                        HeaderText = column.Item1,
                        FillWeight = column.Item2,
                        SortMode = DataGridViewColumnSortMode.NotSortable
                    });
            }

            _grid.Columns.Add(
                new DataGridViewButtonColumn
                {
                    HeaderText = "ACTION",
                    FillWeight = 13,
                    FlatStyle = FlatStyle.Flat,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });

            _grid.Columns[5].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            _grid.Columns[5].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            _grid.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= _rows.Count)
                    return;

                Po po = _rows[e.RowIndex];

                switch (e.ColumnIndex)
                {
                    case 0:
                        e.CellStyle.ForeColor = Indigo;
                        e.CellStyle.Font = _bold;
                        break;

                    case 3:
                        if (po.IsLate)
                            e.CellStyle.ForeColor = Amber;
                        break;

                    case 5:
                        e.CellStyle.Font = _bold;
                        break;

                    case 7:
                        {
                            Color fore = Indigo;
                            Color back = IndigoSoft;

                            if (po.Status == "Pending Approval")
                            {
                                fore = Amber;
                                back = AmberBackground;
                            }
                            else if (po.Status == "Received")
                            {
                                fore = Green;
                                back = GreenBackground;
                            }

                            e.CellStyle.ForeColor = fore;
                            e.CellStyle.BackColor = back;
                            e.CellStyle.SelectionForeColor = fore;
                            e.CellStyle.SelectionBackColor = back;
                            e.CellStyle.Font = _bold;

                            break;
                        }

                    case 8:
                        {
                            bool done = po.Status == "Received";

                            Color fore = done ? Muted : Indigo;
                            Color back = done ? HeaderBackground : IndigoSoft;

                            e.CellStyle.ForeColor = fore;
                            e.CellStyle.BackColor = back;
                            e.CellStyle.SelectionForeColor = fore;
                            e.CellStyle.SelectionBackColor = back;

                            break;
                        }
                }
            };

            _grid.CellContentClick += (_, e) =>
            {
                if (e.RowIndex >= 0 &&
                    e.RowIndex < _rows.Count &&
                    e.ColumnIndex == 8 &&
                    _rows[e.RowIndex].Status != "Received")
                {
                    Soon("This action");
                }
            };

            _foot = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 66,
                BackColor = CardColor
            };

            _showing = Lbl(
                "",
                8.5f,
                Muted,
                FontStyle.Regular,
                24,
                24,
                _foot);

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
                    _foot.Width - _pager.PreferredSize.Width - 24,
                    16);
            };

            card.Controls.Add(_grid);
            card.Controls.Add(_foot);

            return Wrap(card, 420);
        }

        static string ActionText(Po po)
        {
            switch (po.Status)
            {
                case "Pending Approval":
                    return "Approve";

                case "Confirmed":
                    return "Mark Shipped";

                case "Shipped":
                    return "Receive Stock";

                default:
                    return "✓  Done";
            }
        }

        void FillGrid()
        {
            if (_grid == null || _showing == null)
                return;

            List<Po> filtered = Filtered().ToList();

            int pages = Math.Max(
                1,
                (int)Math.Ceiling(filtered.Count / (double)PageSize));

            _page = Math.Max(1, Math.Min(_page, pages));

            _rows = filtered
                .Skip((_page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            _grid.Rows.Clear();

            foreach (Po po in _rows)
            {
                _grid.Rows.Add(
                    po.Number + "\nManifest " + po.Manifest,
                    po.Supplier + "\n" + po.SupplierEmail,
                    po.Created.ToString("MMM dd, yyyy"),
                    po.Expected.ToString("MMM dd, yyyy") + "\n" + po.ExpectedNote,
                    po.Units + " units",
                    Money(po.TotalCost),
                    po.Terms,
                    po.Status,
                    ActionText(po));
            }

            _grid.ClearSelection();

            int first = filtered.Count == 0
                ? 0
                : (_page - 1) * PageSize + 1;

            int last = (_page - 1) * PageSize + _rows.Count;

            _showing.Text =
                "Showing " + first + " to " + last +
                " of " + filtered.Count + " purchase orders";

            if (_filterCount != null)
            {
                _filterCount.Text =
                    "Showing " + filtered.Count +
                    " of " + Pos.Count + " purchase orders";

                if (_filterCount.Parent != null)
                {
                    _filterCount.Left =
                        _filterCount.Parent.Width - _filterCount.Width - 20;
                }
            }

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

            void Add(
                string text,
                bool active,
                int width,
                bool enabled,
                int target)
            {
                var button = Btn(text, active, width, 32);

                button.Margin = new Padding(0, 0, 6, 0);

                if (!active)
                    button.ForeColor = enabled ? TextColor : Muted;

                button.Enabled = enabled;

                button.Click += (_, _) =>
                {
                    BeginInvoke(new Action(() =>
                    {
                        _page = target;
                        FillGrid();
                    }));
                };

                _pager.Controls.Add(button);
            }

            Add("‹ Previous", false, 96, _page > 1, _page - 1);

            var nums = new SortedSet<int>(
                new[] { 1, _page - 1, _page, _page + 1, pages }
                    .Where(n => n >= 1 && n <= pages));

            int previous = 0;

            foreach (int number in nums)
            {
                if (number - previous > 1)
                {
                    _pager.Controls.Add(
                        new Label
                        {
                            Text = "…",
                            AutoSize = true,
                            ForeColor = Muted,
                            BackColor = Color.Transparent,
                            Margin = new Padding(4, 8, 10, 0)
                        });
                }

                Add(
                    number.ToString(),
                    number == _page,
                    34,
                    true,
                    number);

                previous = number;
            }

            Add("Next ›", false, 80, _page < pages, _page + 1);

            _pager.ResumeLayout(true);

            if (_foot != null)
            {
                _pager.Location = new Point(
                    _foot.Width - _pager.PreferredSize.Width - 24,
                    16);
            }
        }

        // ---------- dock log and vendor health ----------
        Control BuildBottom()
        {
            var table = new TableLayoutPanel
            {
                ColumnCount = 2,
                BackColor = Color.Transparent
            };

            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));


            return Wrap(table, 290);
        }

        

            

            

        

    // ---------- standalone rounded card ----------
    public class PurchaseOrderCard : Panel
    {
        public Color Fill { get; set; } = Color.White;
        public Color Stroke { get; set; } = Color.FromArgb(225, 228, 238);
        public int Radius { get; set; } = 12;

        public PurchaseOrderCard()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            ResizeRedraw = true;
        }

        private static GraphicsPath Round(Rectangle bounds, int radius)
        {
            int diameter = Math.Max(1, radius * 2);

            var path = new GraphicsPath();

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(
                bounds.Right - diameter,
                bounds.Y,
                diameter,
                diameter,
                270,
                90);

            path.AddArc(
                bounds.Right - diameter,
                bounds.Bottom - diameter,
                diameter,
                diameter,
                0,
                90);

            path.AddArc(
                bounds.X,
                bounds.Bottom - diameter,
                diameter,
                diameter,
                90,
                90);

            path.CloseFigure();

            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(
                0,
                0,
                Math.Max(1, Width - 1),
                Math.Max(1, Height - 1));

            using (GraphicsPath path = Round(bounds, Radius))
            using (SolidBrush brush = new SolidBrush(Fill))
            using (Pen pen = new Pen(Stroke))
            {
                e.Graphics.FillPath(brush, path);

                if (Stroke != Color.Transparent)
                    e.Graphics.DrawPath(pen, path);
            }
        }
    }

    // ---------- standalone rounded status chip ----------
    public class PurchaseOrderChip : Label
    {
        private readonly Color _fill;
        private readonly Color _text;

        public PurchaseOrderChip(
            string caption,
            Color fill,
            Color text,
            int height = 22)
        {
            Text = caption;
            _fill = fill;
            _text = text;

            AutoSize = true;
            Font = new Font("Segoe UI", 8, FontStyle.Bold);
            ForeColor = text;
            BackColor = Color.Transparent;
            TextAlign = ContentAlignment.MiddleCenter;
            Padding = new Padding(9, 3, 9, 3);
            Height = height;

            DoubleBuffered = true;
        }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle bounds = new Rectangle(
                    0,
                    0,
                    Math.Max(1, Width - 1),
                    Math.Max(1, Height - 1));

                int radius = Math.Max(1, Height / 2);
                int diameter = radius * 2;

                using (GraphicsPath path = new GraphicsPath())
                using (SolidBrush brush = new SolidBrush(_fill))
                {
                    path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
                    path.AddArc(
                        bounds.Right - diameter,
                        bounds.Y,
                        diameter,
                        diameter,
                        270,
                        90);

                    path.AddArc(
                        bounds.Right - diameter,
                        bounds.Bottom - diameter,
                        diameter,
                        diameter,
                        0,
                        90);

                    path.AddArc(
                        bounds.X,
                        bounds.Bottom - diameter,
                        diameter,
                        diameter,
                        90,
                        90);

                    path.CloseFigure();

                    e.Graphics.FillPath(brush, path);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    Text,
                    Font,
                    bounds,
                    _text,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding);
            }
        }
    }
}
