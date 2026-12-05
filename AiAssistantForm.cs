#nullable disable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GospelLink
{
    public partial class AiAssistantForm : Form
    {
        // ===================== configuration =====================
        const string DbConnectionString =
            "Server=.\\SQLEXPRESS;Database=GospelLinkDB;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=5;";

        const string Model = "openai/gpt-oss-120b";

        static readonly HttpClient Http = new HttpClient
        {
            BaseAddress = new Uri("https://api.groq.com/openai/"),
            Timeout = TimeSpan.FromSeconds(90)
        };

        static readonly Random Rng = new Random();

        static readonly JsonSerializerOptions CaseInsensitive =
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        static string _sessionKey = "";

        static string ApiKey
        {
            get
            {
                return !string.IsNullOrWhiteSpace(_sessionKey)
                    ? _sessionKey
                    : Environment.GetEnvironmentVariable("GROQ_API_KEY") ?? "";
            }
        }

        // ===================== palette =====================
        static readonly Color Navy = Color.FromArgb(24, 25, 52);
        static readonly Color Indigo = Color.FromArgb(82, 65, 235);
        static readonly Color IndigoSoft = Color.FromArgb(238, 240, 255);
        static readonly Color Background = Color.FromArgb(246, 247, 251);
        static readonly Color CardColor = Color.White;
        static readonly Color HeaderBackground = Color.FromArgb(249, 250, 252);
        static readonly Color TextColor = Color.FromArgb(35, 38, 55);
        static readonly Color Muted = Color.FromArgb(120, 125, 145);
        static readonly Color BorderColor = Color.FromArgb(225, 228, 238);
        static readonly Color Green = Color.FromArgb(16, 145, 105);
        static readonly Color GreenBackground = Color.FromArgb(230, 248, 241);
        static readonly Color Amber = Color.FromArgb(205, 104, 0);
        static readonly Color AmberBackground = Color.FromArgb(255, 247, 230);
        static readonly Color Soft = Color.FromArgb(244, 245, 249);

        static readonly Color Rose = Color.FromArgb(225, 29, 72);
        static readonly Color RoseBackground = Color.FromArgb(255, 228, 230);
        static readonly Color Violet = Color.FromArgb(124, 58, 237);
        static readonly Color DarkBubble = Color.FromArgb(20, 27, 45);
        static readonly Color Edge = Color.FromArgb(165, 180, 252);

        static Font F(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", size, style);
        }

        // ===================== SQL =====================
        const string CatalogSql = @"
        SELECT
            COALESCE(p.isbn, p.sku) AS Isbn,
            p.title AS Title,
            ISNULL(pub.publisher_name, 'Unknown Publisher') AS AuthorOrPublisher,
            ISNULL(c.name, '230 - General Theology') AS CategoryOrDewey,
            ISNULL(SUM(bi.quantity_on_hand), 0) AS TotalStock,
            ISNULL(STRING_AGG(CONCAT(b.branch_name, ' (', bi.quantity_on_hand, ')'), ', '), 'Out of Stock') AS BranchLocations,
            p.unit_price AS Price
        FROM products p
        LEFT JOIN categories c ON p.category_id = c.category_id
        LEFT JOIN publishers pub ON p.publisher_id = pub.publisher_id
        LEFT JOIN branch_inventory bi ON p.product_id = bi.product_id
        LEFT JOIN branches b ON bi.branch_id = b.branch_id
        GROUP BY p.isbn, p.sku, p.title, pub.publisher_name, c.name, p.unit_price;";

        const string ForecastSql = @"
        SELECT TOP 3
            p.title AS Title,
            df.predicted_demand AS PredictedUnits,
            ISNULL((SELECT SUM(bi.quantity_on_hand) FROM branch_inventory bi WHERE bi.product_id = p.product_id), 0) AS OnHand,
            ISNULL(df.confidence_score, 92.0) AS Confidence
        FROM demand_forecasts df
        INNER JOIN products p ON df.product_id = p.product_id
        ORDER BY df.predicted_demand DESC;";

        // ===================== models =====================
        public record CatalogBook(
            string Isbn,
            string Title,
            string Author,
            string Dewey,
            int Stock,
            string Location,
            decimal Price);

        public class AiProfile
        {
            public string Title { get; set; } = "Theological Intelligence & Merchandising Brief";
            public string Reference { get; set; } = "";
            public string ConfidenceScore { get; set; } = "97.5% Confidence Match";
            public List<string> Tags { get; set; } = new List<string>();
            public string DeweyDecimal { get; set; } = "Dewey: 230";
            public string Summary { get; set; } = "";
            public string PhysicalStock { get; set; } = "";
        }

        public class DemandForecastItem
        {
            public string Title { get; set; } = "";
            public int Predicted7DayUnits { get; set; }
            public int OnHandStock { get; set; }
            public int DaysOfCover { get; set; }
            public string SurgeBadge { get; set; } = "";
            public bool IsAtRisk { get; set; }
        }

        public class AiDemandForecastResponse
        {
            public List<AiForecastEntry> Forecasts { get; set; } =
                new List<AiForecastEntry>();
        }

        public class AiForecastEntry
        {
            public string Title { get; set; } = "";
            public int Predicted7DayUnits { get; set; }
            public int SurgePct { get; set; }
        }

        public class OpenAiChatResponse
        {
            [JsonPropertyName("choices")]
            public List<OpenAiChoice> Choices { get; set; }

            [JsonPropertyName("usage")]
            public OpenAiUsage Usage { get; set; }
        }

        public class OpenAiChoice
        {
            [JsonPropertyName("message")]
            public OpenAiMessage Message { get; set; }
        }

        public class OpenAiMessage
        {
            [JsonPropertyName("content")]
            public string Content { get; set; }
        }

        public class OpenAiUsage
        {
            [JsonPropertyName("total_tokens")]
            public int TotalTokens { get; set; }
        }

        class ChatItem
        {
            public bool IsUser;
            public string Text = "";
            public int Seq;
            public AiProfile Profile;
        }

        // ===================== session state =====================
        static readonly List<CatalogBook> Catalog = SampleBooks();

        static bool _liveSql, _loadedOnce, _busy;
        static string _sqlNote = "";
        static DateTime _lastLoad = DateTime.MinValue;

        static List<DemandForecastItem> _forecasts =
            new List<DemandForecastItem>();

        static readonly Dictionary<string, AiProfile> ForecastCache =
            new Dictionary<string, AiProfile>(StringComparer.OrdinalIgnoreCase);

        static readonly List<ChatItem> Chat = new List<ChatItem>();

        static int _querySeq = 4090, _queries, _tokens;
        static double _lastLatency;

        static string _sermonSeries = "PULPIT SERIES: UNSHAKABLE HOPE";
        static string _sermonTitle = "\"The Steadfast Love of God\"";
        static string _sermonPassage = "Romans 8:28–39";
        static string _sermonPreacher = "Rev. Marcus Thorne";

        static readonly List<(string Series, string Title, string Passage, string Preacher)> SermonBank =
            new List<(string, string, string, string)>
        {
            ("PULPIT SERIES: UNSHAKABLE HOPE", "\"The Steadfast Love of God\"", "Romans 8:28–39", "Rev. Marcus Thorne"),
            ("PULPIT SERIES: FOUNDATIONS OF GRACE", "\"Saved by Grace Through Faith\"", "Ephesians 2:1–10", "Pastor Daniel Reyes"),
            ("PULPIT SERIES: WALKING WITH CHRIST", "\"The Cost of True Discipleship\"", "Luke 9:23–27", "Rev. Samuel Cruz"),
            ("PULPIT SERIES: PSALMS OF COMFORT", "\"The Lord Is My Shepherd\"", "Psalm 23:1–6", "Pastor Caleb Mendoza"),
            ("PULPIT SERIES: COVENANT FAMILY", "\"Love That Builds the Home\"", "1 Corinthians 13:1–13", "Rev. Jonathan Lim"),
            ("PULPIT SERIES: LIGHT TO THE NATIONS", "\"Ambassadors of Reconciliation\"", "2 Corinthians 5:16–21", "Pastor Nathan Villanueva")
        };

        static List<CatalogBook> SampleBooks()
        {
            return new List<CatalogBook>
            {
                new CatalogBook("9780664220297", "Institutes of the Christian Religion (2-Vol Battles Ed.)", "John Calvin", "230.42", 14, "Main Bookstore & Annex", 3850m),
                new CatalogBook("9781433552854", "ESV Study Bible (Classic Hardcover)", "Crossway", "220.52", 18, "Aisle 1A • Foyer Display", 2450m),
                new CatalogBook("9780310337508", "The Purpose Driven Life", "Zondervan", "248.4", 300, "Aisle 2A", 650m),
                new CatalogBook("9780830848614", "Knowing God (50th Anniv.)", "IVP Academic", "231.4", 4, "Aisle 3A", 820m),
                new CatalogBook("9780060652920", "Mere Christianity", "HarperOne", "239", 12, "Aisle 3C", 395m),
                new CatalogBook("9780684815008", "The Cost of Discipleship", "Touchstone", "241", 0, "Special order", 580m),
                new CatalogBook("9780828003667", "Steps to Christ", "Pacific Press", "248.4", 150, "Aisle 1D", 180m),
                new CatalogBook("9780310230137", "Historical Theology", "Zondervan Academic", "230.09", 3, "Aisle 4A", 1980m)
            };
        }

        // ===================== UI references =====================
        Panel _content;
        FlowLayoutPanel _feed;
        TextBox _prompt;
        Button _btnAnalyze;

        Label _ctxLabel, _sermonStatus, _sermonSeriesL,
            _sermonTitleL, _sermonMetaL, _lowBadge;

        readonly Label[] _kpiV = new Label[4];
        readonly Label[] _kpiS = new Label[4];

        Panel _forecastHost, _lowHost;
        System.Windows.Forms.Timer _resizeTimer;
        int _lastFeedW;

        public AiAssistantForm()
        {
            Text = "GospelLink - AI Assistant";
            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            Dock = DockStyle.Fill;
            Font = F(9);
            BackColor = Background;

            Build();

            _resizeTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _resizeTimer.Tick += (_, _) =>
            {
                _resizeTimer.Stop();
                RenderChat();
            };

            Disposed += (_, _) =>
            {
                if (_resizeTimer != null)
                    _resizeTimer.Dispose();
            };

            Load += async (_, _) => await InitialLoadAsync();
        }

        // ===================== build =====================
        void Build()
        {
            SuspendLayout();
            BackColor = Background;

            if (_content != null)
            {
                Controls.Remove(_content);
                _content.Dispose();
            }

            _content = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Background,
                Padding = new Padding(24, 12, 24, 20)
            };

            var footer = new Label
            {
                Text = "© 2026 GospelLink ERP • Dedicated to Kingdom Stewardship and Evangelical Publishing Excellence",
                UseMnemonic = false,
                ForeColor = Muted,
                Font = F(8),
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.BottomLeft,
                BackColor = Color.Transparent
            };

            Control[] sections =
            {
                BuildTitleRow(),
                BuildKpis(),
                BuildMain(),
                footer
            };

            for (int i = sections.Length - 1; i >= 0; i--)
                _content.Controls.Add(sections[i]);

            Controls.Add(_content);

            RefreshKpi();
            RenderForecast();
            RenderLowStock();
            RenderChat();
            UpdateBusyUi();

            ResumeLayout(true);
        }

        // ===================== helpers =====================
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

            if (parent != null)
                parent.Controls.Add(label);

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

        static int TextHeight(string text, Font font, int width)
        {
            return TextRenderer.MeasureText(
                text ?? "",
                font,
                new Size(Math.Max(20, width), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + 4;
        }

        static Label Wrapped(
            string text,
            float size,
            Color color,
            FontStyle style,
            int x,
            int y,
            int width,
            Control parent)
        {
            Font font = F(size, style);

            var label = new Label
            {
                Text = text ?? "",
                UseMnemonic = false,
                AutoSize = false,
                Font = font,
                ForeColor = color,
                BackColor = Color.Transparent,
                Location = new Point(x, y),
                Size = new Size(width, TextHeight(text, font, width))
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

            button.FlatAppearance.BorderColor =
                primary ? Indigo : BorderColor;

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

        static void ClearChildren(Control parent)
        {
            while (parent.Controls.Count > 0)
            {
                Control old = parent.Controls[0];
                parent.Controls.RemoveAt(0);
                old.Dispose();
            }
        }

        static string Peso(decimal value)
        {
            return "₱" + value.ToString("N2");
        }

        bool Alive(Control control)
        {
            return control != null && !control.IsDisposed && !IsDisposed;
        }

        // ===================== title row =====================
        Control BuildTitleRow()
        {
            var row = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.Transparent
            };

            var title = Lbl(
                "Theological AI Assistant &\nCatalog Intelligence",
                15.5f,
                TextColor,
                FontStyle.Bold,
                0,
                0,
                row);

            row.Controls.Add(new PurchaseAiChip(
                "v2.4 Fine-Tuned",
                IndigoSoft,
                Indigo,
                24)
            {
                Location = new Point(title.PreferredWidth + 14, 6)
            });

            Lbl(
                "Semantic scripture search, ministry bundle generation, dead-stock clearance, and 7-day demand forecasting",
                8.8f,
                Muted,
                FontStyle.Regular,
                2,
                66,
                row);

            var newSession = Btn("+  New AI Analysis Session", true, 210, 36);
            var status = Btn("⚡  AI Engine Status", false, 170, 36);
            var key = Btn("🔑  API Key", false, 110, 36);

            newSession.Click += (_, _) =>
            {
                Chat.Clear();
                RenderChat();
            };

            status.Click += (_, _) => ShowStatus();
            key.Click += (_, _) => ShowKeyDialog();

            foreach (var button in new[] { newSession, status, key })
            {
                button.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                row.Controls.Add(button);
            }

            row.Resize += (_, _) =>
            {
                newSession.Location = new Point(row.Width - newSession.Width, 4);
                status.Location = new Point(newSession.Left - status.Width - 10, 4);
                key.Location = new Point(status.Left - key.Width - 10, 4);
            };

            return row;
        }

        // ===================== KPI row =====================
        Control BuildKpis()
        {
            var table = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 4; i++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            void Card(
                int column,
                string caption,
                string value,
                string sub,
                Color subColor,
                string glyph,
                Color iconBg,
                Color accent)
            {
                var card = new PurchaseAiCard
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(
                        column == 0 ? 0 : 6,
                        0,
                        column == 3 ? 0 : 6,
                        0)
                };

                var strip = new Panel
                {
                    Height = 3,
                    BackColor = accent,
                    Location = new Point(14, 0)
                };

                card.Controls.Add(strip);

                Lbl(caption, 7.3f, Muted, FontStyle.Bold, 16, 16, card);

                var icon = new PurchaseAiCard
                {
                    Size = new Size(30, 30),
                    Fill = iconBg,
                    Stroke = Color.Transparent,
                    Radius = 8
                };

                Lbl(glyph, 9.5f, accent, FontStyle.Bold, 6, 4, icon);
                card.Controls.Add(icon);

                _kpiV[column] = Lbl(
                    value, 17.5f, TextColor,
                    FontStyle.Bold, 14, 36, card);

                _kpiS[column] = Lbl(
                    sub, 7.8f, subColor,
                    FontStyle.Bold, 16, 80, card);

                card.Resize += (_, _) =>
                {
                    strip.Width = Math.Max(20, card.Width - 28);
                    icon.Location = new Point(
                        card.Width - icon.Width - 14,
                        14);
                };

                table.Controls.Add(card, column, 0);
            }

            Card(0, "AI ENGINE LATENCY", "Ready",
                "⚡ " + Model + " standby",
                Green, "⚡", GreenBackground, Indigo);

            Card(1, "SESSION QUERIES RUN", "0",
                "Live analyses this session",
                Indigo, "💬", IndigoSoft, Green);

            Card(2, "TOKENS CONSUMED", "0",
                "~$0.0000 est. session API cost",
                Amber, "◈", AmberBackground, Amber);

            Card(3, "SERMON CATALOG COVERAGE", "100%",
                "SQL titles indexed with Dewey",
                Muted, "📚", IndigoSoft, Violet);

            return Wrap(table, 132);
        }

        void RefreshKpi()
        {
            if (_kpiV[0] == null || _kpiV[0].IsDisposed)
                return;

            _kpiV[0].Text = _lastLatency > 0
                ? _lastLatency.ToString("0.00") + "s"
                : "Ready";

            _kpiS[0].Text = _lastLatency > 0
                ? "⚡ Groq LPU instant inference"
                : "⚡ " + Model + " standby";

            _kpiV[1].Text = _queries.ToString("N0");

            _kpiS[1].Text = _queries == 1
                ? "1 theological match executed"
                : _queries + " live analyses this session";

            _kpiV[2].Text = _tokens.ToString("N0");

            _kpiS[2].Text =
                "~$" + ((_tokens / 1000000m) * 0.40m).ToString("0.0000") +
                " est. session API cost";

            int total = Catalog.Count;
            int indexed = Catalog.Count(b => !string.IsNullOrWhiteSpace(b.Dewey));

            int percentage = total > 0
                ? (int)Math.Round(indexed * 100.0 / total)
                : 100;

            _kpiV[3].Text = percentage + "%";

            _kpiS[3].Text =
                indexed + " / " + total +
                (_liveSql ? " SQL titles indexed" : " sample titles indexed");

            if (_ctxLabel != null && !_ctxLabel.IsDisposed)
            {
                _ctxLabel.Text = _liveSql
                    ? "Active Context: Live GospelLinkDB Catalog (" +
                      Catalog.Count + " Titles) • Sunday Sermon Synced"
                    : "Active Context: Sample catalog (" +
                      Catalog.Count +
                      " Titles) — SQL Server not reachable • Sunday Sermon Synced";
            }
        }

        // ===================== main area =====================
        Control BuildMain()
        {
            var table = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };

            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var left = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 8, 8)
            };

            left.Controls.Add(BuildWorkbench());

            var right = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(8, 8, 0, 8)
            };

            right.Controls.Add(BuildLowStockCard());
            right.Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 12,
                BackColor = Color.Transparent
            });

            right.Controls.Add(BuildForecastCard());

            right.Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 12,
                BackColor = Color.Transparent
            });

            right.Controls.Add(BuildSermonCard());

            table.Controls.Add(left, 0, 0);
            table.Controls.Add(right, 1, 0);

            return Wrap(table, 900);
        }

        // ===================== workbench =====================
        Control BuildWorkbench()
        {
            var card = new PurchaseAiCard { Dock = DockStyle.Fill };

            Lbl(
                "✨ Theological Query & Literature Intelligence Workbench",
                10.5f,
                TextColor,
                FontStyle.Bold,
                22,
                18,
                card);

            _ctxLabel = Lbl(
                "",
                8,
                Muted,
                FontStyle.Regular,
                24,
                42,
                card);

            var tasks = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            tasks.Controls.Add(new Label
            {
                Text = "⚡ Quick Tasks:",
                UseMnemonic = false,
                Font = F(8, FontStyle.Bold),
                ForeColor = Muted,
                BackColor = Color.Transparent,
                AutoSize = true,
                Margin = new Padding(0, 8, 6, 0)
            });

            var quickTasks = new[]
            {
                ("📋 Audit Full SQL Inventory",
                    "What books do we currently have in inventory? List all titles with their publisher, price, and exact branch stock."),

                ("🎁 Small-Group & Ministry Bundles",
                    "Using only books in our live SQL inventory, build 3 recommended book bundles (New Believers, Youth Ministry, and Marriage/Family) with exact branch stock and bundle pricing."),

                ("💰 Dead-Stock & Clearance Advisor",
                    "Identify slow-moving or overstocked titles in our live SQL inventory and recommend bundle discounts, foyer displays, or inter-branch transfers to clear shelf space."),

                ("📊 7-Day Restock & Surge Forecast",
                    "Analyze our live SQL Server inventory, flag low-stock and out-of-stock titles, and forecast 7-day restock quantities across branches.")
            };

            foreach (var (label, prompt) in quickTasks)
            {
                var chip = new Button
                {
                    Text = label,
                    UseMnemonic = false,
                    AutoSize = true,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = IndigoSoft,
                    ForeColor = Indigo,
                    Font = F(7.8f, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0, 3, 6, 4)
                };

                chip.FlatAppearance.BorderColor = Edge;

                string selectedPrompt = prompt;
                chip.Click += async (_, _) =>
                    await SendQueryAsync(selectedPrompt);

                tasks.Controls.Add(chip);
            }

            card.Controls.Add(tasks);

            var well = new PurchaseAiCard
            {
                Radius = 10,
                Fill = HeaderBackground
            };

            _feed = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = HeaderBackground,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(6, 8, 6, 8)
            };

            well.Padding = new Padding(8);
            well.Controls.Add(_feed);
            card.Controls.Add(well);

            _lastFeedW = 0;

            _feed.SizeChanged += (_, _) =>
            {
                int width = _feed.ClientSize.Width;

                if (Math.Abs(width - _lastFeedW) > 12 &&
                    _resizeTimer != null)
                {
                    _resizeTimer.Stop();
                    _resizeTimer.Start();
                }
            };

            var bar = new PurchaseAiCard
            {
                Radius = 10,
                Stroke = Indigo
            };

            _prompt = new TextBox
            {
                PlaceholderText = "Ask TheologyLLM to audit stock, build ministry bundles, or forecast demand...",
                BorderStyle = BorderStyle.None,
                BackColor = CardColor,
                ForeColor = TextColor,
                Font = F(10),
                Location = new Point(14, 14)
            };

            _prompt.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await SubmitPromptAsync();
                }
            };

            _btnAnalyze = Btn("Analyze ➤", true, 118, 36);
            _btnAnalyze.Click += async (_, _) => await SubmitPromptAsync();

            bar.Controls.Add(_prompt);
            bar.Controls.Add(_btnAnalyze);
            card.Controls.Add(bar);

            card.Resize += (_, _) =>
            {
                int width = Math.Max(200, card.Width - 44);
                int taskHeight = tasks.GetPreferredSize(new Size(width, 0)).Height;

                tasks.SetBounds(22, 68, width, taskHeight);

                int wellTop = 68 + taskHeight + 6;

                well.SetBounds(
                    22,
                    wellTop,
                    width,
                    Math.Max(100, card.Height - wellTop - 82));

                bar.SetBounds(22, card.Height - 70, width, 52);

                _prompt.Width = Math.Max(100, bar.Width - 14 - 118 - 20);
                _prompt.Top = (bar.Height - _prompt.Height) / 2;

                _btnAnalyze.Location =
                    new Point(bar.Width - _btnAnalyze.Width - 8, 8);
            };

            return card;
        }

        async Task SubmitPromptAsync()
        {
            if (_prompt == null)
                return;

            string query = _prompt.Text.Trim();

            if (query.Length == 0)
                return;

            _prompt.Clear();
            await SendQueryAsync(query);
        }

        void UpdateBusyUi()
        {
            if (!Alive(_btnAnalyze))
                return;

            _btnAnalyze.Enabled = !_busy;
            _btnAnalyze.Text = _busy ? "Analyzing..." : "Analyze ➤";
        }

        // ===================== chat rendering =====================
        int FeedRowWidth()
        {
            return Math.Max(
                360,
                _feed.ClientSize.Width -
                _feed.Padding.Horizontal -
                SystemInformation.VerticalScrollBarWidth -
                4);
        }

        void RenderChat()
        {
            if (!Alive(_feed))
                return;

            _lastFeedW = _feed.ClientSize.Width;

            _feed.SuspendLayout();
            ClearChildren(_feed);

            int width = FeedRowWidth();

            if (Chat.Count == 0)
                _feed.Controls.Add(MakeAiRow(WelcomeProfile(), width));

            foreach (ChatItem item in Chat)
            {
                _feed.Controls.Add(
                    item.IsUser
                        ? MakeUserRow(item, width)
                        : MakeAiRow(item.Profile, width));
            }

            _feed.ResumeLayout(true);
            ScrollFeedToEnd();
        }

        void ScrollFeedToEnd()
        {
            if (Alive(_feed) && _feed.Controls.Count > 0)
            {
                _feed.ScrollControlIntoView(
                    _feed.Controls[_feed.Controls.Count - 1]);
            }
        }

        void AddUserBubble(string text)
        {
            _querySeq++;

            var item = new ChatItem
            {
                IsUser = true,
                Text = text,
                Seq = _querySeq
            };

            Chat.Add(item);

            if (!Alive(_feed))
                return;

            if (Chat.Count == 1)
            {
                RenderChat();
                return;
            }

            _feed.Controls.Add(MakeUserRow(item, FeedRowWidth()));
            ScrollFeedToEnd();
        }

        void AddProfile(AiProfile profile)
        {
            var item = new ChatItem
            {
                IsUser = false,
                Profile = profile
            };

            Chat.Add(item);

            if (!Alive(_feed))
                return;

            if (Chat.Count == 1)
            {
                RenderChat();
                return;
            }

            _feed.Controls.Add(MakeAiRow(profile, FeedRowWidth()));
            ScrollFeedToEnd();
        }

        Control MakeUserRow(ChatItem item, int rowWidth)
        {
            int avatar = 30;
            int gap = 10;
            int bubbleWidth = rowWidth - avatar - gap - 16;

            var row = new Panel
            {
                Width = rowWidth,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 4, 0, 10)
            };

            var bubble = new PurchaseAiCard
            {
                Width = bubbleWidth,
                Location = new Point(16, 0),
                Fill = DarkBubble,
                Stroke = Color.Transparent,
                Radius = 12
            };

            Lbl(
                "Administrator Session • Query #AI-" + item.Seq + "   •   Just now",
                7.3f,
                Color.FromArgb(148, 163, 184),
                FontStyle.Regular,
                14,
                10,
                bubble);

            Label query = Wrapped(
                item.Text,
                9f,
                Color.White,
                FontStyle.Bold,
                14,
                28,
                bubbleWidth - 28,
                bubble);

            bubble.Height = query.Bottom + 14;

            var badge = new PurchaseAiCard
            {
                Size = new Size(avatar, avatar),
                Location = new Point(16 + bubbleWidth + gap, 4),
                Fill = IndigoSoft,
                Stroke = Indigo,
                Radius = 15
            };

            var initials = Lbl(
                "JE",
                8,
                Indigo,
                FontStyle.Bold,
                0,
                0,
                badge);

            initials.Location = new Point(
                (avatar - initials.PreferredWidth) / 2,
                (avatar - initials.PreferredHeight) / 2);

            row.Controls.Add(bubble);
            row.Controls.Add(badge);

            row.Height = Math.Max(bubble.Height, avatar + 6);

            return row;
        }

        Control MakeAiRow(AiProfile profile, int rowWidth)
        {
            if (profile == null)
            {
                profile = new AiProfile
                {
                    Title = "No response",
                    Summary = "The AI engine returned an empty answer."
                };
            }

            int iconSize = 30;
            int gap = 10;
            int cardWidth = rowWidth - iconSize - gap - 4;
            int inner = cardWidth - 32;

            var row = new Panel
            {
                Width = rowWidth,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 4, 0, 12)
            };

            var icon = new PurchaseAiCard
            {
                Size = new Size(iconSize, iconSize),
                Location = new Point(2, 4),
                Fill = Indigo,
                Stroke = Color.Transparent,
                Radius = 8
            };

            Lbl("✨", 10, Color.White, FontStyle.Regular, 6, 5, icon);

            var card = new PurchaseAiCard
            {
                Width = cardWidth,
                Location = new Point(iconSize + gap, 0)
            };

            int y = 16;

            Label title = Wrapped(
                profile.Title,
                10.5f,
                TextColor,
                FontStyle.Bold,
                16,
                y,
                inner,
                card);

            y = title.Bottom + 2;

            if (!string.IsNullOrWhiteSpace(profile.Reference))
            {
                Label reference = Wrapped(
                    profile.Reference,
                    8f,
                    Muted,
                    FontStyle.Regular,
                    16,
                    y,
                    inner,
                    card);

                y = reference.Bottom + 6;
            }
            else
            {
                y += 6;
            }

            string score = profile.ConfidenceScore ?? "";
            bool warning = score.StartsWith("⚠");

            card.Controls.Add(new PurchaseAiChip(
                score,
                warning ? AmberBackground : GreenBackground,
                warning ? Amber : Green,
                22)
            {
                Location = new Point(16, y)
            });

            y += 32;

            var chips = new List<PurchaseAiChip>();

            if (profile.Tags != null)
            {
                foreach (string tag in profile.Tags.Where(
                    x => !string.IsNullOrWhiteSpace(x)))
                {
                    chips.Add(new PurchaseAiChip(
                        tag,
                        IndigoSoft,
                        Indigo,
                        22));
                }
            }

            if (!string.IsNullOrWhiteSpace(profile.DeweyDecimal))
            {
                chips.Add(new PurchaseAiChip(
                    profile.DeweyDecimal,
                    Soft,
                    TextColor,
                    22));
            }

            if (chips.Count > 0)
            {
                int x = 16;

                Label tagLabel = Lbl(
                    "Theological Tags:",
                    8,
                    Muted,
                    FontStyle.Bold,
                    x,
                    y + 3,
                    card);

                x += tagLabel.PreferredWidth + 8;

                foreach (PurchaseAiChip chip in chips)
                {
                    if (x + chip.Width > 16 + inner && x > 16)
                    {
                        x = 16;
                        y += 28;
                    }

                    chip.Location = new Point(x, y);
                    card.Controls.Add(chip);
                    x += chip.Width + 6;
                }

                y += 34;
            }

            Label summary = Wrapped(
                profile.Summary,
                9.2f,
                TextColor,
                FontStyle.Regular,
                16,
                y,
                inner,
                card);

            y = summary.Bottom + 12;

            if (!string.IsNullOrWhiteSpace(profile.PhysicalStock))
            {
                string stockText =
                    "📦 Physical Stock & Action Plan:\n" +
                    profile.PhysicalStock;

                Font font = F(8.3f, FontStyle.Bold);

                var stock = new Label
                {
                    Text = stockText,
                    UseMnemonic = false,
                    AutoSize = false,
                    Font = font,
                    ForeColor = Green,
                    BackColor = GreenBackground,
                    Padding = new Padding(10, 8, 10, 8),
                    Location = new Point(16, y),
                    Size = new Size(
                        inner,
                        TextHeight(stockText, font, inner - 20) + 20)
                };

                card.Controls.Add(stock);
                y = stock.Bottom + 4;
            }

            card.Height = y + 14;

            row.Controls.Add(icon);
            row.Controls.Add(card);
            row.Height = card.Height;

            return row;
        }

        AiProfile WelcomeProfile()
        {
            int low = Catalog.Count(b => b.Stock <= 5);

            return new AiProfile
            {
                Title = "TheologyLLM is ready",
                Reference =
                    (_liveSql ? "Live GospelLinkDB catalog" : "Sample catalog (SQL Server not reachable)") +
                    " • " + Catalog.Count + " titles",

                ConfidenceScore = "Ready",

                Tags = new List<string>
                {
                    "Scripture search",
                    "Ministry bundles",
                    "Dead-stock advisor",
                    "7-day forecast"
                },

                DeweyDecimal = "Dewey: 200–290",

                Summary =
                    "Ask me to audit stock, build small-group or ministry bundles, clear slow-moving titles, or forecast demand around Sunday's sermon. Pick a quick task above or type your own question below.",

                PhysicalStock =
                    Catalog.Count + " titles loaded • " +
                    low + " low-stock alert" +
                    (low == 1 ? "" : "s") + "."
            };
        }

        AiProfile NoteProfile(
            string title,
            string reference,
            string badge,
            string summary,
            string action)
        {
            return new AiProfile
            {
                Title = title,
                Reference = reference,
                ConfidenceScore = badge,
                Tags = new List<string>(),
                DeweyDecimal = "",
                Summary = summary,
                PhysicalStock = action
            };
        }

        // ===================== AI query =====================
        async Task SendQueryAsync(
            string query,
            string cacheKey = null,
            bool skipUserBubble = false)
        {
            query = (query ?? "").Trim();

            if (query.Length == 0 || _busy)
                return;

            _busy = true;
            UpdateBusyUi();

            if (!skipUserBubble)
                AddUserBubble(query);

            var stopwatch = Stopwatch.StartNew();

            try
            {
                if (string.IsNullOrWhiteSpace(ApiKey))
                {
                    AddProfile(NoteProfile(
                        "AI engine is not configured",
                        "Missing Groq API key",
                        "⚠ Action needed",
                        "TheologyLLM needs a Groq API key to answer.\n" +
                        "1. Create a key at console.groq.com.\n" +
                        "2. Click the \"API Key\" button at the top of this page and paste it (valid for this session), or set the GROQ_API_KEY environment variable and restart the app.",
                        "Tip: keep the key out of source code and version control."));

                    return;
                }

                await EnsureCatalogAsync(false);

                string inventoryContext = JsonSerializer.Serialize(Catalog);

                string sample = _liveSql
                    ? ""
                    : " (NOTE: SQL Server was unreachable, so this is the built-in sample catalog.)";

                var requestBody = new
                {
                    model = Model,
                    reasoning_effort = "low",
                    response_format = new { type = "json_object" },
                    messages = new[]
                    {
                        new
                        {
                            role = "system",
                            content =
                                "You are TheologyLLM inside GospelLink, a Christian Bookstore ERP. Here is the COMPLETE live SQL Server inventory (" +
                                Catalog.Count + " total titles)" + sample + ": " +
                                inventoryContext + ". " +
                                "When listing multiple books or bundles, format EACH item on its own separate line using newline characters (\\n) so they are easy to read apart—never combine multiple items into one paragraph. " +
                                "Respond ONLY with a valid JSON object matching this exact schema: " +
                                "{ " +
                                "\"Title\": \"Theological Intelligence & Merchandising Brief\", " +
                                "\"Reference\": \"Full Store Inventory (" + Catalog.Count + " Titles) or Specific Book Title\", " +
                                "\"ConfidenceScore\": \"98.5% Live SQL Match\", " +
                                "\"Tags\": [\"Tag1\", \"Tag2\", \"Tag3\"], " +
                                "\"DeweyDecimal\": \"Dewey: 200-260\", " +
                                "\"Summary\": \"Put each matching book, bundle, or recommendation on its own line with a number, e.g.:\\n1. Item Name — Price — Clear insight.\\n2. Next Item...\", " +
                                "\"PhysicalStock\": \"Put each item's branch stock & action advice on its own line, e.g.:\\n• Book Title: 25 in stock (Victory Fort Book Table)\\n• Next Book: 0 (Special Order)\" " +
                                "}"
                        },
                        new
                        {
                            role = "user",
                            content = query
                        }
                    },
                    temperature = 0.3,
                    max_tokens = 2048
                };

                var (ok, raw) = await PostChatAsync(requestBody);
                stopwatch.Stop();

                if (!ok)
                {
                    AddProfile(NoteProfile(
                        "AI engine error",
                        "Groq API request failed",
                        "⚠ Not completed",
                        "The request was not accepted by the AI service.",
                        raw.Length > 600 ? raw.Substring(0, 600) + "…" : raw));

                    return;
                }

                OpenAiChatResponse result =
                    JsonSerializer.Deserialize<OpenAiChatResponse>(raw);

                string content =
                    result != null &&
                    result.Choices != null &&
                    result.Choices.Count > 0 &&
                    result.Choices[0].Message != null
                        ? result.Choices[0].Message.Content
                        : "{}";

                _lastLatency = stopwatch.Elapsed.TotalSeconds;
                _queries++;

                _tokens += result != null && result.Usage != null
                    ? result.Usage.TotalTokens
                    : 0;

                RefreshKpi();

                AiProfile profile;

                try
                {
                    profile = JsonSerializer.Deserialize<AiProfile>(
                        content,
                        CaseInsensitive);
                }
                catch (JsonException)
                {
                    profile = NoteProfile(
                        "Theological Intelligence & Merchandising Brief",
                        "Unstructured answer",
                        "⚠ Unformatted reply",
                        content,
                        "");
                }

                if (profile != null)
                {
                    if (!string.IsNullOrWhiteSpace(cacheKey))
                        ForecastCache[cacheKey] = profile;

                    AddProfile(profile);
                }
            }
            catch (Exception ex)
            {
                AddProfile(NoteProfile(
                    "AI connection error",
                    "Could not reach the AI service",
                    "⚠ Not completed",
                    ex.Message,
                    "Check your internet connection and API key, then try again."));
            }
            finally
            {
                _busy = false;
                UpdateBusyUi();
            }
        }

        static async Task<(bool ok, string raw)> PostChatAsync(object body)
        {
            using (var request = new HttpRequestMessage(
                HttpMethod.Post,
                "v1/chat/completions"))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", ApiKey);

                request.Content = new StringContent(
                    JsonSerializer.Serialize(body),
                    Encoding.UTF8,
                    "application/json");

                using (HttpResponseMessage response =
                    await Http.SendAsync(request))
                {
                    string raw = await response.Content.ReadAsStringAsync();

                    return (response.IsSuccessStatusCode, raw);
                }
            }
        }

        // ===================== SQL Server =====================
        async Task InitialLoadAsync()
        {
            try
            {
                if (!_loadedOnce)
                {
                    _loadedOnce = true;
                    await EnsureCatalogAsync(true);
                }

                if (IsDisposed)
                    return;

                RefreshKpi();
                RenderForecast();
                RenderLowStock();

                if (Chat.Count == 0)
                    RenderChat();
            }
            catch (Exception ex)
            {
                _sqlNote = ex.Message;
            }
        }

        static async Task EnsureCatalogAsync(bool force)
        {
            if (!force &&
                (DateTime.UtcNow - _lastLoad).TotalSeconds < 30)
                return;

            _lastLoad = DateTime.UtcNow;

            await TryLoadCatalogAsync();
            await LoadForecastsAsync();
        }

        static async Task TryLoadCatalogAsync()
        {
            try
            {
                var books = new List<CatalogBook>();

                using (var connection = new SqlConnection(DbConnectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand(CatalogSql, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            books.Add(new CatalogBook(
                                Convert.ToString(reader["Isbn"]) ?? "",
                                Convert.ToString(reader["Title"]) ?? "",
                                Convert.ToString(reader["AuthorOrPublisher"]) ?? "",
                                Convert.ToString(reader["CategoryOrDewey"]) ?? "230",
                                Convert.ToInt32(reader["TotalStock"]),
                                Convert.ToString(reader["BranchLocations"]) ?? "Main Branch",
                                Convert.ToDecimal(reader["Price"])));
                        }
                    }
                }

                if (books.Count > 0)
                {
                    Catalog.Clear();
                    Catalog.AddRange(books);

                    _liveSql = true;
                    _sqlNote = "";
                }
            }
            catch (Exception ex)
            {
                _sqlNote = ex.Message;

                if (!_liveSql && Catalog.Count == 0)
                    Catalog.AddRange(SampleBooks());
            }
        }

        static async Task LoadForecastsAsync()
        {
            var items = new List<DemandForecastItem>();

            try
            {
                using (var connection = new SqlConnection(DbConnectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand(ForecastSql, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            string title =
                                Convert.ToString(reader["Title"]) ?? "";

                            int predicted =
                                Convert.ToInt32(reader["PredictedUnits"]);

                            int stock =
                                Convert.ToInt32(reader["OnHand"]);

                            int cover = stock <= 0
                                ? 0
                                : predicted > 0
                                    ? Math.Max(1, (int)Math.Round(stock * 7.0 / predicted))
                                    : 14;

                            int surge = Math.Max(
                                15,
                                Math.Min(75, predicted * 4 + 12));

                            items.Add(new DemandForecastItem
                            {
                                Title = title,
                                Predicted7DayUnits = predicted,
                                OnHandStock = stock,
                                DaysOfCover = cover,
                                SurgeBadge = "+" + surge + "% Surge • " +
                                             predicted + " units/wk",
                                IsAtRisk = stock < predicted
                            });
                        }
                    }
                }
            }
            catch
            {
                // Use the local catalog fallback below.
            }

            if (items.Count == 0 && Catalog.Count > 0)
            {
                int[] samples = { 48, 36, 29 };

                List<CatalogBook> top =
                    Catalog.OrderBy(b => b.Stock).Take(3).ToList();

                for (int i = 0; i < top.Count; i++)
                {
                    CatalogBook book = top[i];

                    int predicted = Math.Max(6, book.Stock + 6);

                    int cover = book.Stock <= 0
                        ? 0
                        : Math.Max(
                            1,
                            (int)Math.Round(book.Stock * 7.0 / predicted));

                    items.Add(new DemandForecastItem
                    {
                        Title = book.Title,
                        Predicted7DayUnits = predicted,
                        OnHandStock = book.Stock,
                        DaysOfCover = cover,
                        SurgeBadge = "+" + samples[i] + "% Surge • " +
                                     predicted + " units/wk",
                        IsAtRisk = book.Stock < predicted
                    });
                }
            }

            _forecasts = items;
        }

        // ===================== sermon card =====================
        Control BuildSermonCard()
        {
            var card = new PurchaseAiCard
            {
                Dock = DockStyle.Top,
                Height = 156,
                Fill = Navy,
                Stroke = Color.Transparent,
                Radius = 12
            };

            _sermonStatus = Lbl(
                "●  Sunday Sermon AI Match",
                8.5f,
                Color.FromArgb(52, 211, 153),
                FontStyle.Bold,
                16,
                14,
                card);

            var shuffle = new Button
            {
                Text = "🎲",
                Size = new Size(30, 26),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = F(8, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            shuffle.FlatAppearance.BorderSize = 0;
            shuffle.Click += async (_, _) => await RandomizeSermonAsync();

            var match = new Button
            {
                Text = "✎ Match Sermon",
                Size = new Size(116, 26),
                FlatStyle = FlatStyle.Flat,
                BackColor = Indigo,
                ForeColor = Color.White,
                Font = F(7.6f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            match.FlatAppearance.BorderSize = 0;
            match.Click += async (_, _) => await PromptAndMatchSermonAsync();

            card.Controls.Add(shuffle);
            card.Controls.Add(match);

            _sermonSeriesL = Ellipsis(
                _sermonSeries, 7f,
                Color.FromArgb(148, 163, 184),
                FontStyle.Bold, 16, 44, card);

            _sermonTitleL = Ellipsis(
                _sermonTitle, 10.8f,
                Color.White,
                FontStyle.Bold, 16, 62, card);

            _sermonMetaL = new Label
            {
                Text = "📖 Passage: " + _sermonPassage +
                       "\nPreacher: " + _sermonPreacher +
                       "   |   Synced with Sanctuary",
                UseMnemonic = false,
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = F(7.8f),
                BackColor = Color.Transparent,
                AutoSize = false,
                Location = new Point(16, 94),
                Size = new Size(300, 40)
            };

            card.Controls.Add(_sermonMetaL);

            card.Resize += (_, _) =>
            {
                match.Location = new Point(
                    card.Width - match.Width - 14,
                    11);

                shuffle.Location = new Point(
                    match.Left - shuffle.Width - 6,
                    11);

                _sermonSeriesL.Width = Math.Max(40, card.Width - 32);
                _sermonTitleL.Width = Math.Max(40, card.Width - 32);
                _sermonMetaL.Width = Math.Max(40, card.Width - 32);
            };

            return card;
        }

        // ===================== forecast card =====================
        Control BuildForecastCard()
        {
            var card = new PurchaseAiCard
            {
                Dock = DockStyle.Top,
                Height = 336
            };

            Lbl(
                "📊 AI DEMAND FORECAST (NEXT 7 DAYS):",
                7.6f,
                Muted,
                FontStyle.Bold,
                16,
                14,
                card);

            _forecastHost = new Panel
            {
                Location = new Point(14, 40),
                Height = 240,
                BackColor = Color.Transparent
            };

            card.Controls.Add(_forecastHost);

            var run = new Button
            {
                Text = "✨ Run Full 7-Day AI Demand Forecast",
                FlatStyle = FlatStyle.Flat,
                BackColor = IndigoSoft,
                ForeColor = Indigo,
                Font = F(8.2f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Height = 34
            };

            run.FlatAppearance.BorderColor = Edge;

            run.Click += async (_, _) =>
                await SendQueryAsync(
                    "Analyze our live SQL inventory and predict 7-day demand surges driven by Sunday's sermon (" +
                    _sermonPassage +
                    ") and current branch stock levels.");

            card.Controls.Add(run);

            card.Resize += (_, _) =>
            {
                _forecastHost.Width = Math.Max(100, card.Width - 28);

                run.SetBounds(
                    14,
                    card.Height - 50,
                    Math.Max(100, card.Width - 28),
                    34);
            };

            return card;
        }

        // ===================== low-stock card =====================
        Control BuildLowStockCard()
        {
            var card = new PurchaseAiCard
            {
                Dock = DockStyle.Top,
                Height = 340
            };

            Lbl(
                "⚠ Live Low-Stock & Restock Advisor",
                9.5f,
                TextColor,
                FontStyle.Bold,
                16,
                14,
                card);

            _lowBadge = Lbl(
                " 0 Alerts ",
                7.5f,
                Rose,
                FontStyle.Bold,
                0,
                16,
                card);

            _lowBadge.BackColor = RoseBackground;

            var hint = Wrapped(
                "Real-time SQL Server threshold monitor flagging titles with 5 or fewer copies across branches.",
                7.6f,
                Muted,
                FontStyle.Regular,
                16,
                38,
                300,
                card);

            _lowHost = new Panel
            {
                Location = new Point(14, 78),
                Height = 200,
                BackColor = Color.Transparent
            };

            card.Controls.Add(_lowHost);

            var restock = new Button
            {
                Text = "✨ Generate AI Restock Order Brief",
                FlatStyle = FlatStyle.Flat,
                BackColor = IndigoSoft,
                ForeColor = Indigo,
                Font = F(8.2f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            restock.FlatAppearance.BorderColor = Edge;

            restock.Click += async (_, _) =>
                await SendQueryAsync(
                    "Analyze all books in our SQL Server inventory with 5 or fewer copies in stock (including out-of-stock special order titles) and recommend priority restock quantities.");

            card.Controls.Add(restock);

            card.Resize += (_, _) =>
            {
                _lowBadge.Left = card.Width - _lowBadge.Width - 16;

                hint.Width = Math.Max(100, card.Width - 32);
                _lowHost.Width = Math.Max(100, card.Width - 28);

                restock.SetBounds(
                    14,
                    card.Height - 48,
                    Math.Max(100, card.Width - 28),
                    32);
            };

            return card;
        }

        void RenderForecast()
        {
            if (!Alive(_forecastHost))
                return;

            _forecastHost.SuspendLayout();
            ClearChildren(_forecastHost);

            List<DemandForecastItem> items =
                _forecasts.Take(3).ToList();

            if (items.Count == 0)
            {
                Lbl(
                    "Loading forecast…",
                    8.5f,
                    Muted,
                    FontStyle.Regular,
                    4,
                    8,
                    _forecastHost);
            }

            for (int i = items.Count - 1; i >= 0; i--)
            {
                _forecastHost.Controls.Add(ForecastRow(items[i]));

                if (i > 0)
                {
                    _forecastHost.Controls.Add(new Panel
                    {
                        Dock = DockStyle.Top,
                        Height = 6,
                        BackColor = Color.Transparent
                    });
                }
            }

            _forecastHost.ResumeLayout(true);
        }

        Control ForecastRow(DemandForecastItem item)
        {
            var row = new PurchaseAiCard
            {
                Dock = DockStyle.Top,
                Height = 72,
                Radius = 8,
                Fill = HeaderBackground
            };

            var cover = new PurchaseAiCard
            {
                Size = new Size(42, 56),
                Location = new Point(8, 8),
                Fill = DarkBubble,
                Stroke = Color.Transparent,
                Radius = 6
            };

            string shortCover = item.Title.Length > 12
                ? item.Title.Substring(0, 12) + "…"
                : item.Title;

            cover.Controls.Add(new Label
            {
                Text = shortCover,
                UseMnemonic = false,
                ForeColor = Color.White,
                Font = F(6.5f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            row.Controls.Add(cover);

            string sub = item.OnHandStock <= 0
                ? "Out of stock (0d cover)"
                : item.OnHandStock + " on hand • ~" +
                  item.DaysOfCover + "d stock cover";

            Label title = Ellipsis(
                item.Title, 8.5f, TextColor,
                FontStyle.Bold, 58, 6, row);

            Label subLabel = Ellipsis(
                sub, 7.2f, Muted,
                FontStyle.Regular, 58, 26, row);

            row.Controls.Add(new PurchaseAiChip(
                item.SurgeBadge,
                item.IsAtRisk ? AmberBackground : GreenBackground,
                item.IsAtRisk ? Amber : Green,
                20)
            {
                Location = new Point(58, 46)
            });

            var button = new Button
            {
                Text = "✨ Forecast",
                Size = new Size(84, 24),
                FlatStyle = FlatStyle.Flat,
                BackColor = CardColor,
                ForeColor = Indigo,
                Font = F(7.3f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderColor = Edge;
            button.Click += async (_, _) => await InspectForecastAsync(item);

            row.Controls.Add(button);

            row.Resize += (_, _) =>
            {
                button.Location = new Point(
                    row.Width - button.Width - 8,
                    42);

                title.Width = Math.Max(40, row.Width - 66);
                subLabel.Width = Math.Max(40, row.Width - 66);
            };

            return row;
        }

        async Task InspectForecastAsync(DemandForecastItem item)
        {
            string cover = item.OnHandStock <= 0
                ? "0 days of stock cover (currently out of stock)"
                : item.DaysOfCover == 1
                    ? "1 day of stock cover"
                    : item.DaysOfCover + " days of stock cover";

            string prompt =
                "Provide a 7-day AI demand forecast and restock recommendation for \"" +
                item.Title +
                "\" (Current stock: " + item.OnHandStock +
                ", Predicted 7-day demand: " + item.Predicted7DayUnits +
                " units, " + cover +
                ", Sunday sermon context: " + _sermonPassage + ").";

            AiProfile cached;

            if (ForecastCache.TryGetValue(item.Title, out cached))
            {
                AddUserBubble(prompt);
                AddProfile(cached);
                return;
            }

            await SendQueryAsync(prompt, item.Title, false);
        }

        void RenderLowStock()
        {
            if (!Alive(_lowHost))
                return;

            _lowHost.SuspendLayout();
            ClearChildren(_lowHost);

            List<CatalogBook> low = Catalog
                .Where(b => b.Stock <= 5)
                .OrderBy(b => b.Stock)
                .Take(3)
                .ToList();

            int totalLow = Catalog.Count(b => b.Stock <= 5);

            if (Alive(_lowBadge))
            {
                _lowBadge.Text = " " + totalLow + " Alerts ";

                if (_lowBadge.Parent != null)
                {
                    _lowBadge.Left =
                        _lowBadge.Parent.Width - _lowBadge.Width - 16;
                }
            }

            if (low.Count == 0)
            {
                Lbl(
                    "✔ All catalog titles are sufficiently stocked (> 5 copies).",
                    8.5f,
                    Green,
                    FontStyle.Bold,
                    2,
                    12,
                    _lowHost);

                _lowHost.ResumeLayout(true);
                return;
            }

            for (int i = low.Count - 1; i >= 0; i--)
            {
                _lowHost.Controls.Add(LowStockRow(low[i]));

                if (i > 0)
                {
                    _lowHost.Controls.Add(new Panel
                    {
                        Dock = DockStyle.Top,
                        Height = 4,
                        BackColor = Color.Transparent
                    });
                }
            }

            _lowHost.ResumeLayout(true);
        }

        Control LowStockRow(CatalogBook book)
        {
            var row = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.Transparent
            };

            bool isOut = book.Stock == 0;

            Color status = isOut ? Rose : Amber;

            string statusText = isOut
                ? "0 Left • Special Order Only"
                : book.Stock + " Left • Re-Order Soon";

            Label title = Ellipsis(
                book.Title,
                8.5f,
                TextColor,
                FontStyle.Bold,
                2,
                0,
                row);

            Label price = Lbl(
                Peso(book.Price),
                8,
                Muted,
                FontStyle.Bold,
                0,
                0,
                row);

            Label meta = Ellipsis(
                book.Author + " • " + book.Location,
                7.2f,
                Muted,
                FontStyle.Regular,
                2,
                19,
                row);

            var track = new Panel
            {
                Height = 6,
                BackColor = BorderColor,
                Location = new Point(2, 40)
            };

            var fill = new Panel
            {
                Height = 6,
                BackColor = status,
                Dock = DockStyle.Left
            };

            track.Controls.Add(fill);
            row.Controls.Add(track);

            Lbl(
                statusText,
                7.2f,
                status,
                FontStyle.Bold,
                2,
                47,
                row);

            row.Resize += (_, _) =>
            {
                price.Left = row.Width - price.Width - 2;

                title.Width = Math.Max(40, price.Left - 8);
                meta.Width = Math.Max(40, row.Width - 6);
                track.Width = Math.Max(40, row.Width - 6);

                fill.Width = isOut
                    ? 14
                    : Math.Min(
                        track.Width,
                        (int)(track.Width * (book.Stock / 20.0)));
            };

            return row;
        }

        // ===================== sermon matching =====================
        void SetSermonStatus(string text, Color color)
        {
            if (Alive(_sermonStatus))
            {
                _sermonStatus.Text = text;
                _sermonStatus.ForeColor = color;
            }
        }

        void RefreshSermonLabels(string tail)
        {
            if (Alive(_sermonSeriesL))
                _sermonSeriesL.Text = _sermonSeries;

            if (Alive(_sermonTitleL))
                _sermonTitleL.Text = _sermonTitle;

            if (Alive(_sermonMetaL))
            {
                _sermonMetaL.Text =
                    "📖 Passage: " + _sermonPassage +
                    "\nPreacher: " + _sermonPreacher +
                    "   |   " + tail;
            }
        }

        async Task RandomizeSermonAsync()
        {
            var candidates = SermonBank
                .Where(s => s.Title != _sermonTitle)
                .ToList();

            var picked = candidates[Rng.Next(candidates.Count)];

            _sermonSeries = picked.Series;
            _sermonTitle = picked.Title;
            _sermonPassage = picked.Passage;
            _sermonPreacher = picked.Preacher;

            RefreshSermonLabels("Refreshing AI Match...");
            SetSermonStatus("●  Randomizing & Matching...", Amber);

            await EnsureCatalogAsync(true);

            RenderForecast();
            RenderLowStock();
            RefreshKpi();

            await RunSermonMatchAsync();
        }

        async Task PromptAndMatchSermonAsync()
        {
            using (var dialog = new Form
            {
                Text = "Update Sunday Sermon & Run AI Stock Match",
                ClientSize = new Size(440, 270),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = CardColor,
                ForeColor = TextColor,
                Font = F(9)
            })
            {
                TextBox Field(string caption, string value, int y)
                {
                    dialog.Controls.Add(Lbl(
                        caption,
                        9,
                        TextColor,
                        FontStyle.Bold,
                        20,
                        y));

                    var textBox = new TextBox
                    {
                        Text = value,
                        Location = new Point(20, y + 22),
                        Width = 400,
                        Font = F(9.5f),
                        BackColor = CardColor,
                        ForeColor = TextColor,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    dialog.Controls.Add(textBox);
                    return textBox;
                }

                TextBox txtTitle = Field(
                    "Sermon Title / Topic:",
                    _sermonTitle.Trim('"'),
                    16);

                TextBox txtPassage = Field(
                    "Scripture Passage (e.g., Psalm 23, Ephesians 2:8-10):",
                    _sermonPassage,
                    72);

                TextBox txtPreacher = Field(
                    "Preacher / Speaker:",
                    _sermonPreacher,
                    128);

                var run = Btn(
                    "✨ Match Inventory with AI",
                    true,
                    220,
                    36);

                run.Location = new Point(200, 200);
                run.DialogResult = DialogResult.OK;

                dialog.Controls.Add(run);
                dialog.AcceptButton = run;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                _sermonTitle = "\"" + txtTitle.Text.Trim() + "\"";
                _sermonPassage = txtPassage.Text.Trim();
                _sermonPreacher = txtPreacher.Text.Trim();
            }

            RefreshSermonLabels("AI Matching...");
            SetSermonStatus("●  Matching Catalog...", Amber);

            await EnsureCatalogAsync(true);

            RenderLowStock();
            RefreshKpi();

            await RunSermonMatchAsync();
        }

        async Task RunSermonMatchAsync()
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                if (string.IsNullOrWhiteSpace(ApiKey))
                {
                    SetSermonStatus(
                        "●  Add an API key to run the AI match",
                        Amber);

                    RefreshSermonLabels("Sample forecast shown");
                    return;
                }

                string inventoryContext = JsonSerializer.Serialize(
                    Catalog.OrderBy(_ => Rng.Next()).ToList());

                var requestBody = new
                {
                    model = Model,
                    reasoning_effort = "low",
                    response_format = new { type = "json_object" },
                    messages = new[]
                    {
                        new
                        {
                            role = "system",
                            content =
                                "You are TheologyLLM inside GospelLink. Based on this live SQL Server inventory: " +
                                inventoryContext +
                                " and the upcoming Sunday sermon, forecast the top 3 books expected to surge in demand over the next 7 days (realistic SurgePct between 15 and 65). " +
                                "Respond ONLY with valid JSON: { \"Forecasts\": [ { \"Title\": \"Exact book title from SQL inventory\", \"Predicted7DayUnits\": 14, \"SurgePct\": 42 } ] }"
                        },
                        new
                        {
                            role = "user",
                            content =
                                "Sermon Title: " + _sermonTitle +
                                ", Scripture Passage: " + _sermonPassage +
                                ", Preacher: " + _sermonPreacher +
                                ", RandomSeed: " + Rng.Next(1000, 9999)
                        }
                    },
                    temperature = 0.75,
                    max_tokens = 1024
                };

                var (ok, raw) = await PostChatAsync(requestBody);
                stopwatch.Stop();

                if (!ok)
                    return;

                OpenAiChatResponse result =
                    JsonSerializer.Deserialize<OpenAiChatResponse>(raw);

                string content =
                    result != null &&
                    result.Choices != null &&
                    result.Choices.Count > 0 &&
                    result.Choices[0].Message != null
                        ? result.Choices[0].Message.Content
                        : "{}";

                _lastLatency = stopwatch.Elapsed.TotalSeconds;
                _queries++;

                _tokens += result != null && result.Usage != null
                    ? result.Usage.TotalTokens
                    : 0;

                RefreshKpi();

                AiDemandForecastResponse forecast =
                    JsonSerializer.Deserialize<AiDemandForecastResponse>(
                        content,
                        CaseInsensitive);

                if (forecast != null &&
                    forecast.Forecasts != null &&
                    forecast.Forecasts.Count > 0)
                {
                    var updated = new List<DemandForecastItem>();

                    foreach (AiForecastEntry entry in forecast.Forecasts)
                    {
                        CatalogBook book = Catalog.FirstOrDefault(
                            b => b.Title.Equals(
                                entry.Title,
                                StringComparison.OrdinalIgnoreCase));

                        int stock = book != null ? book.Stock : 0;
                        int predicted = Math.Max(4, entry.Predicted7DayUnits);

                        int surge = Math.Max(
                            15,
                            Math.Min(75, entry.SurgePct));

                        int cover = stock <= 0
                            ? 0
                            : Math.Max(
                                1,
                                (int)Math.Round(stock * 7.0 / predicted));

                        updated.Add(new DemandForecastItem
                        {
                            Title = book != null ? book.Title : entry.Title,
                            Predicted7DayUnits = predicted,
                            OnHandStock = stock,
                            DaysOfCover = cover,
                            SurgeBadge = "+" + surge + "% Surge • " +
                                         predicted + " units/wk",
                            IsAtRisk = stock < predicted
                        });
                    }

                    _forecasts = updated;
                    RenderForecast();
                }
            }
            catch
            {
                // Keep the SQL-based fallback forecast list if the AI is offline.
            }
            finally
            {
                SetSermonStatus(
                    "●  Sunday Sermon AI Match",
                    Color.FromArgb(52, 211, 153));

                RefreshSermonLabels("Synced with Sanctuary");
            }
        }

        // ===================== engine status =====================
        void ShowStatus()
        {
            MessageBox.Show(
                "Active Model: " + Model + " (Groq API)\n" +
                "API key: " +
                (string.IsNullOrWhiteSpace(ApiKey) ? "NOT SET" : "configured") + "\n" +
                "Last Response Speed: " +
                (_lastLatency > 0
                    ? _lastLatency.ToString("0.00") + "s"
                    : "Standby") + "\n" +
                "Session Queries Executed: " + _queries + "\n" +
                "Session Tokens Used: " + _tokens.ToString("N0") + "\n" +
                "Catalog Titles: " + Catalog.Count +
                (_liveSql ? " (live SQL Server)" : " (sample data)") + "\n" +
                (_liveSql || _sqlNote == "" ? "" : "\nSQL note: " + _sqlNote),
                "AI Engine Status",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ===================== API key dialog =====================
        void ShowKeyDialog()
        {
            using (var dialog = new Form
            {
                Text = "Groq API Key",
                ClientSize = new Size(440, 170),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = CardColor,
                ForeColor = TextColor,
                Font = F(9)
            })
            {
                dialog.Controls.Add(Lbl(
                    "Paste your Groq API key (kept in memory for this session only):",
                    9,
                    TextColor,
                    FontStyle.Bold,
                    20,
                    16));

                var txt = new TextBox
                {
                    Location = new Point(20, 44),
                    Width = 400,
                    Font = F(9.5f),
                    UseSystemPasswordChar = true,
                    BackColor = CardColor,
                    ForeColor = TextColor,
                    BorderStyle = BorderStyle.FixedSingle
                };

                dialog.Controls.Add(txt);

                dialog.Controls.Add(Lbl(
                    "To keep it permanently, set the GROQ_API_KEY environment variable.",
                    8,
                    Muted,
                    FontStyle.Regular,
                    20,
                    80));

                var save = Btn("Save", true, 110, 34);
                save.Location = new Point(310, 116);
                save.DialogResult = DialogResult.OK;

                var cancel = Btn("Cancel", false, 90, 34);
                cancel.Location = new Point(212, 116);
                cancel.DialogResult = DialogResult.Cancel;

                dialog.Controls.Add(save);
                dialog.Controls.Add(cancel);

                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;

                if (dialog.ShowDialog(this) == DialogResult.OK &&
                    !string.IsNullOrWhiteSpace(txt.Text))
                {
                    _sessionKey = txt.Text.Trim();

                    MessageBox.Show(
                        "API key saved for this session.",
                        "GospelLink AI",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }
    }

    // =========================================================
    // Local rounded card component
    // =========================================================
    internal class PurchaseAiCard : Panel
    {
        public Color Fill { get; set; } = Color.White;
        public Color Stroke { get; set; } = Color.FromArgb(225, 228, 238);
        public int Radius { get; set; } = 12;

        public PurchaseAiCard()
        {
            SetStyle(
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            DoubleBuffered = true;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(
                0,
                0,
                Math.Max(0, Width - 1),
                Math.Max(0, Height - 1));

            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            using (GraphicsPath path = RoundedRectangle(bounds, Radius))
            using (SolidBrush brush = new SolidBrush(Fill))
            {
                e.Graphics.FillPath(brush, path);

                if (Stroke != Color.Transparent)
                {
                    using (Pen pen = new Pen(Stroke, 1))
                        e.Graphics.DrawPath(pen, path);
                }
            }
        }

        static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();

            int diameter = Math.Max(1, radius * 2);

            if (diameter > bounds.Width)
                diameter = bounds.Width;

            if (diameter > bounds.Height)
                diameter = bounds.Height;

            path.AddArc(
                bounds.X,
                bounds.Y,
                diameter,
                diameter,
                180,
                90);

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
    }

    // =========================================================
    // Local rounded chip component
    // =========================================================
    internal class PurchaseAiChip : Control
    {
        readonly Color _fill;
        readonly Color _textColor;
        readonly int _chipHeight;

        public PurchaseAiChip(
            string text,
            Color fill,
            Color textColor,
            int height)
        {
            Text = text;
            _fill = fill;
            _textColor = textColor;
            _chipHeight = height;

            Font = new Font(
                "Segoe UI",
                7.5f,
                FontStyle.Bold);

            Height = height;
            Width = TextRenderer.MeasureText(
                text ?? "",
                Font).Width + 18;

            ForeColor = textColor;
            Cursor = Cursors.Default;

            SetStyle(
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);

            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(
                0,
                0,
                Math.Max(0, Width - 1),
                Math.Max(0, _chipHeight - 1));

            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            using (GraphicsPath path = RoundedRectangle(bounds))
            using (SolidBrush background = new SolidBrush(_fill))
            {
                e.Graphics.FillPath(background, path);
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text ?? "",
                Font,
                bounds,
                _textColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix);
        }

        GraphicsPath RoundedRectangle(Rectangle bounds)
        {
            var path = new GraphicsPath();

            int diameter = Math.Min(
                Math.Max(1, bounds.Height),
                Math.Min(bounds.Width, bounds.Height));

            path.AddArc(
                bounds.X,
                bounds.Y,
                diameter,
                diameter,
                90,
                180);

            path.AddArc(
                bounds.Right - diameter,
                bounds.Y,
                diameter,
                diameter,
                270,
                180);

            path.CloseFigure();

            return path;
        }
    }
}