
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GospelLink
{
    public partial class SalesForm : Form
    {
        private Panel _content;
        private bool _dirty;
        private DataGridView _grid;
        private Label _showing;
        private FlowLayoutPanel _pager;
        private Panel _foot;

        private int _page = 1;

        private const int PageSize = 5;
        private const decimal OpeningBalance = 5000m;
        private const decimal MinistryDiscountRate = 0.10m;

        private List<Sale> _rows = new List<Sale>();
        private Font _bold;

        // ---------- Fixed light theme colors ----------

        private static readonly Color Navy = Color.FromArgb(24, 25, 52);
        private static readonly Color Indigo = Color.FromArgb(82, 65, 235);
        private static readonly Color IndigoSoft = Color.FromArgb(238, 240, 255);

        private static readonly Color Background = Color.FromArgb(246, 247, 251);
        private static readonly Color CardColor = Color.White;
        private static readonly Color HeaderBackground = Color.FromArgb(249, 250, 253);

        private static readonly Color TextColor = Color.FromArgb(35, 38, 55);
        private static readonly Color Muted = Color.FromArgb(120, 125, 145);
        private static readonly Color Border = Color.FromArgb(225, 228, 238);

        private static readonly Color Green = Color.FromArgb(16, 145, 105);
        private static readonly Color GreenBackground = Color.FromArgb(230, 248, 241);

        private static readonly Color Amber = Color.FromArgb(205, 104, 0);
        private static readonly Color AmberBackground = Color.FromArgb(255, 247, 230);

        private static Font F(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", size, style);
        }

        // ---------- Sales data ----------

        private class Book
        {
            public string Sku = "";
            public string Title = "";
            public decimal Price;
            public int Stock;
        }

        private class Sale
        {
            public string Id = "";
            public string Customer = "";
            public string Channel = "";
            public string Sku = "";
            public string ProductTitle = "";
            public string Payment = "";
            public string Status = "";

            public DateTime Date;
            public int Quantity;

            public decimal Total;
            public decimal Discount;

            public string ItemsText
            {
                get
                {
                    return Quantity +
                        (Quantity == 1 ? " item" : " items") +
                        " (" + ProductTitle + ")";
                }
            }

            public string TimeText
            {
                get
                {
                    string time = Date.ToString("hh:mm tt");

                    if (Date.Date == DateTime.Today)
                        return "Today, " + time;

                    if (Date.Date == DateTime.Today.AddDays(-1))
                        return "Yesterday, " + time;

                    return Date.ToString("MMM dd") + ", " + time;
                }
            }
        }

        private static readonly List<Book> Books = new List<Book>
        {
            new Book
            {
                Sku = "BK-001",
                Title = "Holy Bible (ESV Classic Edition)",
                Price = 850,
                Stock = 500
            },
            new Book
            {
                Sku = "BK-002",
                Title = "The Purpose Driven Life",
                Price = 450,
                Stock = 300
            },
            new Book
            {
                Sku = "BK-003",
                Title = "Steps to Christ",
                Price = 180,
                Stock = 150
            },
            new Book
            {
                Sku = "BK-004",
                Title = "Mere Christianity",
                Price = 395,
                Stock = 12
            },
            new Book
            {
                Sku = "BK-005",
                Title = "Knowing God",
                Price = 520,
                Stock = 4
            },
            new Book
            {
                Sku = "BK-006",
                Title = "The Cost of Discipleship",
                Price = 580,
                Stock = 0
            }
        };

        private static readonly List<Sale> Sales = SeedSales();

        private static List<Sale> SeedSales()
        {
            DateTime d = DateTime.Today;

            return new List<Sale>
            {
                NewSale(
                    "ORD-8492",
                    d.AddHours(11).AddMinutes(42),
                    "Pastor Marcus Bell (Grace Chapel)",
                    "Counter",
                    "BK-001",
                    4,
                    "Cash"
                ),

                NewSale(
                    "ORD-8491",
                    d.AddHours(11).AddMinutes(15),
                    "Maria Santos",
                    "Webstore",
                    "BK-002",
                    2,
                    "GCash"
                ),

                NewSale(
                    "ORD-8490",
                    d.AddHours(10).AddMinutes(30),
                    "Dr. Julian Thorne",
                    "Counter",
                    "BK-005",
                    1,
                    "Credit Card"
                ),

                NewSale(
                    "ORD-8489",
                    d.AddHours(9).AddMinutes(15),
                    "Faith Academy Library",
                    "Church Bulk",
                    "BK-001",
                    12,
                    "Invoice Net 30"
                ),

                NewSale(
                    "ORD-8488",
                    d.AddDays(-1).AddHours(16).AddMinutes(50),
                    "David Kim",
                    "Counter",
                    "BK-003",
                    1,
                    "Cash"
                )
            };
        }

        private static Sale NewSale(
            string id,
            DateTime date,
            string customer,
            string channel,
            string sku,
            int quantity,
            string payment)
        {
            Book book = Books.First(x => x.Sku == sku);

            decimal gross = book.Price * quantity;

            decimal discount = channel == "Church Bulk"
                ? Math.Round(gross * MinistryDiscountRate, 2)
                : 0m;

            return new Sale
            {
                Id = id,
                Date = date,
                Customer = customer,
                Channel = channel,
                Sku = book.Sku,
                ProductTitle = book.Title,
                Quantity = quantity,
                Payment = payment,
                Total = gross - discount,
                Discount = discount,
                Status = payment == "Invoice Net 30" ? "Pending" : "Paid"
            };
        }

        private static IEnumerable<Sale> TodayOrders()
        {
            return Sales.Where(o => o.Date.Date == DateTime.Today);
        }

        private static decimal CashInTill
        {
            get
            {
                return OpeningBalance +
                    TodayOrders()
                        .Where(o => o.Payment == "Cash")
                        .Sum(o => o.Total);
            }
        }

        private static string NextOrderId()
        {
            int max = 8000;

            foreach (Sale sale in Sales)
            {
                int number;

                if (sale.Id.StartsWith("ORD-") &&
                    int.TryParse(sale.Id.Substring(4), out number) &&
                    number > max)
                {
                    max = number;
                }
            }

            return "ORD-" + (max + 1);
        }

        // ---------- Record sale ----------

        private string RecordSale(
            string customer,
            string channel,
            Book book,
            int quantity,
            string payment)
        {
            if (book == null)
                return "Please choose a book.";

            if (quantity <= 0)
                return "Quantity must be at least 1.";

            if (book.Stock < quantity)
            {
                return "Only " + book.Stock +
                    " copies of \"" + book.Title + "\" are available.";
            }

            book.Stock -= quantity;

            Sales.Insert(
                0,
                NewSale(
                    NextOrderId(),
                    DateTime.Now,
                    customer,
                    channel,
                    book.Sku,
                    quantity,
                    payment
                )
            );

            _dirty = true;

            if (IsHandleCreated)
                BeginInvoke(new Action(RefreshIfDirty));

            return null;
        }

        // ---------- Constructor ----------

        public SalesForm()
        {
            Text = "GospelLink - Sales";

            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            Dock = DockStyle.Fill;

            Font = F(9);
            BackColor = Background;

            Build();

            VisibleChanged += (_, _) =>
            {
                if (Visible && _dirty)
                    RefreshIfDirty();
            };
        }

        private void RefreshIfDirty()
        {
            if (!_dirty || IsDisposed)
                return;

            Point position = _content != null
                ? _content.AutoScrollPosition
                : Point.Empty;

            Build();

            _content.AutoScrollPosition =
                new Point(-position.X, -position.Y);
        }

        // ---------- Build page ----------

        private void Build()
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
                BuildMiddle(),
                BuildTransactions()
            };

            for (int i = sections.Length - 1; i >= 0; i--)
                _content.Controls.Add(sections[i]);

            Controls.Add(_content);


            ResumeLayout(true);
        }

        // ---------- Helpers ----------

        private static Label Lbl(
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

        private static Button Btn(
            string text,
            bool primary,
            int width,
            int height = 38)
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

            button.FlatAppearance.BorderColor =
                primary ? Indigo : Border;

            return button;
        }

        private static Panel Wrap(Control inner, int height)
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

        private static ComboBox Combo(int width, params string[] items)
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

        private static void Soon(string what)
        {
            MessageBox.Show(
                what + " will be connected in the next development phase.",
                "GospelLink Sales",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // ---------- Title row ----------

        private Control BuildTitleRow()
        {
            var row = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.Transparent
            };

            Lbl(
                "Sales & Point of Sale (POS)",
                20,
                TextColor,
                FontStyle.Bold,
                0,
                14,
                row
            );

            Lbl(
                "Monitor transactions, cashier register sessions, ministry orders, and\ndaily revenue.",
                9,
                Muted,
                FontStyle.Regular,
                0,
                58,
                row
            );

            var download = Btn("Download Sales Report", false, 190, 36);

            download.Location = new Point(1450, 20);

            download.Click += (_, _) => ExportCsv();

            row.Controls.Add(download);

            return row;
        }


        // ---------- KPI cards ----------

        private Control BuildKpis()
        {
            List<Sale> today = TodayOrders().ToList();

            decimal revenue = today.Sum(o => o.Total);
            int count = today.Count;

            decimal average = count == 0
                ? 0m
                : revenue / count;

            decimal discount = today.Sum(o => o.Discount);

            int pending = today.Count(o => o.Status == "Pending");

            var table = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 4; i++)
                table.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25)
                );

            table.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100)
            );

            void Card(
                int column,
                string caption,
                string glyph,
                string value,
                string note)
            {
                var card = new SalesCard
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(
                        column == 0 ? 0 : 8,
                        0,
                        column == 3 ? 0 : 8,
                        0
                    )
                };

                Lbl(
                    caption,
                    7.5f,
                    Muted,
                    FontStyle.Bold,
                    22,
                    24,
                    card
                );

                var icon = new SalesCard
                {
                    Size = new Size(36, 36),
                    Fill = IndigoSoft,
                    Stroke = Color.Transparent,
                    Radius = 8
                };

                Lbl(
                    glyph,
                    11,
                    Indigo,
                    FontStyle.Bold,
                    9,
                    7,
                    icon
                );

                card.Controls.Add(icon);

                card.Resize += (_, _) =>
                {
                    icon.Location = new Point(
                        card.Width - icon.Width - 18,
                        16
                    );
                };

                Lbl(
                    value,
                    24,
                    TextColor,
                    FontStyle.Bold,
                    20,
                    52,
                    card
                );

                Lbl(
                    note,
                    8.5f,
                    Muted,
                    FontStyle.Regular,
                    22,
                    108,
                    card
                );

                table.Controls.Add(card, column, 0);
            }

            Card(
                0,
                "TODAY'S REVENUE",
                "₱",
                "₱" + revenue.ToString("N0"),
                "across " + count +
                (count == 1 ? " invoice" : " invoices") +
                " today"
            );

            Card(
                1,
                "TOTAL INVOICES",
                "▤",
                count.ToString("N0"),
                "◷  " + pending + " pending payment"
            );

            Card(
                2,
                "AVG. ORDER VALUE",
                "∿",
                "₱" + average.ToString("N2"),
                "per invoice today"
            );

            Card(
                3,
                "MINISTRY DISCOUNT",
                "♥",
                "₱" + discount.ToString("N0"),
                "Pastoral & Church volume grants"
            );

            return Wrap(table, 168);
        }

        // ---------- Chart and register station ----------

        private Control BuildMiddle()
        {
            var table = new TableLayoutPanel
            {
                ColumnCount = 2,
                BackColor = Color.Transparent
            };

            table.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 66)
            );

            table.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 34)
            );

            table.Controls.Add(BuildPerformance(), 0, 0);

            return Wrap(table, 540);
        }

        private Control BuildPerformance()
        {
            var card = new SalesCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 8, 8, 8)
            };

            Lbl(
                "Channel Performance & Hourly Volume",
                12.5f,
                TextColor,
                FontStyle.Bold,
                24,
                22,
                card
            );

            Lbl(
                "Breakdown between Physical Counter, Church Bulk Ministry,\nand Online Webstore",
                8.5f,
                Muted,
                FontStyle.Regular,
                24,
                52,
                card
            );

            var legend = new Panel
            {
                Height = 24,
                BackColor = Color.Transparent
            };

            int legendX = 0;

            foreach (var item in new[]
            {
                ("Counter POS", SalesChart.CounterColor),
                ("Church Bulk", SalesChart.BulkColor),
                ("Webstore", SalesChart.WebColor)
            })
            {
                Lbl(
                    "●",
                    9,
                    item.Item2,
                    FontStyle.Regular,
                    legendX,
                    2,
                    legend
                );

                var label = Lbl(
                    item.Item1,
                    8.5f,
                    TextColor,
                    FontStyle.Regular,
                    legendX + 16,
                    3,
                    legend
                );

                legendX += label.PreferredWidth + 36;
            }

            legend.Width = legendX;
            card.Controls.Add(legend);

            var chart = new SalesChart();
            card.Controls.Add(chart);

            List<Sale> today = TodayOrders().ToList();

            decimal total = today.Sum(o => o.Total);

            var stats = new[]
            {
                (
                    "Counter POS Share",
                    today.Where(o => o.Channel == "Counter").Sum(o => o.Total)
                ),
                (
                    "Bulk / Seminaries",
                    today.Where(o => o.Channel == "Church Bulk").Sum(o => o.Total)
                ),
                (
                    "Direct Webstore",
                    today.Where(o => o.Channel == "Webstore").Sum(o => o.Total)
                )
            };

            var captions = new Label[3];
            var amounts = new Label[3];
            var percentages = new Label[3];

            for (int i = 0; i < 3; i++)
            {
                string percentage = total == 0
                    ? "(0%)"
                    : "(" +
                      Math.Round(
                          stats[i].Item2 / total * 100,
                          0
                      ) +
                      "%)";

                captions[i] = Lbl(
                    stats[i].Item1,
                    8.5f,
                    Muted,
                    FontStyle.Regular,
                    0,
                    0,
                    card
                );

                amounts[i] = Lbl(
                    "₱" + stats[i].Item2.ToString("N0"),
                    13,
                    TextColor,
                    FontStyle.Bold,
                    0,
                    0,
                    card
                );

                percentages[i] = Lbl(
                    percentage,
                    8,
                    Green,
                    FontStyle.Bold,
                    0,
                    0,
                    card
                );
            }

            card.Resize += (_, _) =>
            {
                legend.Location = new Point(
                    card.Width - legend.Width - 24,
                    24
                );

                chart.SetBounds(
                    24,
                    104,
                    Math.Max(50, card.Width - 48),
                    Math.Max(50, card.Height - 104 - 96)
                );

                int columnWidth = chart.Width / 3;

                for (int i = 0; i < 3; i++)
                {
                    int x = 24 + i * columnWidth;

                    captions[i].Location = new Point(
                        x,
                        card.Height - 76
                    );

                    amounts[i].Location = new Point(
                        x,
                        card.Height - 56
                    );

                    percentages[i].Location = new Point(
                        x + amounts[i].PreferredWidth + 6,
                        card.Height - 50
                    );
                }
            };

            return card;
        }

       

        // ---------- Recent transactions ----------

        private Control BuildTransactions()
        {
            var card = new SalesCard
            {
                Padding = new Padding(1)
            };

            var head = new Panel
            {
                Dock = DockStyle.Top,
                Height = 84,
                BackColor = Color.Transparent
            };

            Lbl(
                "Recent Sales Transactions",
                12.5f,
                TextColor,
                FontStyle.Bold,
                24,
                18,
                head
            );

            Lbl(
                "Real-time ledger of store receipts, church ministry invoices, and digital orders",
                8.5f,
                Muted,
                FontStyle.Regular,
                24,
                48,
                head
            );





            var filter = Btn("Filter", false, 90, 32);

            filter.Click += (_, _) => Soon("Advanced filters");

            head.Controls.Add(filter);

            head.Resize += (_, _) =>
            {
                filter.Location = new Point(
                    head.Width - filter.Width - 24,
                    22
                );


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
                GridColor = Border,

                EnableHeadersVisualStyles = false,

                ColumnHeadersHeight = 44,
                ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing,

                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = F(9)
            };

            _grid.RowTemplate.Height = 52;

            _grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBackground;
            _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderBackground;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            _grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            _grid.ColumnHeadersDefaultCellStyle.Font = F(7.5f, FontStyle.Bold);

            _grid.DefaultCellStyle.BackColor = CardColor;
            _grid.DefaultCellStyle.ForeColor = TextColor;
            _grid.DefaultCellStyle.SelectionBackColor = IndigoSoft;
            _grid.DefaultCellStyle.SelectionForeColor = TextColor;

            foreach (var column in new[]
            {
                ("ORDER ID", 11),
                ("CUSTOMER / PARISH MEMBER", 23),
                ("ITEMS PURCHASED", 22),
                ("PAYMENT METHOD", 12),
                ("TOTAL AMOUNT", 12),
                ("STATUS", 10)
            })
            {
                _grid.Columns.Add(
                    new DataGridViewTextBoxColumn
                    {
                        HeaderText = column.Item1,
                        FillWeight = column.Item2,
                        SortMode = DataGridViewColumnSortMode.NotSortable
                    }
                );
            }

            _grid.Columns[5].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            _grid.Columns[5].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            _grid.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0)
                    return;

                string status = Convert.ToString(
                    _grid.Rows[e.RowIndex].Cells[5].Value
                );

                if (status == "Pending")
                {
                    e.CellStyle.BackColor =
                        Color.FromArgb(255, 252, 240);
                }

                if (e.ColumnIndex == 0)
                {
                    e.CellStyle.ForeColor = Indigo;
                    e.CellStyle.Font = _bold;
                }
                else if (e.ColumnIndex == 3)
                {
                    e.CellStyle.ForeColor = Indigo;
                    e.CellStyle.BackColor = IndigoSoft;
                    e.CellStyle.SelectionBackColor = IndigoSoft;
                    e.CellStyle.SelectionForeColor = Indigo;
                }
                else if (e.ColumnIndex == 6)
                {
                    e.CellStyle.Font = _bold;
                }
                else if (e.ColumnIndex == 6)
                {
                    bool pending = status == "Pending";

                    e.CellStyle.ForeColor = pending ? Amber : Green;

                    e.CellStyle.BackColor =
                        pending ? AmberBackground : GreenBackground;

                    e.CellStyle.SelectionBackColor = e.CellStyle.BackColor;
                    e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                    e.CellStyle.Font = _bold;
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
                _foot
            );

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
                    16
                );
            };

            card.Controls.Add(_grid);
            card.Controls.Add(_foot);
            card.Controls.Add(head);

            return Wrap(card, 480);
        }

        // ---------- Fill transaction grid ----------



        // ---------- Pagination ----------

        private void RebuildPager(int pages)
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
                    }));
                };

                _pager.Controls.Add(button);
            }

            Add(
                "‹ Previous",
                false,
                96,
                _page > 1,
                _page - 1
            );

            var numbers = new SortedSet<int>(
                new[]
                {
                    1,
                    _page - 1,
                    _page,
                    _page + 1,
                    pages
                }
                .Where(n => n >= 1 && n <= pages)
            );

            int previous = 0;

            foreach (int number in numbers)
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
                        }
                    );
                }

                Add(
                    number.ToString(),
                    number == _page,
                    34,
                    true,
                    number
                );

                previous = number;
            }

            Add(
                "Next ›",
                false,
                80,
                _page < pages,
                _page + 1
            );

            _pager.ResumeLayout(true);

            if (_foot != null)
            {
                _pager.Location = new Point(
                    _foot.Width - _pager.PreferredSize.Width - 24,
                    16
                );
            }
        }

        // ---------- New manual sale ----------

        private void ShowNewSaleDialog()
        {
            List<Book> products = Books
                .Where(p => p.Stock > 0)
                .ToList();

            if (products.Count == 0)
            {
                MessageBox.Show(
                    "No books are currently in stock. Add stock in Inventory first.",
                    "New Manual Sale",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            using (var dialog = new Form())
            {
                dialog.Text = "New Manual Sale";
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;

                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.ShowInTaskbar = false;

                dialog.Font = F(9);
                dialog.BackColor = CardColor;
                dialog.ForeColor = TextColor;

                dialog.Controls.Add(
                    Lbl(
                        "Record a Manual Sale",
                        15,
                        TextColor,
                        FontStyle.Bold,
                        22,
                        16
                    )
                );

                int y = 62;

                void Caption(string text)
                {
                    dialog.Controls.Add(
                        Lbl(
                            text,
                            8,
                            Muted,
                            FontStyle.Bold,
                            24,
                            y
                        )
                    );
                }

                ComboBox AddCombo(string caption, string[] items)
                {
                    Caption(caption);

                    var combo = new ComboBox
                    {
                        DropDownStyle = ComboBoxStyle.DropDownList,
                        Location = new Point(24, y + 20),
                        Size = new Size(392, 27),
                        Font = F(9),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = CardColor,
                        ForeColor = TextColor
                    };

                    combo.Items.AddRange(items);
                    combo.SelectedIndex = 0;

                    dialog.Controls.Add(combo);

                    y += 58;

                    return combo;
                }

                Caption("CUSTOMER / PARISH MEMBER");

                var txtCustomer = new TextBox
                {
                    Location = new Point(24, y + 20),
                    Size = new Size(392, 27),
                    Font = F(9),
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = CardColor,
                    ForeColor = TextColor
                };

                dialog.Controls.Add(txtCustomer);

                y += 58;

                ComboBox cmbChannel = AddCombo(
                    "CHANNEL",
                    new[]
                    {
                        "Counter",
                        "Webstore",
                        "Church Bulk"
                    }
                );

                ComboBox cmbProduct = AddCombo(
                    "BOOK",
                    products.Select(p =>
                        p.Sku + "  —  " +
                        p.Title + "  (" +
                        p.Stock + " available)"
                    ).ToArray()
                );

                Caption("QUANTITY");

                var numQuantity = new NumericUpDown
                {
                    Location = new Point(24, y + 20),
                    Size = new Size(392, 27),
                    Minimum = 1,
                    Maximum = 9999,
                    Value = 1,
                    Font = F(9),
                    BackColor = CardColor,
                    ForeColor = TextColor
                };

                dialog.Controls.Add(numQuantity);

                y += 58;

                ComboBox cmbPayment = AddCombo(
                    "PAYMENT METHOD",
                    new[]
                    {
                        "Cash",
                        "GCash",
                        "Credit Card",
                        "Invoice Net 30"
                    }
                );

                var lblTotal = Lbl(
                    "",
                    11,
                    TextColor,
                    FontStyle.Bold,
                    24,
                    y
                );

                dialog.Controls.Add(lblTotal);

                y += 40;

                Action updateTotal = () =>
                {
                    Book product = products[
                        Math.Max(0, cmbProduct.SelectedIndex)
                    ];

                    decimal gross = product.Price * numQuantity.Value;

                    decimal discount =
                        cmbChannel.Text == "Church Bulk"
                            ? Math.Round(
                                gross * MinistryDiscountRate,
                                2
                            )
                            : 0m;

                    lblTotal.Text =
                        "Total:  ₱" +
                        (gross - discount).ToString("N2") +
                        (discount > 0
                            ? "   (incl. ₱" +
                              discount.ToString("N2") +
                              " ministry discount)"
                            : "");
                };

                cmbProduct.SelectedIndexChanged += (_, _) =>
                    updateTotal();

                cmbChannel.SelectedIndexChanged += (_, _) =>
                    updateTotal();

                numQuantity.ValueChanged += (_, _) =>
                    updateTotal();

                updateTotal();

                var save = Btn("Record Sale", true, 165, 38);
                save.Location = new Point(251, y);

                var cancel = Btn("Cancel", false, 90, 38);
                cancel.Location = new Point(153, y);
                cancel.DialogResult = DialogResult.Cancel;

                dialog.Controls.Add(save);
                dialog.Controls.Add(cancel);

                dialog.ClientSize = new Size(440, y + 62);

                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;

                save.Click += (_, _) =>
                {
                    string customer = txtCustomer.Text.Trim();

                    if (customer == "")
                    {
                        MessageBox.Show(
                            "Please enter the customer name.",
                            "Missing Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        txtCustomer.Focus();
                        return;
                    }

                    Book product = products[cmbProduct.SelectedIndex];

                    string error = RecordSale(
                        customer,
                        cmbChannel.Text,
                        product,
                        (int)numQuantity.Value,
                        cmbPayment.Text
                    );

                    if (error != null)
                    {
                        MessageBox.Show(
                            error,
                            "Cannot Record Sale",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }

                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };

                dialog.ShowDialog(this);
            }
        }

        // ---------- CSV export ----------

        private void ExportCsv()
        {
            using (var dialog = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",
                FileName = "GospelLink_Sales.csv",
                Title = "Download Sales Report"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    using (var writer = new StreamWriter(dialog.FileName))
                    {
                        writer.WriteLine(
                            "Order ID,Customer,Items,Payment,Discount,Total,Status"
                        );

                        foreach (Sale sale in Sales)
                        {
                            writer.WriteLine(
                                string.Join(
                                    ",",
                                    Csv(sale.Id),
                                    Csv(sale.TimeText),
                                    Csv(sale.Customer),
                                    Csv(sale.Channel),
                                    Csv(sale.ItemsText),
                                    Csv(sale.Payment),
                                    sale.Discount.ToString("0.00"),
                                    sale.Total.ToString("0.00"),
                                    Csv(sale.Status)
                                )
                            );
                        }
                    }

                    MessageBox.Show(
                        "Sales report saved.",
                        "GospelLink Sales",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to save the report: " + ex.Message,
                        "GospelLink Sales",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private static string Csv(string value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }
    }

    // =========================================================
    // SALES CARD
    // Replaces CatalogCard. No external dependencies.
    // =========================================================

    internal class SalesCard : Panel
    {
        public Color Fill { get; set; } = Color.White;

        public Color Stroke { get; set; } =
            Color.FromArgb(225, 228, 238);

        public int Radius { get; set; } = 12;

        public SalesCard()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Padding = new Padding(0);
        }

        public static GraphicsPath Round(
            Rectangle bounds,
            int radius)
        {
            var path = new GraphicsPath();

            if (bounds.Width <= 0 || bounds.Height <= 0)
                return path;

            radius = Math.Max(
                0,
                Math.Min(
                    radius,
                    Math.Min(bounds.Width, bounds.Height) / 2
                )
            );

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int diameter = radius * 2;

            path.AddArc(
                bounds.X,
                bounds.Y,
                diameter,
                diameter,
                180,
                90
            );

            path.AddArc(
                bounds.Right - diameter,
                bounds.Y,
                diameter,
                diameter,
                270,
                90
            );

            path.AddArc(
                bounds.Right - diameter,
                bounds.Bottom - diameter,
                diameter,
                diameter,
                0,
                90
            );

            path.AddArc(
                bounds.X,
                bounds.Bottom - diameter,
                diameter,
                diameter,
                90,
                90
            );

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
                Width - 1,
                Height - 1
            );

            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            using (GraphicsPath path = Round(bounds, Radius))
            using (SolidBrush brush = new SolidBrush(Fill))
            using (Pen pen = new Pen(Stroke, 1))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    // =========================================================
    // SALES CHIP
    // Replaces Chip. No external dependencies.
    // =========================================================

    internal class SalesChip : Panel
    {
        private readonly Label _label;
        private readonly Font _chipFont;

        public SalesChip(
            string text,
            Color background,
            Color foreground,
            int height = 24)
        {
            AutoSize = false;
            Height = height;

            BackColor = background;
            Cursor = Cursors.Default;

            _chipFont = F(8, FontStyle.Bold);

            Width = TextRenderer.MeasureText(
                text,
                _chipFont
            ).Width + 22;

            _label = new Label
            {
                Text = text,
                AutoSize = true,
                Font = _chipFont,
                ForeColor = foreground,
                BackColor = Color.Transparent,
                Location = new Point(11, 0),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(_label);

            Resize += (_, _) =>
            {
                _label.Location = new Point(
                    11,
                    (Height - _label.Height) / 2
                );
            };
        }

        private static Font F(
            float size,
            FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", size, style);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = SalesCard.Round(
                new Rectangle(0, 0, Width - 1, Height - 1),
                Height / 2))
            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                e.Graphics.FillPath(brush, path);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _chipFont.Dispose();

            base.Dispose(disposing);
        }
    }

    // =========================================================
    // SALES CHART
    // Fixed light theme. No Theme class dependency.
    // =========================================================

    internal class SalesChart : Control
    {
        public static Color CounterColor =>
            Color.FromArgb(82, 65, 235);

        public static Color BulkColor =>
            Color.FromArgb(14, 116, 144);

        public static Color WebColor =>
            Color.FromArgb(165, 165, 230);

        private static readonly Color GridColor =
            Color.FromArgb(225, 228, 238);

        private static readonly Color LabelColor =
            Color.FromArgb(120, 125, 145);

        private static readonly Color CardColor =
            Color.White;

        private static readonly string[] XLabels =
        {
            "08:00 AM",
            "10:00 AM",
            "12:00 PM",
            "02:00 PM",
            "04:00 PM",
            "06:00 PM (Peak)"
        };

        private static readonly float[] Counter =
        {
            0.28f,
            0.38f,
            0.55f,
            0.68f,
            0.80f,
            0.97f
        };

        private static readonly float[] Bulk =
        {
            0.20f,
            0.30f,
            0.55f,
            0.60f,
            0.22f,
            0.66f
        };

        private static readonly float[] Web =
        {
            0.12f,
            0.18f,
            0.25f,
            0.30f,
            0.35f,
            0.42f
        };

        public SalesChart()
        {
            SetStyle(
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.AllPaintingInWmPaint,
                true
            );

            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var plot = new Rectangle(
                0,
                8,
                Width - 1,
                Height - 30 - 8
            );

            if (plot.Width < 20 || plot.Height < 20)
                return;

            using (var gridPen = new Pen(GridColor))
            {
                for (int i = 0; i <= 4; i++)
                {
                    int y = plot.Top + i * plot.Height / 4;

                    g.DrawLine(
                        gridPen,
                        plot.Left,
                        y,
                        plot.Right,
                        y
                    );
                }
            }

            PointF[] Points(float[] values)
            {
                var points = new PointF[values.Length];

                for (int i = 0; i < values.Length; i++)
                {
                    points[i] = new PointF(
                        plot.Left +
                        plot.Width * i / (float)(values.Length - 1),

                        plot.Bottom - values[i] * plot.Height
                    );
                }

                return points;
            }

            PointF[] web = Points(Web);
            PointF[] bulk = Points(Bulk);
            PointF[] counter = Points(Counter);

            using (var pen = new Pen(WebColor, 2f)
            {
                DashStyle = DashStyle.Dot
            })
            {
                g.DrawCurve(pen, web, 0.4f);
            }

            using (var path = new GraphicsPath())
            {
                path.AddCurve(counter, 0.4f);

                path.AddLine(
                    counter[counter.Length - 1],
                    new PointF(plot.Right, plot.Bottom)
                );

                path.AddLine(
                    new PointF(plot.Right, plot.Bottom),
                    new PointF(plot.Left, plot.Bottom)
                );

                path.CloseFigure();

                using (var brush = new LinearGradientBrush(
                    plot,
                    Color.FromArgb(70, CounterColor),
                    Color.FromArgb(0, CounterColor),
                    90f))
                {
                    g.FillPath(brush, path);
                }
            }

            using (var pen = new Pen(BulkColor, 2.5f))
            {
                g.DrawCurve(pen, bulk, 0.4f);
            }

            using (var pen = new Pen(CounterColor, 2.5f))
            {
                g.DrawCurve(pen, counter, 0.4f);
            }

            using (var dot = new SolidBrush(CounterColor))
            using (var ring = new Pen(CardColor, 2f))
            {
                foreach (int i in new[] { 2, 4, 5 })
                {
                    g.FillEllipse(
                        dot,
                        counter[i].X - 5,
                        counter[i].Y - 5,
                        10,
                        10
                    );

                    g.DrawEllipse(
                        ring,
                        counter[i].X - 5,
                        counter[i].Y - 5,
                        10,
                        10
                    );
                }
            }

            using (var font = new Font("Segoe UI", 8))
            {
                for (int i = 0; i < XLabels.Length; i++)
                {
                    Size size = TextRenderer.MeasureText(
                        XLabels[i],
                        font
                    );

                    int centerX =
                        plot.Left +
                        plot.Width * i / (XLabels.Length - 1);

                    int x =
                        i == 0
                            ? plot.Left
                            : i == XLabels.Length - 1
                                ? plot.Right - size.Width
                                : centerX - size.Width / 2;

                    TextRenderer.DrawText(
                        g,
                        XLabels[i],
                        font,
                        new Point(x, plot.Bottom + 10),
                        LabelColor,
                        TextFormatFlags.NoPrefix
                    );
                }
            }
        }
    }
}
