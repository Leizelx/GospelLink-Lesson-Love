using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace GospelLink
{
    public partial class DashboardForm : Form
    {
        private readonly Color navy = Color.FromArgb(24, 25, 52);
        private readonly Color purple = Color.FromArgb(82, 65, 235);
        private readonly Color background = Color.FromArgb(244, 246, 251);
        private readonly Color textColor = Color.FromArgb(30, 35, 50);

        private Panel sidebar;
        private Panel contentPanel;
        private Panel topBar;
        private Panel bodyPanel;
        private TableLayoutPanel layout;

        private DataGridView catalogTable;
        private Label catalogCountLabel;
        private ContextMenuStrip filterMenu;
        private string currentCatalogFilter = "All";
        private string currentSearchTerm = "";
        private TextBox dashboardSearchBox;
        private ContextMenuStrip searchSuggestionsMenu;
        private int currentCatalogPage = 1;
        private const int CatalogPageSize = 3;

        private Button lightThemeButton;
        private Button darkThemeButton;
        private ContextMenuStrip notificationMenu;
        private ContextMenuStrip profileMenu;

        private bool isDarkTheme = false;

        private Color pageColor;
        private Color cardColor;
        private Color mainTextColor;
        private Color secondaryTextColor;
        private Color borderColor;
        private Color inputColor;
        private Color inputTextColor;

        private readonly Dictionary<string, Button> sidebarButtons =
            new Dictionary<string, Button>();

        private InventoryForm activeInventoryForm;
        private SalesForm activeSalesForm;       // NEW: embedded Sales page
        private PurchaseOrdersForm activePurchaseOrdersForm;   // NEW: embedded Purchase Orders page
        private CustomersForm activeCustomersForm;             // NEW: embedded Customers page
        private AiAssistantForm activeAiAssistantForm;         // NEW: embedded AI Assistant page
        private ReportsForm activeReportsForm;                 // NEW: embedded Reports page
        private SettingsForm activeSettingsForm;               // NEW: embedded Profile & Settings page
        private Label userAvatarLabel;                         // NEW: top-bar avatar (shows the profile photo)

        public DashboardForm()
        {
            InitializeComponent();
            BuildDashboard();
        }

        private void BuildDashboard()
        {
            Text = "GospelLink - Dashboard";
            Size = new Size(1400, 900);
            MinimumSize = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Font = new Font("Segoe UI", 9);

            SetThemeColors(false);
            BackColor = pageColor;

            BuildSidebar();

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = pageColor
            };

            Controls.Add(contentPanel);
            Controls.Add(sidebar);

            BuildTopBar();
            BuildBody();

            ApplyTheme(false);
            SetActiveSidebarButton("Dashboard");
        }

        // ==========================================
        // THEME COLORS
        // ==========================================

        private void SetThemeColors(bool dark)
        {
            isDarkTheme = dark;

            if (dark)
            {
                pageColor = Color.FromArgb(25, 27, 43);
                cardColor = Color.FromArgb(36, 39, 58);
                mainTextColor = Color.FromArgb(238, 240, 248);
                secondaryTextColor = Color.FromArgb(170, 176, 195);
                borderColor = Color.FromArgb(58, 62, 83);
                inputColor = Color.FromArgb(45, 48, 68);
                inputTextColor = Color.White;
            }
            else
            {
                pageColor = Color.FromArgb(244, 246, 251);
                cardColor = Color.White;
                mainTextColor = Color.FromArgb(30, 35, 50);
                secondaryTextColor = Color.Gray;
                borderColor = Color.FromArgb(225, 230, 240);
                inputColor = Color.White;
                inputTextColor = Color.FromArgb(35, 40, 55);
            }
        }

        private void ApplyTheme(bool dark)
        {
            SetThemeColors(dark);

            BackColor = pageColor;

            if (sidebar != null)
                sidebar.BackColor = navy;

            if (contentPanel != null)
                contentPanel.BackColor = pageColor;

            if (bodyPanel != null)
                bodyPanel.BackColor = pageColor;

            if (topBar != null)
                topBar.BackColor = cardColor;

            if (layout != null)
                layout.BackColor = pageColor;

            if (contentPanel != null)
                ApplyThemeToControls(contentPanel);

            if (lightThemeButton != null)
            {
                lightThemeButton.BackColor = dark ? navy : purple;
                lightThemeButton.ForeColor = Color.White;
            }

            if (darkThemeButton != null)
            {
                darkThemeButton.BackColor = dark ? purple : navy;
                darkThemeButton.ForeColor = Color.White;
            }

            ApplyCatalogTableTheme();

            // NEW: re-theme the embedded Catalog page
            // NEW: re-theme the embedded Inventory page
            if (activeInventoryForm != null)

            // NEW: re-theme the embedded Sales page
            if (activeSalesForm != null)

            // NEW: re-theme the embedded Purchase Orders page
            if (activePurchaseOrdersForm != null)

            // NEW: re-theme the embedded Customers page
            if (activeCustomersForm != null)

            // NEW: re-theme the embedded AI Assistant page
            if (activeAiAssistantForm != null)

            // NEW: re-theme the embedded Reports page
            if (activeReportsForm != null)

            // NEW: re-theme the embedded Settings page
            if (activeSettingsForm != null)

            if (filterMenu != null)
            {
                filterMenu.BackColor = cardColor;
                filterMenu.ForeColor = mainTextColor;
            }

            if (contentPanel != null)
                RefreshCharts(contentPanel);

            foreach (var item in sidebarButtons)
            {
                if (item.Value != null)
                {
                    item.Value.BackColor =
                        item.Value.Tag != null &&
                        item.Value.Tag.ToString() == "Active"
                            ? purple
                            : navy;
                }
            }
        }

        private void ApplyThemeToControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control.Tag != null &&
                    control.Tag.ToString() == "KeepOriginalTheme")
                {
                    continue;
                }

                if (control is Panel || control is TableLayoutPanel)
                {
                    if (control.Tag != null &&
                        control.Tag.ToString() == "card")
                    {
                        control.BackColor = cardColor;
                    }
                    else
                    {
                        control.BackColor = pageColor;
                    }
                }

                if (control is Label label)
                {
                    if (label.Name == "userAvatar")
                    {
                        label.BackColor = isDarkTheme
                            ? Color.FromArgb(75, 80, 110)
                            : Color.FromArgb(232, 235, 244);

                        label.ForeColor = isDarkTheme
                            ? Color.White
                            : Color.FromArgb(55, 65, 90);
                    }
                    else
                    {
                        label.ForeColor = mainTextColor;
                    }
                }

                if (control is TextBox textBox)
                {
                    textBox.BackColor = inputColor;
                    textBox.ForeColor = inputTextColor;
                }

                if (control is Button button)
                {
                    if (button.Name == "accentButton")
                    {
                        button.BackColor = purple;
                        button.ForeColor = Color.White;
                    }
                    else
                    {
                        button.BackColor = cardColor;
                        button.ForeColor = mainTextColor;
                        button.FlatAppearance.BorderColor = borderColor;
                    }
                }

                if (control.HasChildren)
                    ApplyThemeToControls(control);
            }
        }

        private void ApplyCatalogTableTheme()
        {
            if (catalogTable == null)
                return;

            catalogTable.BackgroundColor = cardColor;
            catalogTable.GridColor = borderColor;

            catalogTable.ColumnHeadersDefaultCellStyle.BackColor =
                isDarkTheme
                    ? Color.FromArgb(46, 49, 70)
                    : Color.FromArgb(249, 250, 253);

            catalogTable.ColumnHeadersDefaultCellStyle.ForeColor =
                secondaryTextColor;

            catalogTable.DefaultCellStyle.BackColor = cardColor;
            catalogTable.DefaultCellStyle.ForeColor = mainTextColor;

            catalogTable.DefaultCellStyle.SelectionBackColor =
                isDarkTheme
                    ? Color.FromArgb(75, 65, 120)
                    : Color.FromArgb(245, 243, 255);

            catalogTable.DefaultCellStyle.SelectionForeColor =
                mainTextColor;

            catalogTable.RowHeadersDefaultCellStyle.BackColor = cardColor;
            catalogTable.RowHeadersDefaultCellStyle.ForeColor = mainTextColor;

            catalogTable.AlternatingRowsDefaultCellStyle.BackColor =
                isDarkTheme
                    ? Color.FromArgb(40, 43, 63)
                    : Color.FromArgb(250, 251, 254);

            catalogTable.Refresh();
        }

        private void RefreshCharts(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control.Name == "salesChart")
                    control.Invalidate();

                if (control.HasChildren)
                    RefreshCharts(control);
            }
        }

        // ==========================================
        // SIDEBAR
        // ==========================================

        private void BuildSidebar()
        {
            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 195,
                BackColor = navy
            };

            Panel logoIconPanel = new Panel
            {
                Location = new Point(17, 22),
                Size = new Size(36, 36),
                BackColor = Color.FromArgb(43, 43, 105),
                Cursor = Cursors.Hand
            };

            GraphicsPath roundedIcon = new GraphicsPath();
            int radius = 10;

            roundedIcon.AddArc(0, 0, radius, radius, 180, 90);
            roundedIcon.AddArc(36 - radius, 0, radius, radius, 270, 90);
            roundedIcon.AddArc(36 - radius, 36 - radius, radius, radius, 0, 90);
            roundedIcon.AddArc(0, 36 - radius, radius, radius, 90, 90);
            roundedIcon.CloseFigure();

            logoIconPanel.Region = new Region(roundedIcon);
            roundedIcon.Dispose();

            logoIconPanel.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (Pen pen = new Pen(Color.FromArgb(190, 205, 255), 1.5f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    pen.LineJoin = LineJoin.Round;

                    g.DrawLine(pen, 11, 11, 16, 11);
                    g.DrawArc(pen, 11, 11, 5, 3, 180, 180);
                    g.DrawLine(pen, 11, 13, 11, 24);
                    g.DrawLine(pen, 11, 24, 16, 24);
                    g.DrawLine(pen, 16, 24, 18, 26);
                    g.DrawLine(pen, 18, 26, 20, 24);
                    g.DrawLine(pen, 20, 24, 25, 24);
                    g.DrawLine(pen, 25, 24, 25, 11);
                    g.DrawLine(pen, 25, 11, 20, 11);
                    g.DrawLine(pen, 20, 11, 18, 13);
                    g.DrawLine(pen, 18, 13, 18, 26);
                }
            };

            Label logo = new Label
            {
                Text = "GospelLink",
                Location = new Point(66, 23),
                Size = new Size(125, 24),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Cursor = Cursors.Hand
            };

            Label subtitle = new Label
            {
                Text = "Literature & Logistics",
                Location = new Point(66, 47),
                Size = new Size(145, 16),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 190, 220),
                AutoSize = false,
                Cursor = Cursors.Hand
            };

            logo.Click += (s, e) => ShowDashboard();
            logoIconPanel.Click += (s, e) => ShowDashboard();
            subtitle.Click += (s, e) => ShowDashboard();

            sidebar.Controls.Add(logoIconPanel);
            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(subtitle);

            string[] menus =
            {
                "Dashboard",
                "Inventory",
                "Sales",
                "Purchase Orders",
                "Customers",
                "AI Assistant",
                "Reports",
                "Settings"
            };

            int y = 100;

            foreach (string menu in menus)
            {
                AddSidebarButton(menu, y, menu == "Dashboard");
                y += 46;
            }

            lightThemeButton = new Button
            {
                Text = "☀ Light",
                Size = new Size(82, 32),
                BackColor = purple,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                Cursor = Cursors.Hand
            };

            darkThemeButton = new Button
            {
                Text = "☾ Dark",
                Size = new Size(82, 32),
                BackColor = navy,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                Cursor = Cursors.Hand
            };

            lightThemeButton.FlatAppearance.BorderSize = 0;
            darkThemeButton.FlatAppearance.BorderSize = 0;

            lightThemeButton.Click += (s, e) => ApplyTheme(false);
            darkThemeButton.Click += (s, e) => ApplyTheme(true);

            Button logout = new Button
            {
                Text = "↪  Logout",
                Size = new Size(175, 35),
                BackColor = navy,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                Cursor = Cursors.Hand
            };

            logout.FlatAppearance.BorderSize = 0;
            logout.Click += (s, e) => ConfirmLogout();

            sidebar.Controls.Add(lightThemeButton);
            sidebar.Controls.Add(darkThemeButton);
            sidebar.Controls.Add(logout);

            sidebar.Resize += (s, e) =>
            {
                lightThemeButton.Location = new Point(14, sidebar.Height - 115);
                darkThemeButton.Location = new Point(102, sidebar.Height - 115);
                logout.Location = new Point(14, sidebar.Height - 65);
            };
        }

        // ==========================================
        // SIDEBAR BUTTONS AND ICONS
        // ==========================================

        private void AddSidebarButton(string title, int y, bool selected)
        {
            Button button = new Button
            {
                Text = "",
                Location = new Point(10, y),
                Size = new Size(175, 40),
                BackColor = selected ? purple : navy,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                Padding = new Padding(0),
                Tag = selected ? "Active" : "Inactive"
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(65, 60, 150);

            Label iconLabel = new Label
            {
                Text = GetMenuIcon(title),
                Location = new Point(12, 0),
                Size = new Size(30, 40),
                Font = new Font("Segoe MDL2 Assets", 18, FontStyle.Regular),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            Label textLabel = new Label
            {
                Text = title,
                Location = new Point(49, 0),
                Size = new Size(118, 40),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            iconLabel.Click += (s, e) => button.PerformClick();
            textLabel.Click += (s, e) => button.PerformClick();

            button.Controls.Add(iconLabel);
            button.Controls.Add(textLabel);

            sidebarButtons[title] = button;

            button.Click += (s, e) =>
            {
                if (title == "Dashboard")
                {
                    ShowDashboard();
                }
                else if (title == "Inventory")
                {
                    ShowInventory();
                }
                else if (title == "Sales")        // NEW
                {
                    ShowSales();
                }
                else if (title == "Purchase Orders")   // NEW
                {
                    ShowPurchaseOrders();
                }
                else if (title == "Customers")         // NEW
                {
                    ShowCustomers();
                }
                else if (title == "AI Assistant")      // NEW
                {
                    ShowAiAssistant();
                }
                else if (title == "Reports")           // NEW
                {
                    ShowReports();
                }
                else if (title == "Settings")          // NEW
                {
                    ShowSettings();
                }
                else
                {
                    MessageBox.Show(
                        title + " module will be developed next.",
                        "GospelLink"
                    );
                }
            };

            sidebar.Controls.Add(button);
        }

        private void SetActiveSidebarButton(string activeMenu)
        {
            foreach (var item in sidebarButtons)
            {
                bool isActive = item.Key == activeMenu;

                item.Value.Tag = isActive ? "Active" : "Inactive";
                item.Value.BackColor = isActive ? purple : navy;
            }
        }

        private string GetMenuIcon(string title)
        {
            switch (title)
            {
                case "Dashboard":
                    return "\uE80F";

                case "Inventory":
                    return "\uE7B8";

                case "Sales":
                    return "\uE7BF";

                case "Purchase Orders":
                    return "\uE8D7";

                case "Customers":
                    return "\uE716";

                case "AI Assistant":
                    return "\uE99A";

                case "Reports":
                    return "\uE9D2";

                case "Settings":
                    return "\uE713";

                default:
                    return "\uE10C";
            }
        }

        // ==========================================
        // DASHBOARD NAVIGATION
        // ==========================================

        private void ShowDashboard()
        {
            if (activeInventoryForm != null)
            {
                bodyPanel.Controls.Remove(activeInventoryForm);

                activeInventoryForm.Close();
                activeInventoryForm.Dispose();

                activeInventoryForm = null;
            }

            // NEW: also remove the Catalog page when going back to Dashboard.


            // NEW: also remove the Sales page.
            if (activeSalesForm != null)
            {
                bodyPanel.Controls.Remove(activeSalesForm);

                activeSalesForm.Close();
                activeSalesForm.Dispose();

                activeSalesForm = null;
            }

            // NEW: also remove the Purchase Orders page.
            if (activePurchaseOrdersForm != null)
            {
                bodyPanel.Controls.Remove(activePurchaseOrdersForm);

                activePurchaseOrdersForm.Close();
                activePurchaseOrdersForm.Dispose();

                activePurchaseOrdersForm = null;
            }

            // NEW: also remove the Customers page.
            if (activeCustomersForm != null)
            {
                bodyPanel.Controls.Remove(activeCustomersForm);

                activeCustomersForm.Close();
                activeCustomersForm.Dispose();

                activeCustomersForm = null;
            }

            // NEW: also remove the AI Assistant page.
            if (activeAiAssistantForm != null)
            {
                bodyPanel.Controls.Remove(activeAiAssistantForm);

                activeAiAssistantForm.Close();
                activeAiAssistantForm.Dispose();

                activeAiAssistantForm = null;
            }

            // NEW: also remove the Reports page.
            if (activeReportsForm != null)
            {
                bodyPanel.Controls.Remove(activeReportsForm);

                activeReportsForm.Close();
                activeReportsForm.Dispose();

                activeReportsForm = null;
            }

            // NEW: also remove the Settings page.
            if (activeSettingsForm != null)
            {
                bodyPanel.Controls.Remove(activeSettingsForm);

                activeSettingsForm.Close();
                activeSettingsForm.Dispose();

                activeSettingsForm = null;
            }

            // Restore the Dashboard content.
            if (layout != null)
                layout.Visible = true;

            bodyPanel.Visible = true;

            if (topBar != null)
            {
                topBar.Visible = true;
                topBar.BringToFront();
            }

            currentCatalogFilter = "All";
            currentSearchTerm = "";
            currentCatalogPage = 1;

            if (dashboardSearchBox != null)
                dashboardSearchBox.Clear();

            if (searchSuggestionsMenu != null)
                searchSuggestionsMenu.Close();


            SetActiveSidebarButton("Dashboard");

            Text = "GospelLink - Dashboard";
        }

        // ==========================================
        // INVENTORY NAVIGATION
        // ==========================================

        private void ShowInventory()
        {
            if (activeInventoryForm == null)
            {
                activeInventoryForm = new InventoryForm
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };

                bodyPanel.Controls.Add(activeInventoryForm);
            }

            // Hide the Dashboard content while Inventory is open.
            if (layout != null)
                layout.Visible = false;

            if (activeSalesForm != null)
                activeSalesForm.Visible = false;

            if (activePurchaseOrdersForm != null)
                activePurchaseOrdersForm.Visible = false;

            if (activeCustomersForm != null)
                activeCustomersForm.Visible = false;

            if (activeAiAssistantForm != null)
                activeAiAssistantForm.Visible = false;

            if (activeReportsForm != null)
                activeReportsForm.Visible = false;

            if (activeSettingsForm != null)
                activeSettingsForm.Visible = false;

            bodyPanel.Visible = true;

            if (topBar != null)
            {
                topBar.Visible = true;
                topBar.BringToFront();
            }

            activeInventoryForm.Show();
            activeInventoryForm.Visible = true;
            activeInventoryForm.BringToFront();

            SetActiveSidebarButton("Inventory");

            Text = "GospelLink - Inventory";
        }

        // ==========================================
        // CATALOG NAVIGATION (NEW)
        // ==========================================



        // ==========================================
        // SALES NAVIGATION (NEW)
        // ==========================================

        private void ShowSales()
        {
            if (activeSalesForm == null)
            {
                activeSalesForm = new SalesForm();
                bodyPanel.Controls.Add(activeSalesForm);
            }

            // Hide the Dashboard content and the other pages.
            if (layout != null)
                layout.Visible = false;

            if (activeInventoryForm != null)
                activeInventoryForm.Visible = false;

            if (activePurchaseOrdersForm != null)
                activePurchaseOrdersForm.Visible = false;

            if (activeCustomersForm != null)
                activeCustomersForm.Visible = false;

            if (activeAiAssistantForm != null)
                activeAiAssistantForm.Visible = false;

            if (activeReportsForm != null)
                activeReportsForm.Visible = false;

            if (activeSettingsForm != null)
                activeSettingsForm.Visible = false;

            bodyPanel.Visible = true;

            if (topBar != null)
            {
                topBar.Visible = true;
                topBar.BringToFront();
            }

            activeSalesForm.Show();
            activeSalesForm.Visible = true;
            activeSalesForm.BringToFront();

            SetActiveSidebarButton("Sales");

            Text = "GospelLink - Sales";
        }

        // ==========================================
        // PURCHASE ORDERS NAVIGATION (NEW)
        // ==========================================

        private void ShowPurchaseOrders()
        {
            if (activePurchaseOrdersForm == null)
            {
                activePurchaseOrdersForm = new PurchaseOrdersForm();
                bodyPanel.Controls.Add(activePurchaseOrdersForm);
            }

            // Hide the Dashboard content and the other pages.
            if (layout != null)
                layout.Visible = false;

            if (activeInventoryForm != null)
                activeInventoryForm.Visible = false;

            if (activeSalesForm != null)
                activeSalesForm.Visible = false;

            if (activeCustomersForm != null)
                activeCustomersForm.Visible = false;

            if (activeAiAssistantForm != null)
                activeAiAssistantForm.Visible = false;

            if (activeReportsForm != null)
                activeReportsForm.Visible = false;

            if (activeSettingsForm != null)
                activeSettingsForm.Visible = false;

            bodyPanel.Visible = true;

            if (topBar != null)
            {
                topBar.Visible = true;
                topBar.BringToFront();
            }

            activePurchaseOrdersForm.Show();
            activePurchaseOrdersForm.Visible = true;
            activePurchaseOrdersForm.BringToFront();

            SetActiveSidebarButton("Purchase Orders");

            Text = "GospelLink - Purchase Orders";
        }

        // ==========================================
        // CUSTOMERS NAVIGATION (NEW)
        // ==========================================

        private void ShowCustomers()
        {
            if (activeCustomersForm == null)
            {
                activeCustomersForm = new CustomersForm();
                bodyPanel.Controls.Add(activeCustomersForm);
            }

            // Hide the Dashboard content and the other pages.
            if (layout != null)
                layout.Visible = false;

            if (activeInventoryForm != null)
                activeInventoryForm.Visible = false;

            if (activeSalesForm != null)
                activeSalesForm.Visible = false;

            if (activePurchaseOrdersForm != null)
                activePurchaseOrdersForm.Visible = false;

            if (activeAiAssistantForm != null)
                activeAiAssistantForm.Visible = false;

            if (activeReportsForm != null)
                activeReportsForm.Visible = false;

            if (activeSettingsForm != null)
                activeSettingsForm.Visible = false;

            bodyPanel.Visible = true;

            if (topBar != null)
            {
                topBar.Visible = true;
                topBar.BringToFront();
            }

            activeCustomersForm.Show();
            activeCustomersForm.Visible = true;
            activeCustomersForm.BringToFront();

            SetActiveSidebarButton("Customers");

            Text = "GospelLink - Customers";
        }

        // ==========================================
        // AI ASSISTANT NAVIGATION (NEW)
        // ==========================================

        private void ShowAiAssistant()
        {
            if (activeAiAssistantForm == null)
            {
                activeAiAssistantForm = new AiAssistantForm();
                bodyPanel.Controls.Add(activeAiAssistantForm);
            }

            // Hide the Dashboard content and the other pages.
            if (layout != null)
                layout.Visible = false;

            if (activeInventoryForm != null)
                activeInventoryForm.Visible = false;

            if (activeSalesForm != null)
                activeSalesForm.Visible = false;

            if (activePurchaseOrdersForm != null)
                activePurchaseOrdersForm.Visible = false;

            if (activeCustomersForm != null)
                activeCustomersForm.Visible = false;

            if (activeReportsForm != null)
                activeReportsForm.Visible = false;

            if (activeSettingsForm != null)
                activeSettingsForm.Visible = false;

            bodyPanel.Visible = true;

            if (topBar != null)
            {
                topBar.Visible = true;
                topBar.BringToFront();
            }

            activeAiAssistantForm.Show();
            activeAiAssistantForm.Visible = true;
            activeAiAssistantForm.BringToFront();

            SetActiveSidebarButton("AI Assistant");

            Text = "GospelLink - AI Assistant";
        }

        // ==========================================
        // REPORTS NAVIGATION (NEW)
        // ==========================================

        private void ShowReports()
        {
            if (activeReportsForm == null)
            {
                activeReportsForm = new ReportsForm();
                bodyPanel.Controls.Add(activeReportsForm);
            }

            // Hide the Dashboard content and the other pages.
            if (layout != null)
                layout.Visible = false;

            if (activeInventoryForm != null)
                activeInventoryForm.Visible = false;

            if (activeSalesForm != null)
                activeSalesForm.Visible = false;

            if (activePurchaseOrdersForm != null)
                activePurchaseOrdersForm.Visible = false;

            if (activeCustomersForm != null)
                activeCustomersForm.Visible = false;

            if (activeAiAssistantForm != null)
                activeAiAssistantForm.Visible = false;

            if (activeSettingsForm != null)
                activeSettingsForm.Visible = false;

            bodyPanel.Visible = true;

            if (topBar != null)
            {
                topBar.Visible = true;
                topBar.BringToFront();
            }

            activeReportsForm.Show();
            activeReportsForm.Visible = true;
            activeReportsForm.BringToFront();

            SetActiveSidebarButton("Reports");

            Text = "GospelLink - Reports";
        }

        // ==========================================
        // SETTINGS NAVIGATION (NEW)
        // Opened from the sidebar "Settings" button and from the user menu at the top right.
        // ==========================================

        private void ShowSettings()
        {
            if (activeSettingsForm == null)
            {
                activeSettingsForm = new SettingsForm();

                // Light / Dark picked on the Appearance tab switches the whole app.
                activeSettingsForm.ThemeChosen += dark => ApplyTheme(dark);

                bodyPanel.Controls.Add(activeSettingsForm);
            }

            // Hide the Dashboard content and the other pages.
            if (layout != null)
                layout.Visible = false;

            if (activeInventoryForm != null)
                activeInventoryForm.Visible = false;

            if (activeSalesForm != null)
                activeSalesForm.Visible = false;

            if (activePurchaseOrdersForm != null)
                activePurchaseOrdersForm.Visible = false;

            if (activeCustomersForm != null)
                activeCustomersForm.Visible = false;

            if (activeAiAssistantForm != null)
                activeAiAssistantForm.Visible = false;

            if (activeReportsForm != null)
                activeReportsForm.Visible = false;

            bodyPanel.Visible = true;

            if (topBar != null)
            {
                topBar.Visible = true;
                topBar.BringToFront();
            }

            activeSettingsForm.Show();
            activeSettingsForm.Visible = true;
            activeSettingsForm.BringToFront();

            SetActiveSidebarButton("Settings");

            Text = "GospelLink - Profile & Settings";
        }

        // ==========================================
        // TOP-BAR AVATAR (NEW)
        // ==========================================

        private void UpdateUserAvatar()
        {
            if (userAvatarLabel == null || userAvatarLabel.IsDisposed)
                return;

            Image photo = SettingsForm.Photo;

            if (photo != null)
            {
                userAvatarLabel.Text = "";
                userAvatarLabel.ImageAlign = ContentAlignment.MiddleCenter;
                userAvatarLabel.Image = SettingsForm.SquareCrop(photo, 34);
            }
            else
            {
                userAvatarLabel.Image = null;
                userAvatarLabel.Text = "JE";
            }
        }

        // ==========================================
        // TOP BAR
        // ==========================================

        private void BuildTopBar()
        {
            topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.White,
                Tag = "card"
            };

            

            

            Panel rightPanel = new Panel
            {
                Size = new Size(225, 50),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Tag = "card"
            };

            Label bell = new Label
            {
                Name = "notificationBell",
                Text = "🔔",
                Font = new Font("Segoe UI Emoji", 15),
                ForeColor = purple,
                Location = new Point(5, 13),
                Size = new Size(30, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            notificationMenu = new ContextMenuStrip();
            notificationMenu.Items.Add("No new notifications", null, (s, e) => { });
            notificationMenu.Items.Add(new ToolStripSeparator());
            notificationMenu.Items.Add("View all notifications", null, (s, e) =>
            {
                MessageBox.Show(
                    "You are all caught up. New system notifications will appear here.",
                    "Notifications",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            });

            bell.Click += (s, e) =>
            {
                notificationMenu.Show(bell, new Point(0, bell.Height));
            };

            Panel divider = new Panel
            {
                Location = new Point(55, 12),
                Size = new Size(1, 28),
                BackColor = Color.FromArgb(225, 228, 235)
            };

            Label avatar = new Label
            {
                Name = "userAvatar",
                Text = "JE",
                Location = new Point(70, 10),
                Size = new Size(34, 34),
                BackColor = Color.FromArgb(232, 235, 244),
                ForeColor = Color.FromArgb(55, 65, 90),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            GraphicsPath avatarPath = new GraphicsPath();
            avatarPath.AddEllipse(0, 0, 34, 34);
            avatar.Region = new Region(avatarPath);
            avatarPath.Dispose();

            // NEW: show the profile photo chosen in Settings (and keep it in sync)
            userAvatarLabel = avatar;
            SettingsForm.PhotoChanged += UpdateUserAvatar;
            Disposed += (s, e) => SettingsForm.PhotoChanged -= UpdateUserAvatar;
            UpdateUserAvatar();

            Label userName = new Label
            {
                Text = "John Eric",
                Location = new Point(112, 9),
                Size = new Size(75, 18),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 40, 55),
                Cursor = Cursors.Hand
            };

            Label userRole = new Label
            {
                Text = "Admin",
                Location = new Point(112, 27),
                Size = new Size(75, 16),
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray,
                Cursor = Cursors.Hand
            };

            Label arrow = new Label
            {
                Text = "⌄",
                Location = new Point(193, 13),
                Size = new Size(20, 25),
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            profileMenu = new ContextMenuStrip();
            profileMenu.Items.Add("Profile & Settings", null, (s, e) => ShowSettings());
            profileMenu.Items.Add(new ToolStripSeparator());
            profileMenu.Items.Add("Logout", null, (s, e) => ConfirmLogout());

            EventHandler showProfileMenu = (s, e) =>
            {
                Control clickedControl = s as Control;
                if (clickedControl != null)
                    profileMenu.Show(clickedControl, new Point(0, clickedControl.Height));
            };

            avatar.Click += showProfileMenu;
            userName.Click += showProfileMenu;
            userRole.Click += showProfileMenu;
            arrow.Click += showProfileMenu;

            rightPanel.Controls.Add(bell);
            rightPanel.Controls.Add(divider);
            rightPanel.Controls.Add(avatar);
            rightPanel.Controls.Add(userName);
            rightPanel.Controls.Add(userRole);
            rightPanel.Controls.Add(arrow);

            topBar.Controls.Add(rightPanel);

            topBar.Resize += (s, e) =>
            {
                Width = Math.Max(220, topBar.Width - 300);

                rightPanel.Location = new Point(
                    topBar.Width - rightPanel.Width - 20,
                    7
                );
            };

            bodyPanel = new Panel
            {
                BackColor = pageColor,
                AutoScroll = true
            };

            contentPanel.Controls.Add(bodyPanel);
            contentPanel.Controls.Add(topBar);

            topBar.BringToFront();

            void ResizeBody()
            {
                bodyPanel.Bounds = new Rectangle(
                    0,
                    topBar.Height,
                    contentPanel.ClientSize.Width,
                    Math.Max(0, contentPanel.ClientSize.Height - topBar.Height)
                );
            }

            contentPanel.Resize += (s, e) => ResizeBody();

            ResizeBody();

            rightPanel.Location = new Point(
                topBar.Width - rightPanel.Width - 20,
                7
            );
        }

        // ==========================================
        // MAIN BODY
        // ==========================================

        private void BuildBody()
        {
            layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = pageColor,
                Padding = new Padding(20),
                AutoSize = false,
                Height = 960
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 235));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 280));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 320));

            bodyPanel.Controls.Add(layout);

            BuildHeading();
            BuildTopSection();
            BuildMiddleSection();

            layout.Width = Math.Max(500, bodyPanel.ClientSize.Width);

            bodyPanel.Resize += (s, e) =>
            {
                layout.Width = Math.Max(500, bodyPanel.ClientSize.Width);
            };
        }

        // ==========================================
        // DASHBOARD HEADING
        // ==========================================

        private void BuildHeading()
        {
            Panel heading = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = pageColor
            };

            Label title = new Label
            {
                Text = "Dashboard",
                Location = new Point(0, 3),
                AutoSize = true,
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = textColor
            };

            Label welcome = new Label
            {
                Text = "Welcome back! Here's what's happening today.",
                Location = new Point(2, 42),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray
            };

            Label date = new Label
            {
                Name = "todayDateLabel",
                Text = "▣  " + DateTime.Now.ToString("ddd, MMM dd, yyyy"),
                Size = new Size(190, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = navy,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };

            ToolTip dateToolTip = new ToolTip();
            dateToolTip.SetToolTip(date, DateTime.Now.ToString("dddd, MMMM dd, yyyy"));

            date.Click += (s, e) =>
            {
                MessageBox.Show(
                    DateTime.Now.ToString("dddd, MMMM dd, yyyy"),
                    "Today's Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            heading.Resize += (s, e) =>
            {
                date.Location = new Point(heading.Width - date.Width, 10);
            };

            heading.Controls.Add(title);
            heading.Controls.Add(welcome);
            heading.Controls.Add(date);

            layout.Controls.Add(heading, 0, 0);
        }

        // ==========================================
        // STATISTICS AND DAILY MISSION
        // ==========================================

        private void BuildTopSection()
        {
            TableLayoutPanel top = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = pageColor,
                Padding = new Padding(0, 5, 0, 5)
            };

            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

            TableLayoutPanel stats = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = pageColor,
                Padding = new Padding(0, 0, 8, 0)
            };

            stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            stats.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            stats.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            stats.Controls.Add(CreateStatCard(
                "Total Books", "2,500", "↑ +12% vs last month",
                Color.FromArgb(153, 75, 245)), 0, 0);

            stats.Controls.Add(CreateStatCard(
                "In Stock", "2,200", "↑ +8% vs last month",
                Color.FromArgb(30, 190, 130)), 1, 0);

            stats.Controls.Add(CreateStatCard(
                "Total Sales", "₱24,750", "↑ +15% vs last month",
                Color.FromArgb(245, 165, 40)), 0, 1);

            stats.Controls.Add(CreateStatCard(
                "Customers", "850", "↑ +10% vs last month",
                Color.FromArgb(40, 155, 235)), 1, 1);

            Panel mission = CreateCard();
            mission.BackColor = Color.FromArgb(35, 27, 25);
            mission.Tag = "KeepOriginalTheme";
            mission.Margin = new Padding(8, 0, 0, 0);

            Label missionTitle = new Label
            {
                Name = "missionTitle",
                Text = "DAILY MISSION",
                Location = new Point(20, 20),
                AutoSize = true,
                ForeColor = Color.Orange,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            Label quote = new Label
            {
                Name = "missionQuote",
                Text = "\"Spread the Word, One Book at a Time.\"",
                Location = new Point(20, 65),
                Size = new Size(260, 110),
                ForeColor = Color.White,
                Font = new Font("Georgia", 17, FontStyle.Italic)
            };

            Label verse = new Label
            {
                Name = "missionVerse",
                Text = "Gospel Literature Outreach\nPhilippians 4:13",
                Location = new Point(20, 180),
                Size = new Size(260, 40),
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 8)
            };

            mission.Controls.Add(missionTitle);
            mission.Controls.Add(quote);
            mission.Controls.Add(verse);

            top.Controls.Add(stats, 0, 0);
            top.Controls.Add(mission, 1, 0);

            layout.Controls.Add(top, 0, 1);
        }

        private Panel CreateStatCard(
            string title,
            string value,
            string change,
            Color accent)
        {
            Panel card = CreateCard();
            card.Margin = new Padding(5);

            Label heading = new Label
            {
                Text = title,
                Location = new Point(15, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray
            };

            Label number = new Label
            {
                Text = value,
                Location = new Point(15, 42),
                AutoSize = true,
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = textColor
            };

            Label description = new Label
            {
                Text = change,
                Location = new Point(15, 82),
                AutoSize = true,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(25, 170, 120)
            };

            Label icon = new Label
            {
                Text = "▣",
                Location = new Point(0, 12),
                Size = new Size(30, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = accent,
                BackColor = Color.FromArgb(246, 241, 255),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Tag = "KeepOriginalTheme"
            };

            card.Controls.Add(heading);
            card.Controls.Add(number);
            card.Controls.Add(description);
            card.Controls.Add(icon);

            card.Resize += (s, e) =>
            {
                icon.Location = new Point(card.Width - 45, 12);
            };

            return card;
        }

        // ==========================================
        // SALES OVERVIEW AND RECENT ACTIVITIES
        // ==========================================

        private void BuildMiddleSection()
        {
            TableLayoutPanel middle = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = pageColor
            };

            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));

            Panel sales = CreateCard();
            sales.Margin = new Padding(0, 5, 8, 5);

            Label salesTitle = new Label
            {
                Text = "Sales Overview",
                Location = new Point(18, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = textColor
            };

            Label salesSubtitle = new Label
            {
                Text = "Weekly sales activity and revenue trends",
                Location = new Point(18, 42),
                AutoSize = true,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray
            };

            Panel chart = new Panel
            {
                Name = "salesChart",
                Location = new Point(15, 75),
                BackColor = Color.White,
                Tag = "card",
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right
            };

            chart.Paint += DrawSalesChart;

            sales.Controls.Add(salesTitle);
            sales.Controls.Add(salesSubtitle);
            sales.Controls.Add(chart);

            sales.Resize += (s, e) =>
            {
                chart.SetBounds(
                    15, 75,
                    Math.Max(100, sales.Width - 30),
                    Math.Max(100, sales.Height - 90)
                );
            };

            Panel activities = CreateCard();
            activities.Margin = new Padding(8, 5, 0, 5);

            Label activityTitle = new Label
            {
                Text = "Recent Activities",
                Location = new Point(18, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = textColor
            };

            activities.Controls.Add(activityTitle);

            AddActivity(activities, "New stock added",
                "The Purpose Driven Life", "2 mins ago", 60);

            AddActivity(activities, "New sale recorded",
                "₱850.00", "5 mins ago", 115);

            AddActivity(activities, "New customer registered",
                "Maria Santos", "10 mins ago", 170);

            middle.Controls.Add(sales, 0, 0);
            middle.Controls.Add(activities, 1, 0);

            layout.Controls.Add(middle, 0, 2);
        }

        private void AddActivity(
            Panel parent,
            string title,
            string description,
            string time,
            int y)
        {
            Label bullet = new Label
            {
                Text = "●",
                Location = new Point(18, y + 3),
                Size = new Size(20, 25),
                ForeColor = purple
            };

            Label heading = new Label
            {
                Text = title,
                Location = new Point(42, y),
                Size = new Size(190, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = textColor
            };

            Label detail = new Label
            {
                Text = description,
                Location = new Point(42, y + 21),
                Size = new Size(190, 20),
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray
            };

            Label timestamp = new Label
            {
                Text = time,
                Location = new Point(0, y),
                Size = new Size(85, 20),
                Font = new Font("Segoe UI", 7),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.TopRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            parent.Resize += (s, e) =>
            {
                timestamp.Location = new Point(parent.Width - 100, y);
            };

            parent.Controls.Add(bullet);
            parent.Controls.Add(heading);
            parent.Controls.Add(detail);
            parent.Controls.Add(timestamp);
        }

       

      

        // ==========================================
        // LOGOUT
        // ==========================================

        private void ConfirmLogout()
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                Close();
        }

        // ==========================================
        // EDIT AND DELETE
        // ==========================================

        

        // ==========================================
        // CARD DESIGN
        // ==========================================

        private Panel CreateCard()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(5),
                Tag = "card"
            };
        }

        // ==========================================
        // SALES CHART
        // ==========================================

        private void DrawSalesChart(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Panel chart = (Panel)sender;
            g.Clear(chart.BackColor);

            int left = 35;
            int top = 15;
            int width = Math.Max(100, chart.Width - 65);
            int height = Math.Max(80, chart.Height - 45);

            Color gridColor = isDarkTheme
                ? Color.FromArgb(65, 69, 90)
                : Color.FromArgb(230, 233, 240);

            Color chartTextColor = isDarkTheme
                ? Color.FromArgb(180, 185, 200)
                : Color.Gray;

            using (Pen gridPen = new Pen(gridColor))
            using (Pen linePen = new Pen(purple, 2.5f))
            using (Brush pointBrush = new SolidBrush(purple))
            using (Font smallFont = new Font("Segoe UI", 7))
            using (Brush textBrush = new SolidBrush(chartTextColor))
            {
                for (int i = 0; i < 4; i++)
                {
                    int y = top + i * height / 3;

                    g.DrawLine(gridPen, left, y, left + width, y);

                    g.DrawString(
                        (15 - i * 5) + "k",
                        smallFont,
                        textBrush,
                        0,
                        y - 7
                    );
                }

                int[] values = { 4, 4, 5, 7, 8, 10, 15 };
                Point[] points = new Point[7];

                for (int i = 0; i < 7; i++)
                {
                    int x = left + (width * i / 6);
                    int y = top + height - (values[i] * height / 16);

                    points[i] = new Point(x, y);
                }

                g.DrawLines(linePen, points);

                foreach (Point p in points)
                {
                    g.FillEllipse(pointBrush, p.X - 3, p.Y - 3, 6, 6);
                }

                string[] days =
                {
                    "Mon", "Tue", "Wed", "Thu",
                    "Fri", "Sat", "Sun"
                };

                for (int i = 0; i < days.Length; i++)
                {
                    int x = left + (width * i / 6) - 10;

                    g.DrawString(
                        days[i],
                        smallFont,
                        textBrush,
                        x,
                        top + height + 8
                    );
                }
            }
        }
    }
}