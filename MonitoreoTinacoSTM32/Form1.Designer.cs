namespace MonitoreoTinacoSTM32;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private Panel panelHeader = null!;
    private Label lblSystemTitle = null!;
    private Label lblPortCaption = null!;
    private ComboBox cmbPorts = null!;
    private Button btnRefreshPorts = null!;
    private Button btnConnect = null!;
    private Panel panelConnectionIndicator = null!;
    private Label lblConnectionStatus = null!;
    private Button btnExportCsv = null!;
    private Panel panelKpiLevel = null!;
    private Panel panelLevelAccent = null!;
    private Label lblLevelCaption = null!;
    private Label lblLevelValue = null!;
    private Label lblLevelDescription = null!;
    private Panel panelKpiTemperature = null!;
    private Panel panelTemperatureAccent = null!;
    private Label lblTemperatureCaption = null!;
    private Label lblTemperatureValue = null!;
    private Label lblTemperatureDescription = null!;
    private Panel panelKpiQuality = null!;
    private Panel panelQualityAccent = null!;
    private Label lblQualityCaption = null!;
    private Label lblQualityValue = null!;
    private Label lblQualityDescription = null!;
    private Panel panelKpiPump = null!;
    private Panel panelPumpAccent = null!;
    private Label lblPumpCaption = null!;
    private Label lblPumpValue = null!;
    private Label lblPumpDescription = null!;
    private Panel panelTankContainer = null!;
    private Label lblTankTitle = null!;
    private Label lblTankSubtitle = null!;
    private PictureBox pictureBoxTank = null!;
    private Panel panelChartContainer = null!;
    private Label lblTrendTitle = null!;
    private Label lblLevelLegend = null!;
    private Label lblTemperatureLegend = null!;
    private PictureBox pictureBoxTrend = null!;
    private Panel panelHistoryContainer = null!;
    private Label lblHistoryTitle = null!;
    private Label lblHistoryDescription = null!;
    private DataGridView dgvHistory = null!;
    private DataGridViewTextBoxColumn colTime = null!;
    private DataGridViewTextBoxColumn colLevel = null!;
    private DataGridViewTextBoxColumn colTemperature = null!;
    private DataGridViewTextBoxColumn colWaterQuality = null!;
    private DataGridViewTextBoxColumn colPumpState = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components is not null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        panelHeader = new Panel();
        lblSystemTitle = new Label();
        lblPortCaption = new Label();
        cmbPorts = new ComboBox();
        btnRefreshPorts = new Button();
        btnConnect = new Button();
        panelConnectionIndicator = new Panel();
        lblConnectionStatus = new Label();
        btnExportCsv = new Button();
        panelKpiLevel = new Panel();
        panelLevelAccent = new Panel();
        lblLevelCaption = new Label();
        lblLevelValue = new Label();
        lblLevelDescription = new Label();
        panelKpiTemperature = new Panel();
        panelTemperatureAccent = new Panel();
        lblTemperatureCaption = new Label();
        lblTemperatureValue = new Label();
        lblTemperatureDescription = new Label();
        panelKpiQuality = new Panel();
        panelQualityAccent = new Panel();
        lblQualityCaption = new Label();
        lblQualityValue = new Label();
        lblQualityDescription = new Label();
        panelKpiPump = new Panel();
        panelPumpAccent = new Panel();
        lblPumpCaption = new Label();
        lblPumpValue = new Label();
        lblPumpDescription = new Label();
        panelTankContainer = new Panel();
        lblTankTitle = new Label();
        lblTankSubtitle = new Label();
        pictureBoxTank = new PictureBox();
        panelChartContainer = new Panel();
        lblTrendTitle = new Label();
        lblLevelLegend = new Label();
        lblTemperatureLegend = new Label();
        pictureBoxTrend = new PictureBox();
        panelHistoryContainer = new Panel();
        lblHistoryTitle = new Label();
        lblHistoryDescription = new Label();
        dgvHistory = new DataGridView();
        colTime = new DataGridViewTextBoxColumn();
        colLevel = new DataGridViewTextBoxColumn();
        colTemperature = new DataGridViewTextBoxColumn();
        colWaterQuality = new DataGridViewTextBoxColumn();
        colPumpState = new DataGridViewTextBoxColumn();
        panelHeader.SuspendLayout();
        panelKpiLevel.SuspendLayout();
        panelKpiTemperature.SuspendLayout();
        panelKpiQuality.SuspendLayout();
        panelKpiPump.SuspendLayout();
        panelTankContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBoxTank).BeginInit();
        panelChartContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBoxTrend).BeginInit();
        panelHistoryContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
        SuspendLayout();
        // 
        // panelHeader
        // 
        panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        panelHeader.BackColor = Color.FromArgb(27, 34, 48);
        panelHeader.BorderStyle = BorderStyle.FixedSingle;
        panelHeader.Controls.Add(lblSystemTitle);
        panelHeader.Controls.Add(lblPortCaption);
        panelHeader.Controls.Add(cmbPorts);
        panelHeader.Controls.Add(btnRefreshPorts);
        panelHeader.Controls.Add(btnConnect);
        panelHeader.Controls.Add(panelConnectionIndicator);
        panelHeader.Controls.Add(lblConnectionStatus);
        panelHeader.Controls.Add(btnExportCsv);
        panelHeader.Location = new Point(0, 0);
        panelHeader.Margin = new Padding(4, 5, 4, 5);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(1828, 135);
        panelHeader.TabIndex = 0;
        // 
        // lblSystemTitle
        // 
        lblSystemTitle.AutoEllipsis = true;
        lblSystemTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
        lblSystemTitle.ForeColor = Color.FromArgb(236, 242, 250);
        lblSystemTitle.Location = new Point(26, 20);
        lblSystemTitle.Margin = new Padding(4, 0, 4, 0);
        lblSystemTitle.Name = "lblSystemTitle";
        lblSystemTitle.Size = new Size(743, 92);
        lblSystemTitle.TabIndex = 0;
        lblSystemTitle.Text = "SISTEMA SCADA - MONITOREO Y DESINFECCIÓN DE TINACO";
        lblSystemTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblPortCaption
        // 
        lblPortCaption.AutoSize = true;
        lblPortCaption.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        lblPortCaption.ForeColor = Color.FromArgb(149, 164, 184);
        lblPortCaption.Location = new Point(793, 18);
        lblPortCaption.Margin = new Padding(4, 0, 4, 0);
        lblPortCaption.Name = "lblPortCaption";
        lblPortCaption.Size = new Size(74, 23);
        lblPortCaption.TabIndex = 1;
        lblPortCaption.Text = "PUERTO";
        // 
        // cmbPorts
        // 
        cmbPorts.BackColor = Color.FromArgb(18, 22, 31);
        cmbPorts.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPorts.FlatStyle = FlatStyle.Flat;
        cmbPorts.Font = new Font("Segoe UI", 9F);
        cmbPorts.ForeColor = Color.FromArgb(236, 242, 250);
        cmbPorts.FormattingEnabled = true;
        cmbPorts.Location = new Point(793, 57);
        cmbPorts.Margin = new Padding(4, 5, 4, 5);
        cmbPorts.Name = "cmbPorts";
        cmbPorts.Size = new Size(158, 33);
        cmbPorts.TabIndex = 2;
        // 
        // btnRefreshPorts
        // 
        btnRefreshPorts.BackColor = Color.FromArgb(47, 60, 78);
        btnRefreshPorts.FlatAppearance.BorderColor = Color.FromArgb(68, 83, 104);
        btnRefreshPorts.FlatAppearance.MouseOverBackColor = Color.FromArgb(61, 77, 98);
        btnRefreshPorts.FlatStyle = FlatStyle.Flat;
        btnRefreshPorts.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnRefreshPorts.ForeColor = Color.FromArgb(236, 242, 250);
        btnRefreshPorts.Location = new Point(969, 50);
        btnRefreshPorts.Margin = new Padding(4, 5, 4, 5);
        btnRefreshPorts.Name = "btnRefreshPorts";
        btnRefreshPorts.Size = new Size(166, 53);
        btnRefreshPorts.TabIndex = 3;
        btnRefreshPorts.Text = "Actualizar puertos";
        btnRefreshPorts.UseVisualStyleBackColor = false;
        btnRefreshPorts.Click += btnRefreshPorts_Click;
        // 
        // btnConnect
        // 
        btnConnect.BackColor = Color.FromArgb(0, 129, 158);
        btnConnect.FlatAppearance.BorderColor = Color.FromArgb(0, 190, 220);
        btnConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 151, 181);
        btnConnect.FlatStyle = FlatStyle.Flat;
        btnConnect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnConnect.ForeColor = Color.White;
        btnConnect.Location = new Point(1150, 50);
        btnConnect.Margin = new Padding(4, 5, 4, 5);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(207, 53);
        btnConnect.TabIndex = 4;
        btnConnect.Text = "Conectar";
        btnConnect.UseVisualStyleBackColor = false;
        btnConnect.Click += btnConnect_Click;
        // 
        // panelConnectionIndicator
        // 
        panelConnectionIndicator.BackColor = Color.FromArgb(220, 53, 69);
        panelConnectionIndicator.Location = new Point(1380, 67);
        panelConnectionIndicator.Margin = new Padding(4, 5, 4, 5);
        panelConnectionIndicator.Name = "panelConnectionIndicator";
        panelConnectionIndicator.Size = new Size(14, 17);
        panelConnectionIndicator.TabIndex = 5;
        // 
        // lblConnectionStatus
        // 
        lblConnectionStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblConnectionStatus.ForeColor = Color.FromArgb(220, 112, 122);
        lblConnectionStatus.Location = new Point(1403, 52);
        lblConnectionStatus.Margin = new Padding(4, 0, 4, 0);
        lblConnectionStatus.Name = "lblConnectionStatus";
        lblConnectionStatus.Size = new Size(161, 48);
        lblConnectionStatus.TabIndex = 6;
        lblConnectionStatus.Text = "DESCONECTADO";
        lblConnectionStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnExportCsv
        // 
        btnExportCsv.BackColor = Color.FromArgb(35, 111, 83);
        btnExportCsv.FlatAppearance.BorderColor = Color.FromArgb(0, 200, 117);
        btnExportCsv.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 132, 98);
        btnExportCsv.FlatStyle = FlatStyle.Flat;
        btnExportCsv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnExportCsv.ForeColor = Color.White;
        btnExportCsv.Location = new Point(1586, 50);
        btnExportCsv.Margin = new Padding(4, 5, 4, 5);
        btnExportCsv.Name = "btnExportCsv";
        btnExportCsv.Size = new Size(214, 53);
        btnExportCsv.TabIndex = 7;
        btnExportCsv.Text = "Exportar CSV";
        btnExportCsv.UseVisualStyleBackColor = false;
        btnExportCsv.Click += btnExportCsv_Click;
        // 
        // panelKpiLevel
        // 
        panelKpiLevel.BackColor = Color.FromArgb(27, 34, 48);
        panelKpiLevel.BorderStyle = BorderStyle.FixedSingle;
        panelKpiLevel.Controls.Add(panelLevelAccent);
        panelKpiLevel.Controls.Add(lblLevelCaption);
        panelKpiLevel.Controls.Add(lblLevelValue);
        panelKpiLevel.Controls.Add(lblLevelDescription);
        panelKpiLevel.Location = new Point(26, 163);
        panelKpiLevel.Margin = new Padding(4, 5, 4, 5);
        panelKpiLevel.Name = "panelKpiLevel";
        panelKpiLevel.Size = new Size(428, 165);
        panelKpiLevel.TabIndex = 1;
        // 
        // panelLevelAccent
        // 
        panelLevelAccent.BackColor = Color.FromArgb(0, 229, 255);
        panelLevelAccent.Dock = DockStyle.Left;
        panelLevelAccent.Location = new Point(0, 0);
        panelLevelAccent.Margin = new Padding(4, 5, 4, 5);
        panelLevelAccent.Name = "panelLevelAccent";
        panelLevelAccent.Size = new Size(7, 163);
        panelLevelAccent.TabIndex = 0;
        // 
        // lblLevelCaption
        // 
        lblLevelCaption.AutoSize = true;
        lblLevelCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblLevelCaption.ForeColor = Color.FromArgb(160, 176, 197);
        lblLevelCaption.Location = new Point(27, 22);
        lblLevelCaption.Margin = new Padding(4, 0, 4, 0);
        lblLevelCaption.Name = "lblLevelCaption";
        lblLevelCaption.Size = new Size(183, 25);
        lblLevelCaption.TabIndex = 1;
        lblLevelCaption.Text = "NIVEL DE AGUA (%)";
        // 
        // lblLevelValue
        // 
        lblLevelValue.AutoSize = true;
        lblLevelValue.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
        lblLevelValue.ForeColor = Color.FromArgb(0, 229, 255);
        lblLevelValue.Location = new Point(24, 52);
        lblLevelValue.Margin = new Padding(4, 0, 4, 0);
        lblLevelValue.Name = "lblLevelValue";
        lblLevelValue.Size = new Size(95, 65);
        lblLevelValue.TabIndex = 2;
        lblLevelValue.Text = "0%";
        // 
        // lblLevelDescription
        // 
        lblLevelDescription.AutoSize = true;
        lblLevelDescription.Font = new Font("Segoe UI", 8F);
        lblLevelDescription.ForeColor = Color.FromArgb(118, 137, 161);
        lblLevelDescription.Location = new Point(274, 115);
        lblLevelDescription.Margin = new Padding(4, 0, 4, 0);
        lblLevelDescription.Name = "lblLevelDescription";
        lblLevelDescription.Size = new Size(127, 21);
        lblLevelDescription.TabIndex = 3;
        lblLevelDescription.Text = "Capacidad actual";
        // 
        // panelKpiTemperature
        // 
        panelKpiTemperature.BackColor = Color.FromArgb(27, 34, 48);
        panelKpiTemperature.BorderStyle = BorderStyle.FixedSingle;
        panelKpiTemperature.Controls.Add(panelTemperatureAccent);
        panelKpiTemperature.Controls.Add(lblTemperatureCaption);
        panelKpiTemperature.Controls.Add(lblTemperatureValue);
        panelKpiTemperature.Controls.Add(lblTemperatureDescription);
        panelKpiTemperature.Location = new Point(466, 163);
        panelKpiTemperature.Margin = new Padding(4, 5, 4, 5);
        panelKpiTemperature.Name = "panelKpiTemperature";
        panelKpiTemperature.Size = new Size(428, 165);
        panelKpiTemperature.TabIndex = 2;
        // 
        // panelTemperatureAccent
        // 
        panelTemperatureAccent.BackColor = Color.FromArgb(255, 170, 0);
        panelTemperatureAccent.Dock = DockStyle.Left;
        panelTemperatureAccent.Location = new Point(0, 0);
        panelTemperatureAccent.Margin = new Padding(4, 5, 4, 5);
        panelTemperatureAccent.Name = "panelTemperatureAccent";
        panelTemperatureAccent.Size = new Size(7, 163);
        panelTemperatureAccent.TabIndex = 0;
        // 
        // lblTemperatureCaption
        // 
        lblTemperatureCaption.AutoSize = true;
        lblTemperatureCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTemperatureCaption.ForeColor = Color.FromArgb(160, 176, 197);
        lblTemperatureCaption.Location = new Point(27, 22);
        lblTemperatureCaption.Margin = new Padding(4, 0, 4, 0);
        lblTemperatureCaption.Name = "lblTemperatureCaption";
        lblTemperatureCaption.Size = new Size(181, 25);
        lblTemperatureCaption.TabIndex = 1;
        lblTemperatureCaption.Text = "TEMPERATURA (°C)";
        // 
        // lblTemperatureValue
        // 
        lblTemperatureValue.AutoSize = true;
        lblTemperatureValue.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
        lblTemperatureValue.ForeColor = Color.FromArgb(255, 170, 0);
        lblTemperatureValue.Location = new Point(24, 52);
        lblTemperatureValue.Margin = new Padding(4, 0, 4, 0);
        lblTemperatureValue.Name = "lblTemperatureValue";
        lblTemperatureValue.Size = new Size(155, 65);
        lblTemperatureValue.TabIndex = 2;
        lblTemperatureValue.Text = "0.0 °C";
        // 
        // lblTemperatureDescription
        // 
        lblTemperatureDescription.AutoSize = true;
        lblTemperatureDescription.Font = new Font("Segoe UI", 8F);
        lblTemperatureDescription.ForeColor = Color.FromArgb(118, 137, 161);
        lblTemperatureDescription.Location = new Point(274, 115);
        lblTemperatureDescription.Margin = new Padding(4, 0, 4, 0);
        lblTemperatureDescription.Name = "lblTemperatureDescription";
        lblTemperatureDescription.Size = new Size(117, 21);
        lblTemperatureDescription.TabIndex = 3;
        lblTemperatureDescription.Text = "Lectura térmica";
        // 
        // panelKpiQuality
        // 
        panelKpiQuality.BackColor = Color.FromArgb(27, 34, 48);
        panelKpiQuality.BorderStyle = BorderStyle.FixedSingle;
        panelKpiQuality.Controls.Add(panelQualityAccent);
        panelKpiQuality.Controls.Add(lblQualityCaption);
        panelKpiQuality.Controls.Add(lblQualityValue);
        panelKpiQuality.Controls.Add(lblQualityDescription);
        panelKpiQuality.Location = new Point(906, 163);
        panelKpiQuality.Margin = new Padding(4, 5, 4, 5);
        panelKpiQuality.Name = "panelKpiQuality";
        panelKpiQuality.Size = new Size(428, 165);
        panelKpiQuality.TabIndex = 3;
        // 
        // panelQualityAccent
        // 
        panelQualityAccent.BackColor = Color.FromArgb(92, 108, 128);
        panelQualityAccent.Dock = DockStyle.Left;
        panelQualityAccent.Location = new Point(0, 0);
        panelQualityAccent.Margin = new Padding(4, 5, 4, 5);
        panelQualityAccent.Name = "panelQualityAccent";
        panelQualityAccent.Size = new Size(7, 163);
        panelQualityAccent.TabIndex = 0;
        // 
        // lblQualityCaption
        // 
        lblQualityCaption.AutoSize = true;
        lblQualityCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblQualityCaption.ForeColor = Color.FromArgb(160, 176, 197);
        lblQualityCaption.Location = new Point(27, 22);
        lblQualityCaption.Margin = new Padding(4, 0, 4, 0);
        lblQualityCaption.Name = "lblQualityCaption";
        lblQualityCaption.Size = new Size(184, 25);
        lblQualityCaption.TabIndex = 1;
        lblQualityCaption.Text = "CALIDAD DEL AGUA";
        // 
        // lblQualityValue
        // 
        lblQualityValue.AutoSize = true;
        lblQualityValue.Font = new Font("Segoe UI Semibold", 23F, FontStyle.Bold);
        lblQualityValue.ForeColor = Color.FromArgb(160, 176, 197);
        lblQualityValue.Location = new Point(24, 57);
        lblQualityValue.Margin = new Padding(4, 0, 4, 0);
        lblQualityValue.Name = "lblQualityValue";
        lblQualityValue.Size = new Size(256, 62);
        lblQualityValue.TabIndex = 2;
        lblQualityValue.Text = "SIN DATOS";
        // 
        // lblQualityDescription
        // 
        lblQualityDescription.AutoSize = true;
        lblQualityDescription.Font = new Font("Segoe UI", 8F);
        lblQualityDescription.ForeColor = Color.FromArgb(118, 137, 161);
        lblQualityDescription.Location = new Point(274, 115);
        lblQualityDescription.Margin = new Padding(4, 0, 4, 0);
        lblQualityDescription.Name = "lblQualityDescription";
        lblQualityDescription.Size = new Size(129, 21);
        lblQualityDescription.TabIndex = 3;
        lblQualityDescription.Text = "Estado reportado";
        // 
        // panelKpiPump
        // 
        panelKpiPump.BackColor = Color.FromArgb(27, 34, 48);
        panelKpiPump.BorderStyle = BorderStyle.FixedSingle;
        panelKpiPump.Controls.Add(panelPumpAccent);
        panelKpiPump.Controls.Add(lblPumpCaption);
        panelKpiPump.Controls.Add(lblPumpValue);
        panelKpiPump.Controls.Add(lblPumpDescription);
        panelKpiPump.Location = new Point(1346, 163);
        panelKpiPump.Margin = new Padding(4, 5, 4, 5);
        panelKpiPump.Name = "panelKpiPump";
        panelKpiPump.Size = new Size(456, 165);
        panelKpiPump.TabIndex = 4;
        // 
        // panelPumpAccent
        // 
        panelPumpAccent.BackColor = Color.FromArgb(92, 108, 128);
        panelPumpAccent.Dock = DockStyle.Left;
        panelPumpAccent.Location = new Point(0, 0);
        panelPumpAccent.Margin = new Padding(4, 5, 4, 5);
        panelPumpAccent.Name = "panelPumpAccent";
        panelPumpAccent.Size = new Size(7, 163);
        panelPumpAccent.TabIndex = 0;
        // 
        // lblPumpCaption
        // 
        lblPumpCaption.AutoSize = true;
        lblPumpCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPumpCaption.ForeColor = Color.FromArgb(160, 176, 197);
        lblPumpCaption.Location = new Point(27, 22);
        lblPumpCaption.Margin = new Padding(4, 0, 4, 0);
        lblPumpCaption.Name = "lblPumpCaption";
        lblPumpCaption.Size = new Size(271, 25);
        lblPumpCaption.TabIndex = 1;
        lblPumpCaption.Text = "BOMBA DOSIFICADORA · 12 V";
        // 
        // lblPumpValue
        // 
        lblPumpValue.AutoEllipsis = true;
        lblPumpValue.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblPumpValue.ForeColor = Color.FromArgb(160, 176, 197);
        lblPumpValue.Location = new Point(24, 65);
        lblPumpValue.Margin = new Padding(4, 0, 4, 0);
        lblPumpValue.Name = "lblPumpValue";
        lblPumpValue.Size = new Size(409, 48);
        lblPumpValue.TabIndex = 2;
        lblPumpValue.Text = "EN REPOSO (OFF)";
        lblPumpValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblPumpDescription
        // 
        lblPumpDescription.AutoSize = true;
        lblPumpDescription.Font = new Font("Segoe UI", 8F);
        lblPumpDescription.ForeColor = Color.FromArgb(118, 137, 161);
        lblPumpDescription.Location = new Point(274, 125);
        lblPumpDescription.Margin = new Padding(4, 0, 4, 0);
        lblPumpDescription.Name = "lblPumpDescription";
        lblPumpDescription.Size = new Size(154, 21);
        lblPumpDescription.TabIndex = 3;
        lblPumpDescription.Text = "Dosificación de cloro";
        // 
        // panelTankContainer
        // 
        panelTankContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        panelTankContainer.BackColor = Color.FromArgb(27, 34, 48);
        panelTankContainer.BorderStyle = BorderStyle.FixedSingle;
        panelTankContainer.Controls.Add(lblTankTitle);
        panelTankContainer.Controls.Add(lblTankSubtitle);
        panelTankContainer.Controls.Add(pictureBoxTank);
        panelTankContainer.Location = new Point(26, 353);
        panelTankContainer.Margin = new Padding(4, 5, 4, 5);
        panelTankContainer.Name = "panelTankContainer";
        panelTankContainer.Size = new Size(556, 459);
        panelTankContainer.TabIndex = 5;
        // 
        // lblTankTitle
        // 
        lblTankTitle.AutoSize = true;
        lblTankTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTankTitle.ForeColor = Color.FromArgb(236, 242, 250);
        lblTankTitle.Location = new Point(23, 17);
        lblTankTitle.Margin = new Padding(4, 0, 4, 0);
        lblTankTitle.Name = "lblTankTitle";
        lblTankTitle.Size = new Size(191, 28);
        lblTankTitle.TabIndex = 0;
        lblTankTitle.Text = "NIVEL DEL TINACO";
        // 
        // lblTankSubtitle
        // 
        lblTankSubtitle.AutoSize = true;
        lblTankSubtitle.Font = new Font("Segoe UI", 8F);
        lblTankSubtitle.ForeColor = Color.FromArgb(118, 137, 161);
        lblTankSubtitle.Location = new Point(24, 52);
        lblTankSubtitle.Margin = new Padding(4, 0, 4, 0);
        lblTankSubtitle.Name = "lblTankSubtitle";
        lblTankSubtitle.Size = new Size(211, 21);
        lblTankSubtitle.TabIndex = 1;
        lblTankSubtitle.Text = "Representación de capacidad";
        // 
        // pictureBoxTank
        // 
        pictureBoxTank.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pictureBoxTank.BackColor = Color.FromArgb(27, 34, 48);
        pictureBoxTank.Location = new Point(11, 78);
        pictureBoxTank.Margin = new Padding(4, 5, 4, 5);
        pictureBoxTank.Name = "pictureBoxTank";
        pictureBoxTank.Size = new Size(531, 365);
        pictureBoxTank.TabIndex = 2;
        pictureBoxTank.TabStop = false;
        pictureBoxTank.Paint += pictureBoxTank_Paint;
        // 
        // panelChartContainer
        // 
        panelChartContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        panelChartContainer.BackColor = Color.FromArgb(27, 34, 48);
        panelChartContainer.BorderStyle = BorderStyle.FixedSingle;
        panelChartContainer.Controls.Add(lblTrendTitle);
        panelChartContainer.Controls.Add(lblLevelLegend);
        panelChartContainer.Controls.Add(lblTemperatureLegend);
        panelChartContainer.Controls.Add(pictureBoxTrend);
        panelChartContainer.Location = new Point(603, 353);
        panelChartContainer.Margin = new Padding(4, 5, 4, 5);
        panelChartContainer.Name = "panelChartContainer";
        panelChartContainer.Size = new Size(1199, 459);
        panelChartContainer.TabIndex = 6;
        // 
        // lblTrendTitle
        // 
        lblTrendTitle.AutoSize = true;
        lblTrendTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTrendTitle.ForeColor = Color.FromArgb(236, 242, 250);
        lblTrendTitle.Location = new Point(23, 17);
        lblTrendTitle.Margin = new Padding(4, 0, 4, 0);
        lblTrendTitle.Name = "lblTrendTitle";
        lblTrendTitle.Size = new Size(293, 28);
        lblTrendTitle.TabIndex = 0;
        lblTrendTitle.Text = "TENDENCIA EN TIEMPO REAL";
        // 
        // lblLevelLegend
        // 
        lblLevelLegend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblLevelLegend.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblLevelLegend.ForeColor = Color.FromArgb(0, 229, 255);
        lblLevelLegend.Location = new Point(717, 20);
        lblLevelLegend.Margin = new Padding(4, 0, 4, 0);
        lblLevelLegend.Name = "lblLevelLegend";
        lblLevelLegend.Size = new Size(179, 30);
        lblLevelLegend.TabIndex = 1;
        lblLevelLegend.Text = "● NIVEL (%)";
        lblLevelLegend.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblTemperatureLegend
        // 
        lblTemperatureLegend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTemperatureLegend.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblTemperatureLegend.ForeColor = Color.FromArgb(255, 170, 0);
        lblTemperatureLegend.Location = new Point(899, 20);
        lblTemperatureLegend.Margin = new Padding(4, 0, 4, 0);
        lblTemperatureLegend.Name = "lblTemperatureLegend";
        lblTemperatureLegend.Size = new Size(279, 30);
        lblTemperatureLegend.TabIndex = 2;
        lblTemperatureLegend.Text = "● TEMPERATURA (°C)";
        lblTemperatureLegend.TextAlign = ContentAlignment.MiddleRight;
        // 
        // pictureBoxTrend
        // 
        pictureBoxTrend.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pictureBoxTrend.BackColor = Color.FromArgb(27, 34, 48);
        pictureBoxTrend.Location = new Point(14, 65);
        pictureBoxTrend.Margin = new Padding(4, 5, 4, 5);
        pictureBoxTrend.Name = "pictureBoxTrend";
        pictureBoxTrend.Size = new Size(1169, 378);
        pictureBoxTrend.TabIndex = 3;
        pictureBoxTrend.TabStop = false;
        pictureBoxTrend.Paint += pictureBoxTrend_Paint;
        // 
        // panelHistoryContainer
        // 
        panelHistoryContainer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        panelHistoryContainer.BackColor = Color.FromArgb(27, 34, 48);
        panelHistoryContainer.BorderStyle = BorderStyle.FixedSingle;
        panelHistoryContainer.Controls.Add(lblHistoryTitle);
        panelHistoryContainer.Controls.Add(lblHistoryDescription);
        panelHistoryContainer.Controls.Add(dgvHistory);
        panelHistoryContainer.Location = new Point(26, 833);
        panelHistoryContainer.Margin = new Padding(4, 5, 4, 5);
        panelHistoryContainer.Name = "panelHistoryContainer";
        panelHistoryContainer.Size = new Size(1776, 402);
        panelHistoryContainer.TabIndex = 7;
        // 
        // lblHistoryTitle
        // 
        lblHistoryTitle.AutoSize = true;
        lblHistoryTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblHistoryTitle.ForeColor = Color.FromArgb(236, 242, 250);
        lblHistoryTitle.Location = new Point(21, 15);
        lblHistoryTitle.Margin = new Padding(4, 0, 4, 0);
        lblHistoryTitle.Name = "lblHistoryTitle";
        lblHistoryTitle.Size = new Size(217, 28);
        lblHistoryTitle.TabIndex = 0;
        lblHistoryTitle.Text = "REGISTRO HISTÓRICO";
        // 
        // lblHistoryDescription
        // 
        lblHistoryDescription.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblHistoryDescription.Font = new Font("Segoe UI", 8F);
        lblHistoryDescription.ForeColor = Color.FromArgb(118, 137, 161);
        lblHistoryDescription.Location = new Point(1279, 17);
        lblHistoryDescription.Margin = new Padding(4, 0, 4, 0);
        lblHistoryDescription.Name = "lblHistoryDescription";
        lblHistoryDescription.Size = new Size(473, 30);
        lblHistoryDescription.TabIndex = 1;
        lblHistoryDescription.Text = "Vista de las últimas 100 lecturas · Exportación completa";
        lblHistoryDescription.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dgvHistory
        // 
        dgvHistory.AllowUserToAddRows = false;
        dgvHistory.AllowUserToDeleteRows = false;
        dgvHistory.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(26, 33, 46);
        dgvHistory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHistory.BackgroundColor = Color.FromArgb(18, 22, 31);
        dgvHistory.BorderStyle = BorderStyle.None;
        dgvHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvHistory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(34, 44, 60);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(0, 229, 255);
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvHistory.ColumnHeadersHeight = 34;
        dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvHistory.Columns.AddRange(new DataGridViewColumn[] { colTime, colLevel, colTemperature, colWaterQuality, colPumpState });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.FromArgb(22, 28, 39);
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 8.5F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(236, 242, 250);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(0, 91, 112);
        dataGridViewCellStyle3.SelectionForeColor = Color.White;
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvHistory.DefaultCellStyle = dataGridViewCellStyle3;
        dgvHistory.EnableHeadersVisualStyles = false;
        dgvHistory.GridColor = Color.FromArgb(43, 53, 69);
        dgvHistory.Location = new Point(20, 65);
        dgvHistory.Margin = new Padding(4, 5, 4, 5);
        dgvHistory.MultiSelect = false;
        dgvHistory.Name = "dgvHistory";
        dgvHistory.ReadOnly = true;
        dgvHistory.RowHeadersVisible = false;
        dgvHistory.RowHeadersWidth = 62;
        dgvHistory.RowTemplate.Height = 27;
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistory.Size = new Size(1734, 313);
        dgvHistory.TabIndex = 2;
        // 
        // colTime
        // 
        colTime.FillWeight = 85F;
        colTime.HeaderText = "Hora";
        colTime.MinimumWidth = 8;
        colTime.Name = "colTime";
        colTime.ReadOnly = true;
        colTime.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLevel
        // 
        colLevel.FillWeight = 75F;
        colLevel.HeaderText = "Nivel (%)";
        colLevel.MinimumWidth = 8;
        colLevel.Name = "colLevel";
        colLevel.ReadOnly = true;
        colLevel.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colTemperature
        // 
        colTemperature.FillWeight = 95F;
        colTemperature.HeaderText = "Temperatura (°C)";
        colTemperature.MinimumWidth = 8;
        colTemperature.Name = "colTemperature";
        colTemperature.ReadOnly = true;
        colTemperature.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colWaterQuality
        // 
        colWaterQuality.FillWeight = 125F;
        colWaterQuality.HeaderText = "Calidad del Agua";
        colWaterQuality.MinimumWidth = 8;
        colWaterQuality.Name = "colWaterQuality";
        colWaterQuality.ReadOnly = true;
        colWaterQuality.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPumpState
        // 
        colPumpState.FillWeight = 120F;
        colPumpState.HeaderText = "Estado Bomba";
        colPumpState.MinimumWidth = 8;
        colPumpState.Name = "colPumpState";
        colPumpState.ReadOnly = true;
        colPumpState.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(18, 22, 31);
        ClientSize = new Size(1829, 1267);
        Controls.Add(panelHistoryContainer);
        Controls.Add(panelChartContainer);
        Controls.Add(panelTankContainer);
        Controls.Add(panelKpiPump);
        Controls.Add(panelKpiQuality);
        Controls.Add(panelKpiTemperature);
        Controls.Add(panelKpiLevel);
        Controls.Add(panelHeader);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(236, 242, 250);
        Margin = new Padding(4, 5, 4, 5);
        MinimumSize = new Size(1591, 1296);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "MonitoreoTinacoSTM32 | SCADA";
        FormClosing += Form1_FormClosing;
        Load += Form1_Load;
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelKpiLevel.ResumeLayout(false);
        panelKpiLevel.PerformLayout();
        panelKpiTemperature.ResumeLayout(false);
        panelKpiTemperature.PerformLayout();
        panelKpiQuality.ResumeLayout(false);
        panelKpiQuality.PerformLayout();
        panelKpiPump.ResumeLayout(false);
        panelKpiPump.PerformLayout();
        panelTankContainer.ResumeLayout(false);
        panelTankContainer.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBoxTank).EndInit();
        panelChartContainer.ResumeLayout(false);
        panelChartContainer.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBoxTrend).EndInit();
        panelHistoryContainer.ResumeLayout(false);
        panelHistoryContainer.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
        ResumeLayout(false);
    }
}
