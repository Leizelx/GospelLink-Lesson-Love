
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GospelLink
{
    public partial class InventoryForm : Form
    {
        // Fixed light theme colors
        private readonly Color navy = Color.FromArgb(24, 25, 52);
        private readonly Color purple = Color.FromArgb(82, 65, 235);
        private readonly Color accent = Color.FromArgb(82, 65, 235);
        private readonly Color background = Color.FromArgb(246, 247, 251);
        private readonly Color cardColor = Color.White;
        private readonly Color textColor = Color.FromArgb(35, 38, 55);
        private readonly Color muted = Color.FromArgb(120, 125, 145);
        private readonly Color borderColor = Color.FromArgb(225, 228, 238);
        private readonly Color green = Color.FromArgb(16, 145, 105);
        private readonly Color orange = Color.FromArgb(205, 104, 0);
        private readonly Color red = Color.FromArgb(225, 55, 75);
        private readonly Color redSoft = Color.FromArgb(255, 239, 241);

        private DataGridView inventoryGrid;
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private ComboBox cmbLocation;
        private ComboBox cmbStockStatus;
        private Label lblTotalSkus;
        private Label lblLowStock;
        private Label lblOutOfStock;
        private Label lblValuation;
        private Label lblPageInfo;
        private ComboBox cmbPageSize;
        private Button btnPrevious;
        private Button btnNext;

        private int currentPage = 1;
        private int pageSize = 6;

        private readonly List<InventoryProduct> products = new List<InventoryProduct>();
        private readonly List<string> inventoryHistory = new List<string>();

        public InventoryForm()
        {
            InitializeComponent();
            InitializeSampleData();
            BuildInventoryUI();
            RefreshInventory();
        }

        private void InitializeSampleData()
        {
            products.Clear();

            products.Add(new InventoryProduct { ID = 1, SKU = "BK-001", ISBN = "9789710000011", Title = "Holy Bible (ESV Classic Edition)", Author = "Crossway", Category = "Bibles", Publisher = "Crossway", Translation = "English", CoverType = "Hardcover", Location = "Aisle 1 - Shelf B", Price = 850, UnitCost = 650, Quantity = 500, Reserved = 20, ReorderThreshold = 50 });

            products.Add(new InventoryProduct { ID = 2, SKU = "BK-002", ISBN = "9789710000028", Title = "The Purpose Driven Life", Author = "Rick Warren", Category = "Devotional", Publisher = "Zondervan", Translation = "English", CoverType = "Paperback", Price = 450, UnitCost = 320, Quantity = 300, Reserved = 10, ReorderThreshold = 40, Location = "Aisle 2 - Shelf A" });

            products.Add(new InventoryProduct { ID = 3, SKU = "BK-003", ISBN = "9789710000035", Title = "Steps to Christ", Author = "Ellen G. White", Category = "Christian Living", Publisher = "Pacific Press", Translation = "English", CoverType = "Pocket Edition", Price = 180, UnitCost = 120, Quantity = 150, Reserved = 5, ReorderThreshold = 25, Location = "Aisle 1 - Shelf D" });

            products.Add(new InventoryProduct { ID = 4, SKU = "BK-004", ISBN = "9789710000042", Title = "Mere Christianity", Author = "C.S. Lewis", Category = "Apologetics", Publisher = "HarperOne", Translation = "English", CoverType = "Paperback", Price = 395, UnitCost = 280, Quantity = 12, Reserved = 4, ReorderThreshold = 15, Location = "Aisle 3 - Shelf C" });

            products.Add(new InventoryProduct { ID = 5, SKU = "BK-005", ISBN = "9789710000059", Title = "Knowing God", Author = "J.I. Packer", Category = "Theology", Publisher = "IVP Academic", Translation = "English", CoverType = "Paperback", Price = 520, UnitCost = 350, Quantity = 4, Reserved = 2, ReorderThreshold = 20, Location = "Aisle 3 - Shelf A" });

            products.Add(new InventoryProduct { ID = 6, SKU = "BK-006", ISBN = "9789710000066", Title = "The Cost of Discipleship", Author = "Dietrich Bonhoeffer", Category = "Theology", Publisher = "Touchstone", Translation = "English", CoverType = "Paperback", Price = 580, UnitCost = 400, Quantity = 0, Reserved = 0, ReorderThreshold = 15, Location = "Aisle 2 - Shelf C" });

            products.Add(new InventoryProduct { ID = 7, SKU = "BK-007", ISBN = "9789710000073", Title = "Noli Me Tangere", Author = "Jose Rizal", Category = "Filipino Literature", Publisher = "Classic Publications", Translation = "Filipino", CoverType = "Paperback", Price = 250, UnitCost = 170, Quantity = 35, Reserved = 2, ReorderThreshold = 10, Location = "Aisle 4 - Shelf A" });

            products.Add(new InventoryProduct { ID = 8, SKU = "BK-008", ISBN = "9789710000080", Title = "El Filibusterismo", Author = "Jose Rizal", Category = "Filipino Literature", Publisher = "Classic Publications", Translation = "Filipino", CoverType = "Paperback", Price = 280, UnitCost = 190, Quantity = 8, Reserved = 1, ReorderThreshold = 10, Location = "Aisle 4 - Shelf A" });

            inventoryHistory.Clear();
            inventoryHistory.Add("Inventory module initialized.");
        }

        private void BuildInventoryUI()
        {
            Text = "GospelLink - Inventory";
            BackColor = background;
            ForeColor = textColor;
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            Dock = DockStyle.Fill;
            MinimumSize = new Size(700, 500);

            while (Controls.Count > 0)
            {
                Control old = Controls[0];
                Controls.RemoveAt(0);
                old.Dispose();
            }

            Panel main = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background,
                Padding = new Padding(24, 18, 24, 18),
                AutoScroll = true
            };

            Controls.Add(main);

            TableLayoutPanel page = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = background
            };

            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 118));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 410));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));

            main.Controls.Add(page);

            page.Controls.Add(BuildHeader(), 0, 0);
            page.Controls.Add(BuildSummaryCards(), 0, 1);
            page.Controls.Add(BuildFilters(), 0, 2);
            page.Controls.Add(BuildInventoryTable(), 0, 3);
        }

        private Control BuildHeader()
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background
            };

            Label breadcrumb = new Label
            {
                Text = "Inventory  ›  Stock Management",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = muted,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            Label title = new Label
            {
                Text = "Inventory Management",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = navy,
                AutoSize = true,
                Location = new Point(0, 20)
            };

            Label subtitle = new Label
            {
                Text = "Track stock levels, physical warehouse locations, reorder triggers, and SKU statuses.",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = muted,
                AutoSize = true,
                Location = new Point(2, 57)
            };

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                BackColor = background,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(0, 20)
            };

            Button export = MakeButton("⇩  Export (CSV/PDF)", cardColor, navy, 118);
            Button intake = MakeButton("＋  Add Stock / Intake", purple, Color.White, 145);

            export.FlatAppearance.BorderSize = 1;
            export.FlatAppearance.BorderColor = borderColor;


            export.Click += (s, e) => ExportInventory();

            intake.Click += BtnAdd_Click;

            actions.Controls.Add(export);
            actions.Controls.Add(intake);

            panel.Resize += (s, e) =>
                actions.Location = new Point(Math.Max(0, panel.ClientSize.Width - actions.Width), 18);

            panel.Controls.Add(breadcrumb);
            panel.Controls.Add(title);
            panel.Controls.Add(subtitle);
            panel.Controls.Add(actions);

            return panel;
        }

        private Control BuildSummaryCards()
        {
            TableLayoutPanel cards = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = background,
                Padding = new Padding(0, 5, 0, 5)
            };

            for (int i = 0; i < 4; i++)
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            lblTotalSkus = new Label();
            lblLowStock = new Label();
            lblOutOfStock = new Label();
            lblValuation = new Label();

            cards.Controls.Add(SummaryCard("TOTAL SKUs", lblTotalSkus, "▣", Color.FromArgb(238, 240, 255), accent), 0, 0);
            cards.Controls.Add(SummaryCard("LOW STOCK ALERTS", lblLowStock, "⚠", Color.FromArgb(255, 247, 230), orange), 1, 0);
            cards.Controls.Add(SummaryCard("OUT OF STOCK", lblOutOfStock, "♧", redSoft, red), 2, 0);
            cards.Controls.Add(SummaryCard("INVENTORY VALUATION", lblValuation, "₱", Color.FromArgb(230, 248, 241), green), 3, 0);

            return cards;
        }

        private Panel SummaryCard(string caption, Label value, string symbol, Color iconBack, Color iconColor)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = cardColor,
                Margin = new Padding(0, 0, 10, 0),
                Padding = new Padding(15)
            };

            card.Paint += (s, e) =>
                ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, borderColor, ButtonBorderStyle.Solid);

            Label name = new Label
            {
                Text = caption,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = muted,
                AutoSize = true,
                Location = new Point(15, 17)
            };

            Label icon = new Label
            {
                Text = symbol,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = iconColor,
                BackColor = iconBack,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(28, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(0, 10)
            };

            value.Text = "0";
            value.Font = new Font("Segoe UI", 21, FontStyle.Bold);
            value.ForeColor = navy;
            value.AutoSize = true;
            value.Location = new Point(15, 43);

            card.Resize += (s, e) =>
                icon.Location = new Point(card.ClientSize.Width - 45, 12);

            card.Controls.Add(name);
            card.Controls.Add(value);
            card.Controls.Add(icon);

            return card;
        }

        private Control BuildFilters()
        {
            Panel outer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = cardColor,
                Padding = new Padding(12)
            };

            outer.Paint += (s, e) =>
                ControlPaint.DrawBorder(e.Graphics, outer.ClientRectangle, borderColor, ButtonBorderStyle.Solid);

            FlowLayoutPanel row = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = true,
                AutoScroll = false,
                BackColor = cardColor,
                FlowDirection = FlowDirection.LeftToRight
            };

            txtSearch = new TextBox
            {
                Width = 195,
                Height = 31,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 3, 8, 4),
                BackColor = cardColor,
                ForeColor = textColor,
                PlaceholderText = "Search title, author, SKU, ISBN..."
            };

            txtSearch.TextChanged += (s, e) =>
            {
                currentPage = 1;
                RefreshInventory();
            };

            cmbLocation = MakeCombo(new[] { "All Locations", "Main Store", "Sanctuary Annex", "Youth Center" }, 125);

            cmbCategory = MakeCombo(new[] { "All Categories", "Bibles", "Devotional", "Christian Living", "Apologetics", "Theology", "Filipino Literature", "Children's Books", "Other" }, 125);

            cmbStockStatus = MakeCombo(new[] { "Stock Status (All)", "In Stock", "Low Stock", "Out of Stock" }, 132);

            cmbLocation.SelectedIndexChanged += (s, e) => { currentPage = 1; RefreshInventory(); };
            cmbCategory.SelectedIndexChanged += (s, e) => { currentPage = 1; RefreshInventory(); };
            cmbStockStatus.SelectedIndexChanged += (s, e) => { currentPage = 1; RefreshInventory(); };

            Button refresh = MakeButton("↻", cardColor, navy, 38);



            refresh.FlatAppearance.BorderSize = 1;
            refresh.FlatAppearance.BorderColor = borderColor;



            refresh.Click += (s, e) =>
            {
                currentPage = 1;
                RefreshInventory();
            };

            row.Controls.Add(txtSearch);
            row.Controls.Add(cmbLocation);
            row.Controls.Add(cmbCategory);
            row.Controls.Add(cmbStockStatus);
            row.Controls.Add(refresh);

            outer.Controls.Add(row);

            return outer;
        }

        private ComboBox MakeCombo(string[] items, int width)
        {
            ComboBox combo = new ComboBox
            {
                Width = width,
                Height = 31,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 8.5F),
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 3, 8, 4),
                BackColor = cardColor,
                ForeColor = textColor
            };

            combo.Items.AddRange(items);
            combo.SelectedIndex = 0;

            return combo;
        }

        private Control BuildInventoryTable()
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = cardColor,
                Padding = new Padding(10)
            };

            panel.Paint += (s, e) =>
                ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle, borderColor, ButtonBorderStyle.Solid);

            inventoryGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = cardColor,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 8.5F),
                GridColor = borderColor,
                ColumnHeadersHeight = 38,
                RowTemplate = { Height = 48 }
            };

            Color headerColor = Color.FromArgb(246, 247, 251);
            Color selectionColor = Color.FromArgb(238, 240, 255);

            inventoryGrid.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            inventoryGrid.ColumnHeadersDefaultCellStyle.ForeColor = muted;
            inventoryGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerColor;
            inventoryGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = muted;
            inventoryGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);

            inventoryGrid.DefaultCellStyle.BackColor = cardColor;
            inventoryGrid.DefaultCellStyle.SelectionBackColor = selectionColor;
            inventoryGrid.DefaultCellStyle.SelectionForeColor = textColor;
            inventoryGrid.DefaultCellStyle.ForeColor = textColor;
            inventoryGrid.DefaultCellStyle.Padding = new Padding(4, 3, 4, 3);

            AddColumn("ID", "ID", 35);
            AddColumn("SKU", "SKU", 58);
            AddColumn("Title", "BOOK TITLE & AUTHOR", 155);
            AddColumn("Category", "CATEGORY", 85);
            AddColumn("Location", "LOCATION / SHELF", 85);
            AddColumn("Quantity", "ON HAND", 55);
            AddColumn("Available", "AVAILABLE", 58);
            AddColumn("Reserved", "RESERVED", 52);
            AddColumn("UnitCost", "UNIT COST", 58);
            AddColumn("Price", "SELLING PRICE", 65);
            AddColumn("Status", "STATUS", 65);

            inventoryGrid.Columns["ID"].Visible = false;
            inventoryGrid.CellDoubleClick += InventoryGrid_CellDoubleClick;

            Panel titleBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 30,
                BackColor = cardColor
            };

            Label title = new Label
            {
                Text = "Inventory Records",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = navy,
                AutoSize = true,
                Location = new Point(2, 3)
            };

            Button delete = MakeButton("Delete Selected", cardColor, red, 110);
            delete.Height = 27;
            delete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            delete.Location = new Point(0, 0);
            delete.FlatAppearance.BorderSize = 1;
            delete.FlatAppearance.BorderColor = borderColor;
            delete.Click += BtnDelete_Click;

            titleBar.Resize += (s, e) =>
                delete.Location = new Point(Math.Max(0, titleBar.ClientSize.Width - delete.Width), 0);

            titleBar.Controls.Add(title);
            titleBar.Controls.Add(delete);

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 38,
                BackColor = cardColor
            };

            lblPageInfo = new Label
            {
                Text = "Showing 0 items",
                AutoSize = true,
                ForeColor = muted,
                Font = new Font("Segoe UI", 8),
                Location = new Point(2, 11)
            };

            Label rowsLabel = new Label
            {
                Text = "Rows per page:",
                AutoSize = true,
                ForeColor = muted,
                Font = new Font("Segoe UI", 8),
                Location = new Point(185, 10)
            };

            cmbPageSize = new ComboBox
            {
                Width = 55,
                Height = 25,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 8),
                Location = new Point(270, 5),
                FlatStyle = FlatStyle.Flat,
                BackColor = cardColor,
                ForeColor = textColor
            };

            cmbPageSize.Items.AddRange(new object[] { "6", "10", "20", "50" });
            cmbPageSize.SelectedIndex = 0;

            cmbPageSize.SelectedIndexChanged += (s, e) =>
            {
                int.TryParse(cmbPageSize.Text, out pageSize);
                currentPage = 1;
                RefreshInventory();
            };

            btnPrevious = MakeButton("‹ Previous", cardColor, muted, 82);
            btnPrevious.Height = 27;
            btnPrevious.Location = new Point(0, 4);
            btnPrevious.FlatAppearance.BorderSize = 1;
            btnPrevious.FlatAppearance.BorderColor = borderColor;

            btnPrevious.Click += (s, e) =>
            {
                if (currentPage > 1)
                {
                    currentPage--;
                    RefreshInventory();
                }
            };

            btnNext = MakeButton("Next ›", cardColor, navy, 70);
            btnNext.Height = 27;
            btnNext.Location = new Point(0, 4);
            btnNext.FlatAppearance.BorderSize = 1;
            btnNext.FlatAppearance.BorderColor = borderColor;

            btnNext.Click += (s, e) =>
            {
                currentPage++;
                RefreshInventory();
            };

            footer.Resize += (s, e) =>
            {
                btnNext.Location = new Point(Math.Max(0, footer.ClientSize.Width - btnNext.Width), 4);
                btnPrevious.Location = new Point(Math.Max(0, footer.ClientSize.Width - btnNext.Width - btnPrevious.Width - 6), 4);
            };

            footer.Controls.Add(lblPageInfo);
            footer.Controls.Add(rowsLabel);
            footer.Controls.Add(cmbPageSize);
            footer.Controls.Add(btnPrevious);
            footer.Controls.Add(btnNext);

            panel.Controls.Add(inventoryGrid);
            panel.Controls.Add(footer);
            panel.Controls.Add(titleBar);

            return panel;
        }

        private void AddColumn(string name, string header, float weight)
        {
            inventoryGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }



      



        private Panel WhitePanel()
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = cardColor,
                Margin = new Padding(0, 0, 8, 0),
                Padding = new Padding(10)
            };

            panel.Paint += (s, e) =>
                ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle, borderColor, ButtonBorderStyle.Solid);

            return panel;
        }

        private Button MakeButton(string caption, Color back, Color fore, int width)
        {
            Button b = new Button
            {
                Text = caption,
                UseMnemonic = false,
                Width = width,
                Height = 34,
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 7, 0)
            };

            b.FlatAppearance.BorderSize = 0;

            return b;
        }

        private void RefreshInventory()
        {
            if (inventoryGrid == null) return;

            string search = txtSearch == null ? "" : txtSearch.Text.Trim().ToLowerInvariant();
            string category = cmbCategory == null ? "All Categories" : Convert.ToString(cmbCategory.SelectedItem);
            string location = cmbLocation == null ? "All Locations" : Convert.ToString(cmbLocation.SelectedItem);
            string stockStatus = cmbStockStatus == null ? "Stock Status (All)" : Convert.ToString(cmbStockStatus.SelectedItem);

            List<InventoryProduct> filtered = products.Where(p =>
                (category == "All Categories" || p.Category == category) &&
                (location == "All Locations" || LocationGroup(p.Location) == location) &&
                (string.IsNullOrEmpty(search) ||
                    p.Title.ToLowerInvariant().Contains(search) ||
                    p.Author.ToLowerInvariant().Contains(search) ||
                    p.SKU.ToLowerInvariant().Contains(search) ||
                    p.ISBN.ToLowerInvariant().Contains(search)) &&
                (stockStatus == "Stock Status (All)" || GetStatus(p) == stockStatus)
            ).ToList();

            int totalPages = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)Math.Max(1, pageSize)));

            if (currentPage > totalPages) currentPage = totalPages;
            if (currentPage < 1) currentPage = 1;

            var visible = filtered.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            inventoryGrid.Rows.Clear();

            foreach (InventoryProduct p in visible)
            {
                int available = Math.Max(0, p.Quantity - p.Reserved);

                int index = inventoryGrid.Rows.Add(
                    p.ID,
                    p.SKU,
                    p.Title + "\n" + p.Author + " • " + p.CoverType,
                    p.Category,
                    p.Location,
                    p.Quantity,
                    available,
                    p.Reserved,
                    "₱" + p.UnitCost.ToString("N0"),
                    "₱" + p.Price.ToString("N0"),
                    GetStatus(p)
                );

                DataGridViewRow row = inventoryGrid.Rows[index];

                row.Cells["Title"].Style.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
                row.Cells["Available"].Style.ForeColor = available <= p.ReorderThreshold ? orange : green;
                row.Cells["Status"].Style.ForeColor =
                    GetStatus(p) == "Out of Stock" ? red :
                    GetStatus(p) == "Low Stock" ? orange : green;
            }

            lblTotalSkus.Text = products.Count.ToString("N0");

            lblLowStock.Text = products.Count(p =>
                p.Quantity > 0 && p.Quantity <= p.ReorderThreshold).ToString("N0") + " items";

            lblOutOfStock.Text = products.Count(p =>
                p.Quantity == 0).ToString("N0") + " items";

            lblValuation.Text = "₱" +
                products.Sum(p => p.Quantity * p.UnitCost).ToString("N0");

            lblPageInfo.Text = filtered.Count == 0
                ? "Showing 0 items"
                : "Showing " + ((currentPage - 1) * pageSize + 1) +
                  "-" + Math.Min(currentPage * pageSize, filtered.Count) +
                  " of " + filtered.Count.ToString("N0") + " items";

            btnPrevious.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;

            btnPrevious.ForeColor = btnPrevious.Enabled ? navy : muted;
            btnNext.ForeColor = btnNext.Enabled ? navy : muted;
        }

        private string GetStatus(InventoryProduct p)
        {
            if (p.Quantity <= 0) return "Out of Stock";
            if (p.Quantity <= p.ReorderThreshold) return "Low Stock";
            return "In Stock";
        }

        private string LocationGroup(string location)
        {
            if (location.Contains("Annex")) return "Sanctuary Annex";
            if (location.Contains("Youth")) return "Youth Center";
            return "Main Store";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (ProductDialog dialog = new ProductDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                if (products.Any(p => p.SKU.Equals(dialog.Product.SKU, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("This SKU already exists.", "Duplicate SKU", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dialog.Product.ID = products.Count == 0 ? 1 : products.Max(p => p.ID) + 1;

                products.Add(dialog.Product);

                inventoryHistory.Add(DateTime.Now.ToString("g") + " - Added product: " + dialog.Product.Title);

                RefreshInventory();

                MessageBox.Show("Product added successfully.", "GospelLink Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void InventoryGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(inventoryGrid.Rows[e.RowIndex].Cells["ID"].Value);

            InventoryProduct selected = products.FirstOrDefault(p => p.ID == id);
            if (selected == null) return;

            using (ProductDialog dialog = new ProductDialog(selected))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                if (products.Any(p =>
                    p.ID != selected.ID &&
                    p.SKU.Equals(dialog.Product.SKU, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("This SKU is already used by another product.", "Duplicate SKU", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CopyProduct(dialog.Product, selected);

                inventoryHistory.Add(DateTime.Now.ToString("g") + " - Updated product: " + selected.Title);

                RefreshInventory();
            }
        }

        private void CopyProduct(InventoryProduct source, InventoryProduct target)
        {
            target.SKU = source.SKU;
            target.ISBN = source.ISBN;
            target.Title = source.Title;
            target.Author = source.Author;
            target.Category = source.Category;
            target.Publisher = source.Publisher;
            target.Translation = source.Translation;
            target.CoverType = source.CoverType;
            target.Price = source.Price;
            target.UnitCost = source.UnitCost;
            target.Quantity = source.Quantity;
            target.Reserved = source.Reserved;
            target.ReorderThreshold = source.ReorderThreshold;
            target.Location = source.Location;
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (inventoryGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            int id = Convert.ToInt32(inventoryGrid.SelectedRows[0].Cells["ID"].Value);

            InventoryProduct selected = products.FirstOrDefault(p => p.ID == id);
            if (selected == null) return;

            if (MessageBox.Show(
                "Are you sure you want to delete " + selected.Title + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                products.Remove(selected);

                inventoryHistory.Add(DateTime.Now.ToString("g") + " - Deleted product: " + selected.Title);

                RefreshInventory();
            }
        }

        private void BtnAdjust_Click(object sender, EventArgs e)
        {
            if (inventoryGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product from the inventory table first.", "Adjust Stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(inventoryGrid.SelectedRows[0].Cells["ID"].Value);

            InventoryProduct selected = products.FirstOrDefault(p => p.ID == id);
            if (selected == null) return;

            using (StockAdjustmentDialog dialog = new StockAdjustmentDialog(selected))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    int old = selected.Quantity;
                    selected.Quantity = dialog.NewQuantity;

                    inventoryHistory.Add(
                        DateTime.Now.ToString("g") + " - Stock adjusted: " +
                        selected.Title + " (" + old + " to " + selected.Quantity + ")"
                    );

                    RefreshInventory();
                }
            }
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            string history = inventoryHistory.Count == 0
                ? "No inventory history available."
                : string.Join(Environment.NewLine + Environment.NewLine, inventoryHistory);

            MessageBox.Show(history, "Inventory History", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void GeneratePurchaseOrder(string title)
        {
            MessageBox.Show(
                "Purchase order draft prepared for: " + title +
                ". Database and purchase-order integration are not connected yet.",
                "Generate Purchase Order",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void ExportInventory()
        {
            using (SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",
                FileName = "GospelLink_Inventory.csv",
                Title = "Export Inventory"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(dialog.FileName))
                    {
                        writer.WriteLine("SKU,ISBN,Title,Author,Category,Location,On Hand,Reserved,Available,Unit Cost,Selling Price,Status");

                        foreach (InventoryProduct p in products)
                        {
                            writer.WriteLine(string.Join(",",
                                Csv(p.SKU),
                                Csv(p.ISBN),
                                Csv(p.Title),
                                Csv(p.Author),
                                Csv(p.Category),
                                Csv(p.Location),
                                p.Quantity,
                                p.Reserved,
                                Math.Max(0, p.Quantity - p.Reserved),
                                p.UnitCost,
                                p.Price,
                                Csv(GetStatus(p))
                            ));
                        }
                    }

                    MessageBox.Show("Inventory exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to export inventory: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string Csv(string value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }

        private class InventoryProduct
        {
            public int ID { get; set; }
            public string SKU { get; set; } = "";
            public string ISBN { get; set; } = "";
            public string Title { get; set; } = "";
            public string Author { get; set; } = "";
            public string Category { get; set; } = "";
            public string Publisher { get; set; } = "";
            public string Translation { get; set; } = "";
            public string CoverType { get; set; } = "";
            public string Location { get; set; } = "Main Store - Shelf A";
            public decimal Price { get; set; }
            public decimal UnitCost { get; set; }
            public int Quantity { get; set; }
            public int Reserved { get; set; }
            public int ReorderThreshold { get; set; }
        }

        private class ProductDialog : Form
        {
            private TextBox txtSKU, txtISBN, txtTitle, txtAuthor, txtPublisher;
            private TextBox txtPrice, txtCost, txtQuantity, txtReserved, txtThreshold, txtLocation;
            private ComboBox cmbCategory, cmbTranslation, cmbCoverType;

            public InventoryProduct Product { get; private set; }

            public ProductDialog(InventoryProduct existing = null)
            {
                Product = existing == null
                    ? new InventoryProduct()
                    : new InventoryProduct
                    {
                        ID = existing.ID,
                        SKU = existing.SKU,
                        ISBN = existing.ISBN,
                        Title = existing.Title,
                        Author = existing.Author,
                        Category = existing.Category,
                        Publisher = existing.Publisher,
                        Translation = existing.Translation,
                        CoverType = existing.CoverType,
                        Location = existing.Location,
                        Price = existing.Price,
                        UnitCost = existing.UnitCost,
                        Quantity = existing.Quantity,
                        Reserved = existing.Reserved,
                        ReorderThreshold = existing.ReorderThreshold
                    };

                BuildDialog(existing != null);
            }

            private void BuildDialog(bool editing)
            {
                Text = editing ? "Edit Inventory Item" : "Add Stock / Intake";
                Size = new Size(520, 760);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = Color.White;
                ForeColor = Color.FromArgb(35, 38, 55);
                Font = new Font("Segoe UI", 9);

                Panel panel = new Panel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    Padding = new Padding(20),
                    BackColor = Color.White
                };

                Controls.Add(panel);

                Label heading = new Label
                {
                    Text = editing ? "Edit Product Details" : "Add New Inventory Item",
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    ForeColor = Color.FromArgb(35, 38, 55),
                    AutoSize = true,
                    Location = new Point(20, 15)
                };

                panel.Controls.Add(heading);

                int y = 58;

                txtSKU = AddText(panel, "SKU", ref y);
                txtISBN = AddText(panel, "ISBN", ref y);
                txtTitle = AddText(panel, "Book Title", ref y);
                txtAuthor = AddText(panel, "Author", ref y);

                cmbCategory = AddCombo(panel, "Category",
                    new[] { "Bibles", "Devotional", "Christian Living", "Apologetics", "Theology", "Filipino Literature", "Children's Books", "Other" }, ref y);

                txtPublisher = AddText(panel, "Publisher", ref y);

                cmbTranslation = AddCombo(panel, "Translation",
                    new[] { "English", "Filipino", "Other" }, ref y);

                cmbCoverType = AddCombo(panel, "Format",
                    new[] { "Paperback", "Hardcover", "Pocket Edition", "Other" }, ref y);

                txtLocation = AddText(panel, "Location / Shelf", ref y);
                txtCost = AddText(panel, "Unit Cost", ref y);
                txtPrice = AddText(panel, "Selling Price", ref y);
                txtQuantity = AddText(panel, "On Hand Quantity", ref y);
                txtReserved = AddText(panel, "Reserved Quantity", ref y);
                txtThreshold = AddText(panel, "Reorder Threshold", ref y);

                txtSKU.Text = Product.SKU;
                txtISBN.Text = Product.ISBN;
                txtTitle.Text = Product.Title;
                txtAuthor.Text = Product.Author;
                txtPublisher.Text = Product.Publisher;
                txtLocation.Text = Product.Location;

                txtCost.Text = Product.UnitCost.ToString();
                txtPrice.Text = Product.Price.ToString();
                txtQuantity.Text = Product.Quantity.ToString();
                txtReserved.Text = Product.Reserved.ToString();
                txtThreshold.Text = Product.ReorderThreshold.ToString();

                SetCombo(cmbCategory, Product.Category);
                SetCombo(cmbTranslation, Product.Translation);
                SetCombo(cmbCoverType, Product.CoverType);

                Button save = new Button
                {
                    Text = "Save Product",
                    BackColor = Color.FromArgb(82, 65, 235),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(150, 38),
                    Location = new Point(95, y + 12)
                };

                save.FlatAppearance.BorderSize = 0;
                save.Click += Save_Click;

                Button cancel = new Button
                {
                    Text = "Cancel",
                    BackColor = Color.FromArgb(238, 240, 255),
                    ForeColor = Color.FromArgb(35, 38, 55),
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(110, 38),
                    Location = new Point(260, y + 12)
                };

                cancel.FlatAppearance.BorderSize = 0;
                cancel.Click += (s, e) =>
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                };

                panel.Controls.Add(save);
                panel.Controls.Add(cancel);
            }

            private TextBox AddText(Panel panel, string caption, ref int y)
            {
                Label label = new Label
                {
                    Text = caption,
                    Location = new Point(20, y),
                    AutoSize = true,
                    ForeColor = Color.FromArgb(35, 38, 55)
                };

                TextBox box = new TextBox
                {
                    Location = new Point(20, y + 20),
                    Size = new Size(420, 27),
                    Font = new Font("Segoe UI", 9),
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(35, 38, 55),
                    BorderStyle = BorderStyle.FixedSingle
                };

                panel.Controls.Add(label);
                panel.Controls.Add(box);

                y += 52;

                return box;
            }

            private ComboBox AddCombo(Panel panel, string caption, string[] values, ref int y)
            {
                Label label = new Label
                {
                    Text = caption,
                    Location = new Point(20, y),
                    AutoSize = true,
                    ForeColor = Color.FromArgb(35, 38, 55)
                };

                ComboBox combo = new ComboBox
                {
                    Location = new Point(20, y + 20),
                    Size = new Size(420, 27),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(35, 38, 55)
                };

                combo.Items.AddRange(values);
                combo.SelectedIndex = 0;

                panel.Controls.Add(label);
                panel.Controls.Add(combo);

                y += 52;

                return combo;
            }

            private void SetCombo(ComboBox combo, string value)
            {
                if (!string.IsNullOrWhiteSpace(value) && combo.Items.Contains(value))
                    combo.SelectedItem = value;
            }

            private void Save_Click(object sender, EventArgs e)
            {
                decimal cost, price;
                int quantity, reserved, threshold;

                if (string.IsNullOrWhiteSpace(txtSKU.Text) ||
                    string.IsNullOrWhiteSpace(txtTitle.Text) ||
                    string.IsNullOrWhiteSpace(txtPublisher.Text))
                {
                    MessageBox.Show("Please fill in SKU, Book Title, and Publisher.");
                    return;
                }

                if (!decimal.TryParse(txtCost.Text, out cost) || cost < 0)
                {
                    MessageBox.Show("Please enter a valid unit cost.");
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out price) || price < 0)
                {
                    MessageBox.Show("Please enter a valid selling price.");
                    return;
                }

                if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0)
                {
                    MessageBox.Show("Please enter a valid on-hand quantity.");
                    return;
                }

                if (!int.TryParse(txtReserved.Text, out reserved) ||
                    reserved < 0 || reserved > quantity)
                {
                    MessageBox.Show("Reserved quantity must be valid and cannot exceed on-hand quantity.");
                    return;
                }

                if (!int.TryParse(txtThreshold.Text, out threshold) || threshold < 0)
                {
                    MessageBox.Show("Please enter a valid reorder threshold.");
                    return;
                }

                Product.SKU = txtSKU.Text.Trim();
                Product.ISBN = txtISBN.Text.Trim();
                Product.Title = txtTitle.Text.Trim();
                Product.Author = txtAuthor.Text.Trim();
                Product.Category = cmbCategory.Text;
                Product.Publisher = txtPublisher.Text.Trim();
                Product.Translation = cmbTranslation.Text;
                Product.CoverType = cmbCoverType.Text;

                Product.Location = string.IsNullOrWhiteSpace(txtLocation.Text)
                    ? "Main Store - Shelf A"
                    : txtLocation.Text.Trim();

                Product.UnitCost = cost;
                Product.Price = price;
                Product.Quantity = quantity;
                Product.Reserved = reserved;
                Product.ReorderThreshold = threshold;

                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private class StockAdjustmentDialog : Form
        {
            private NumericUpDown numQuantity;

            public int NewQuantity
            {
                get { return (int)numQuantity.Value; }
            }

            public StockAdjustmentDialog(InventoryProduct product)
            {
                Text = "Adjust Stock";
                Size = new Size(410, 270);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = Color.White;
                ForeColor = Color.FromArgb(35, 38, 55);
                Font = new Font("Segoe UI", 9);

                Label productLabel = new Label
                {
                    Text = "Product: " + product.Title,
                    Location = new Point(25, 25),
                    Size = new Size(340, 40),
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.FromArgb(35, 38, 55)
                };

                Label quantityLabel = new Label
                {
                    Text = "New Stock Quantity",
                    Location = new Point(25, 82),
                    AutoSize = true,
                    ForeColor = Color.FromArgb(35, 38, 55)
                };

                numQuantity = new NumericUpDown
                {
                    Location = new Point(25, 108),
                    Size = new Size(330, 28),
                    Minimum = 0,
                    Maximum = 1000000,
                    Value = Math.Min(product.Quantity, 1000000),
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(35, 38, 55)
                };

                Button save = new Button
                {
                    Text = "Save Changes",
                    Location = new Point(25, 165),
                    Size = new Size(145, 36),
                    BackColor = Color.FromArgb(82, 65, 235),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                save.FlatAppearance.BorderSize = 0;
                save.Click += (s, e) =>
                {
                    DialogResult = DialogResult.OK;
                    Close();
                };

                Button cancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(185, 165),
                    Size = new Size(110, 36),
                    BackColor = Color.FromArgb(238, 240, 255),
                    ForeColor = Color.FromArgb(35, 38, 55),
                    FlatStyle = FlatStyle.Flat
                };

                cancel.FlatAppearance.BorderSize = 0;
                cancel.Click += (s, e) =>
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                };

                Controls.Add(productLabel);
                Controls.Add(quantityLabel);
                Controls.Add(numQuantity);
                Controls.Add(save);
                Controls.Add(cancel);
            }
        }
    }
}
