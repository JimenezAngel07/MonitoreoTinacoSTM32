using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO.Ports;
using System.Reflection;
using System.Text;

namespace MonitoreoTinacoSTM32;

public partial class Form1 : Form
{
    private const int SerialBaudRate = 9600;
    private const int MaximumVisibleRows = 100;
    private const int TrendSampleCount = 50;

    private readonly object _serialBufferLock = new();
    private readonly StringBuilder _serialBuffer = new();
    private readonly List<Reading> _history = new();
    private SerialPort? _serialPort;
    private Reading? _currentReading;
    private bool _isClosing;

    private static readonly Color CardColor = Color.FromArgb(27, 34, 48);
    private static readonly Color CyanColor = Color.FromArgb(0, 229, 255);
    private static readonly Color GreenColor = Color.FromArgb(0, 200, 117);
    private static readonly Color AmberColor = Color.FromArgb(255, 170, 0);
    private static readonly Color RedColor = Color.FromArgb(220, 53, 69);
    private static readonly Color MutedTextColor = Color.FromArgb(145, 162, 184);

    public Form1()
    {
        InitializeComponent();
        EnableDoubleBuffering(pictureBoxTank);
        EnableDoubleBuffering(pictureBoxTrend);
        SetConnectionUi(false);
    }

    private static void EnableDoubleBuffering(Control control)
    {
        PropertyInfo? property = typeof(Control).GetProperty(
            "DoubleBuffered",
            BindingFlags.Instance | BindingFlags.NonPublic);
        property?.SetValue(control, true);
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        RefreshSerialPorts();
        pictureBoxTank.Invalidate();
        pictureBoxTrend.Invalidate();
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _isClosing = true;
        DisconnectSerialPort(updateInterface: false);
    }

    private void btnRefreshPorts_Click(object? sender, EventArgs e)
    {
        RefreshSerialPorts();
    }

    private void RefreshSerialPorts()
    {
        string? previousSelection = cmbPorts.SelectedItem?.ToString();

        try
        {
            string[] availablePorts = SerialPort.GetPortNames();
            Array.Sort(availablePorts, StringComparer.OrdinalIgnoreCase);

            cmbPorts.BeginUpdate();
            cmbPorts.Items.Clear();
            cmbPorts.Items.AddRange(availablePorts);
            cmbPorts.EndUpdate();

            if (!string.IsNullOrWhiteSpace(previousSelection) &&
                availablePorts.Contains(previousSelection, StringComparer.OrdinalIgnoreCase))
            {
                cmbPorts.SelectedItem = availablePorts.First(
                    port => string.Equals(port, previousSelection, StringComparison.OrdinalIgnoreCase));
            }
            else if (availablePorts.Length > 0)
            {
                cmbPorts.SelectedIndex = 0;
            }
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                $"No fue posible consultar los puertos COM.\n\nDetalle: {exception.Message}",
                "Puertos seriales",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void btnConnect_Click(object? sender, EventArgs e)
    {
        if (_serialPort?.IsOpen == true)
        {
            DisconnectSerialPort();
            return;
        }

        string? selectedPort = cmbPorts.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(selectedPort))
        {
            MessageBox.Show(
                this,
                "Selecciona el puerto COM asignado a la STM32F411CE.",
                "Puerto no seleccionado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        SerialPort? newSerialPort = null;
        try
        {
            lock (_serialBufferLock)
            {
                _serialBuffer.Clear();
            }

            newSerialPort = new SerialPort
            {
                PortName = selectedPort,
                BaudRate = SerialBaudRate,
                DtrEnable = true,
                RtsEnable = true,
                NewLine = "\n",
                DataBits = 8,
                Parity = Parity.None,
                StopBits = StopBits.One,
                Handshake = Handshake.None,
                ReadTimeout = 500,
                WriteTimeout = 500,
                Encoding = Encoding.ASCII
            };

            newSerialPort.DataReceived += SerialPort_DataReceived;
            newSerialPort.Open();
            _serialPort = newSerialPort;
            SetConnectionUi(true);
        }
        catch (Exception exception)
        {
            if (newSerialPort is not null)
            {
                newSerialPort.DataReceived -= SerialPort_DataReceived;
                newSerialPort.Dispose();
            }

            _serialPort = null;
            SetConnectionUi(false);
            MessageBox.Show(
                this,
                $"No se pudo abrir el puerto {selectedPort}. Comprueba que la STM32 esté conectada y que ningún otro programa esté usando el puerto.\n\nDetalle: {exception.Message}",
                "Error de conexión serial",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void DisconnectSerialPort(bool updateInterface = true)
    {
        SerialPort? serialPort = _serialPort;
        _serialPort = null;

        if (serialPort is not null)
        {
            serialPort.DataReceived -= SerialPort_DataReceived;

            try
            {
                if (serialPort.IsOpen)
                {
                    serialPort.Close();
                }
            }
            catch (IOException)
            {
            }
            catch (InvalidOperationException)
            {
            }
            finally
            {
                serialPort.Dispose();
            }
        }

        lock (_serialBufferLock)
        {
            _serialBuffer.Clear();
        }

        if (updateInterface && !IsDisposed && !Disposing)
        {
            SetConnectionUi(false);
        }
    }

    private void SetConnectionUi(bool connected)
    {
        btnConnect.Text = connected ? "Desconectar" : "Conectar";
        btnConnect.BackColor = connected
            ? Color.FromArgb(145, 48, 59)
            : Color.FromArgb(0, 129, 158);
        btnConnect.FlatAppearance.BorderColor = connected
            ? Color.FromArgb(220, 53, 69)
            : Color.FromArgb(0, 190, 220);
        btnConnect.FlatAppearance.MouseOverBackColor = connected
            ? Color.FromArgb(171, 55, 68)
            : Color.FromArgb(0, 151, 181);

        panelConnectionIndicator.BackColor = connected ? GreenColor : RedColor;
        lblConnectionStatus.Text = connected ? "CONECTADO" : "DESCONECTADO";
        lblConnectionStatus.ForeColor = connected
            ? GreenColor
            : Color.FromArgb(220, 112, 122);

        cmbPorts.Enabled = !connected;
        btnRefreshPorts.Enabled = !connected;
        btnRefreshPorts.ForeColor = connected
            ? Color.FromArgb(110, 122, 139)
            : Color.FromArgb(236, 242, 250);
    }

    private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        if (sender is not SerialPort port)
        {
            return;
        }

        string incomingData;
        try
        {
            incomingData = port.ReadExisting();
        }
        catch (IOException)
        {
            return;
        }
        catch (InvalidOperationException)
        {
            return;
        }

        if (string.IsNullOrEmpty(incomingData))
        {
            return;
        }

        List<string> completeLines = new();
        lock (_serialBufferLock)
        {
            _serialBuffer.Append(incomingData);

            int lineBreakIndex;
            while ((lineBreakIndex = FindLineBreak(_serialBuffer)) >= 0)
            {
                string completeLine = _serialBuffer.ToString(0, lineBreakIndex);
                _serialBuffer.Remove(0, lineBreakIndex + 1);
                completeLine = completeLine.Trim('\r', '\n', ' ', '\t');

                if (completeLine.Length > 0)
                {
                    completeLines.Add(completeLine);
                }
            }

            if (_serialBuffer.Length > 2048)
            {
                _serialBuffer.Clear();
            }
        }

        foreach (string line in completeLines)
        {
            if (!TryParseReading(line, out Reading? reading) || reading is null)
            {
                continue;
            }

            if (IsDisposed || Disposing || !IsHandleCreated || _isClosing)
            {
                return;
            }

            try
            {
                this.Invoke((Action)(() => AddReadingToInterface(reading)));
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            catch (InvalidOperationException)
            {
                return;
            }
        }
    }

    private static int FindLineBreak(StringBuilder buffer)
    {
        for (int index = 0; index < buffer.Length; index++)
        {
            if (buffer[index] == '\n')
            {
                return index;
            }
        }

        return -1;
    }

    private static bool TryParseReading(string line, out Reading? reading)
    {
        reading = null;
        string[] fields = line.Split(',');
        if (fields.Length != 4)
        {
            return false;
        }

        if (!double.TryParse(
                fields[0].Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double level) ||
            !double.TryParse(
                fields[1].Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double temperature))
        {
            return false;
        }

        if (!double.IsFinite(level) || !double.IsFinite(temperature))
        {
            return false;
        }

        string waterQuality = fields[2].Trim().ToUpperInvariant();
        string pumpState = fields[3].Trim().ToUpperInvariant();

        if (waterQuality is not ("LIMPIA" or "SUCIA") || pumpState is not ("ON" or "OFF"))
        {
            return false;
        }

        reading = new Reading(
            DateTime.Now,
            Math.Clamp(level, 0d, 100d),
            temperature,
            waterQuality,
            pumpState);
        return true;
    }

    private void AddReadingToInterface(Reading reading)
    {
        if (_isClosing || IsDisposed)
        {
            return;
        }

        _currentReading = reading;
        _history.Add(reading);

        lblLevelValue.Text = $"{reading.Level.ToString("0", CultureInfo.InvariantCulture)}%";
        lblTemperatureValue.Text = $"{reading.Temperature.ToString("0.0", CultureInfo.InvariantCulture)} °C";

        lblQualityValue.Text = reading.WaterQuality;
        lblQualityValue.ForeColor = reading.WaterQuality == "LIMPIA" ? GreenColor : RedColor;
        panelQualityAccent.BackColor = reading.WaterQuality == "LIMPIA" ? GreenColor : RedColor;
        lblQualityDescription.Text = reading.WaterQuality == "LIMPIA"
            ? "Agua reportada limpia"
            : "Revisar calidad del agua";

        bool pumpIsActive = reading.PumpState == "ON";
        lblPumpValue.Text = pumpIsActive
            ? "DOSIFICANDO CLORO (ON)"
            : "EN REPOSO (OFF)";
        lblPumpValue.ForeColor = pumpIsActive ? AmberColor : MutedTextColor;
        panelPumpAccent.BackColor = pumpIsActive ? AmberColor : Color.FromArgb(92, 108, 128);

        dgvHistory.Rows.Insert(0, new object[]
        {
            reading.Timestamp.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
            reading.Level.ToString("0.0", CultureInfo.InvariantCulture),
            reading.Temperature.ToString("0.0", CultureInfo.InvariantCulture),
            reading.WaterQuality,
            reading.PumpState
        });

        while (dgvHistory.Rows.Count > MaximumVisibleRows)
        {
            dgvHistory.Rows.RemoveAt(dgvHistory.Rows.Count - 1);
        }

        pictureBoxTank.Invalidate();
        pictureBoxTrend.Invalidate();
    }

    private void btnExportCsv_Click(object? sender, EventArgs e)
    {
        if (_history.Count == 0)
        {
            MessageBox.Show(
                this,
                "Todavía no hay lecturas recibidas para exportar.",
                "Historial vacío",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog saveDialog = new()
        {
            Title = "Exportar historial del tinaco",
            Filter = "Archivo CSV (*.csv)|*.csv",
            DefaultExt = "csv",
            AddExtension = true,
            FileName = $"Historial_Tinaco_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            OverwritePrompt = true
        };

        if (saveDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            using StreamWriter writer = new(
                saveDialog.FileName,
                false,
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

            writer.WriteLine("Fecha y hora,Nivel (%),Temperatura (°C),Calidad del Agua,Estado Bomba");

            foreach (Reading reading in _history)
            {
                string[] fields =
                {
                    EscapeCsv(reading.Timestamp.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
                    reading.Level.ToString("0.0", CultureInfo.InvariantCulture),
                    reading.Temperature.ToString("0.0", CultureInfo.InvariantCulture),
                    EscapeCsv(reading.WaterQuality),
                    EscapeCsv(reading.PumpState)
                };

                writer.WriteLine(string.Join(",", fields));
            }

            MessageBox.Show(
                this,
                $"Se exportaron {_history.Count} lecturas correctamente.\n\nArchivo: {saveDialog.FileName}",
                "Exportación completada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                $"No fue posible guardar el archivo CSV.\n\nDetalle: {exception.Message}",
                "Error al exportar",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static string EscapeCsv(string value)
    {
        return $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
    }

    private void pictureBoxTank_Paint(object? sender, PaintEventArgs e)
    {
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        graphics.Clear(CardColor);

        int tankWidth = Math.Min(178, Math.Max(130, pictureBoxTank.Width / 2));
        int tankHeight = Math.Min(181, Math.Max(135, pictureBoxTank.Height - 36));
        int tankX = (pictureBoxTank.Width - tankWidth) / 2 + 12;
        int tankY = Math.Max(12, (pictureBoxTank.Height - tankHeight) / 2);
        int ellipseHeight = 24;

        Rectangle tankBounds = new(tankX, tankY, tankWidth, tankHeight);
        using GraphicsPath tankPath = new();
        tankPath.AddArc(tankBounds.X, tankBounds.Y, tankBounds.Width, ellipseHeight, 180, 180);
        tankPath.AddLine(
            tankBounds.Right,
            tankBounds.Y + ellipseHeight / 2,
            tankBounds.Right,
            tankBounds.Bottom - ellipseHeight / 2);
        tankPath.AddArc(
            tankBounds.X,
            tankBounds.Bottom - ellipseHeight,
            tankBounds.Width,
            ellipseHeight,
            0,
            180);
        tankPath.AddLine(
            tankBounds.X,
            tankBounds.Bottom - ellipseHeight / 2,
            tankBounds.X,
            tankBounds.Y + ellipseHeight / 2);
        tankPath.CloseFigure();

        double level = _currentReading?.Level ?? 0d;
        float innerTop = tankY + 8;
        float innerBottom = tankY + tankHeight - 8;
        float innerHeight = innerBottom - innerTop;
        float waterHeight = innerHeight * (float)(level / 100d);
        float waterTop = innerBottom - waterHeight;

        graphics.SetClip(tankPath);
        if (waterHeight > 0)
        {
            RectangleF waterRectangle = new(
                tankX + 3,
                waterTop,
                tankWidth - 6,
                waterHeight + 15);
            using LinearGradientBrush waterBrush = new(
                waterRectangle,
                Color.FromArgb(0, 124, 190),
                Color.FromArgb(0, 229, 255),
                LinearGradientMode.Vertical);
            graphics.FillRectangle(waterBrush, waterRectangle);

            using Pen waterLinePen = new(Color.FromArgb(210, 170, 250, 255), 2F);
            graphics.DrawLine(waterLinePen, tankX + 7, waterTop, tankX + tankWidth - 7, waterTop);
        }
        graphics.ResetClip();

        using Pen tankOutlinePen = new(Color.FromArgb(0, 198, 224), 2.2F);
        using Pen tankHighlightPen = new(Color.FromArgb(80, 164, 204, 224), 1F);
        graphics.DrawPath(tankOutlinePen, tankPath);
        graphics.DrawEllipse(tankHighlightPen, tankX + 2, tankY + 1, tankWidth - 4, ellipseHeight - 2);
        graphics.DrawArc(tankHighlightPen, tankX + 2, tankY + tankHeight - ellipseHeight, tankWidth - 4, ellipseHeight - 2, 0, 180);

        using Font tickFont = new("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
        using Font valueFont = new("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point);
        using Font emptyFont = new("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point);
        using SolidBrush tickBrush = new(MutedTextColor);
        using SolidBrush valueBrush = new(Color.White);
        using SolidBrush emptyBrush = new(Color.FromArgb(180, 218, 232, 244));
        using Pen tickPen = new(Color.FromArgb(91, 111, 135), 1F);

        int[] marks = { 100, 75, 50, 25 };
        foreach (int mark in marks)
        {
            float markY = innerBottom - innerHeight * mark / 100F;
            graphics.DrawLine(tickPen, tankX - 17, markY, tankX - 6, markY);
            graphics.DrawString(
                $"{mark}%",
                tickFont,
                tickBrush,
                new RectangleF(3, markY - 9, tankX - 24, 18),
                new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center });
        }

        string percentageText = $"{level.ToString("0", CultureInfo.InvariantCulture)}%";
        using StringFormat centerFormat = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        graphics.DrawString(
            percentageText,
            valueFont,
            valueBrush,
            new RectangleF(tankX + 8, tankY + 42, tankWidth - 16, 42),
            centerFormat);

        if (_currentReading is null)
        {
            graphics.DrawString(
                "ESPERANDO DATOS",
                emptyFont,
                emptyBrush,
                new RectangleF(tankX + 6, tankY + 91, tankWidth - 12, 22),
                centerFormat);
        }
    }

    private void pictureBoxTrend_Paint(object? sender, PaintEventArgs e)
    {
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        graphics.Clear(CardColor);

        int leftMargin = 47;
        int rightMargin = 48;
        int topMargin = 14;
        int bottomMargin = 31;
        Rectangle plotRectangle = new(
            leftMargin,
            topMargin,
            Math.Max(20, pictureBoxTrend.Width - leftMargin - rightMargin),
            Math.Max(20, pictureBoxTrend.Height - topMargin - bottomMargin));

        using Pen gridPen = new(Color.FromArgb(48, 61, 79), 1F);
        using Pen axisPen = new(Color.FromArgb(91, 111, 135), 1F);
        using Font axisFont = new("Segoe UI", 7.5F, FontStyle.Regular, GraphicsUnit.Point);
        using Font emptyFont = new("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        using SolidBrush axisBrush = new(MutedTextColor);
        using SolidBrush emptyBrush = new(Color.FromArgb(145, 162, 184));
        using StringFormat rightAligned = new() { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        using StringFormat leftAligned = new() { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };

        for (int tick = 0; tick <= 4; tick++)
        {
            float y = plotRectangle.Top + plotRectangle.Height * tick / 4F;
            int levelValue = 100 - tick * 25;
            double temperatureValue = 50d - tick * 12.5d;

            graphics.DrawLine(gridPen, plotRectangle.Left, y, plotRectangle.Right, y);
            graphics.DrawString(
                levelValue.ToString(CultureInfo.InvariantCulture),
                axisFont,
                axisBrush,
                new RectangleF(0, y - 8, leftMargin - 7, 16),
                rightAligned);
            graphics.DrawString(
                temperatureValue.ToString("0.#", CultureInfo.InvariantCulture),
                axisFont,
                axisBrush,
                new RectangleF(plotRectangle.Right + 7, y - 8, rightMargin - 8, 16),
                leftAligned);
        }

        graphics.DrawLine(axisPen, plotRectangle.Left, plotRectangle.Top, plotRectangle.Left, plotRectangle.Bottom);
        graphics.DrawLine(axisPen, plotRectangle.Left, plotRectangle.Bottom, plotRectangle.Right, plotRectangle.Bottom);
        graphics.DrawLine(axisPen, plotRectangle.Right, plotRectangle.Top, plotRectangle.Right, plotRectangle.Bottom);

        List<Reading> trendReadings = _history
            .TakeLast(TrendSampleCount)
            .ToList();

        if (trendReadings.Count == 0)
        {
            using StringFormat centerFormat = new()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            graphics.DrawString(
                "Esperando lecturas del STM32...",
                emptyFont,
                emptyBrush,
                plotRectangle,
                centerFormat);
            return;
        }

        PointF[] levelPoints = new PointF[trendReadings.Count];
        PointF[] temperaturePoints = new PointF[trendReadings.Count];

        for (int index = 0; index < trendReadings.Count; index++)
        {
            Reading reading = trendReadings[index];
            float x = trendReadings.Count == 1
                ? plotRectangle.Left + plotRectangle.Width / 2F
                : plotRectangle.Left + plotRectangle.Width * index / (trendReadings.Count - 1F);

            float levelRatio = (float)(Math.Clamp(reading.Level, 0d, 100d) / 100d);
            float temperatureRatio = (float)(Math.Clamp(reading.Temperature, 0d, 50d) / 50d);

            levelPoints[index] = new PointF(
                x,
                plotRectangle.Bottom - plotRectangle.Height * levelRatio);
            temperaturePoints[index] = new PointF(
                x,
                plotRectangle.Bottom - plotRectangle.Height * temperatureRatio);
        }

        using Pen levelPen = new(CyanColor, 2.5F) { LineJoin = LineJoin.Round };
        using Pen temperaturePen = new(AmberColor, 2.5F) { LineJoin = LineJoin.Round };
        graphics.SetClip(plotRectangle);

        DrawTrendSeries(graphics, levelPoints, levelPen);
        DrawTrendSeries(graphics, temperaturePoints, temperaturePen);

        graphics.ResetClip();

        using SolidBrush levelPointBrush = new(CyanColor);
        using SolidBrush temperaturePointBrush = new(AmberColor);
        if (trendReadings.Count > 0)
        {
            PointF lastLevel = levelPoints[^1];
            PointF lastTemperature = temperaturePoints[^1];
            graphics.FillEllipse(levelPointBrush, lastLevel.X - 3.5F, lastLevel.Y - 3.5F, 7F, 7F);
            graphics.FillEllipse(temperaturePointBrush, lastTemperature.X - 3.5F, lastTemperature.Y - 3.5F, 7F, 7F);
        }

        DateTime firstTime = trendReadings[0].Timestamp;
        DateTime lastTime = trendReadings[^1].Timestamp;
        graphics.DrawString(
            firstTime.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
            axisFont,
            axisBrush,
            new RectangleF(plotRectangle.Left - 20, plotRectangle.Bottom + 5, 75, 18),
            leftAligned);
        graphics.DrawString(
            lastTime.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
            axisFont,
            axisBrush,
            new RectangleF(plotRectangle.Right - 55, plotRectangle.Bottom + 5, 75, 18),
            rightAligned);
    }

    private static void DrawTrendSeries(Graphics graphics, PointF[] points, Pen pen)
    {
        if (points.Length >= 3)
        {
            graphics.DrawCurve(pen, points, 0.25F);
        }
        else if (points.Length == 2)
        {
            graphics.DrawLine(pen, points[0], points[1]);
        }
        else if (points.Length == 1)
        {
            using SolidBrush pointBrush = new(pen.Color);
            graphics.FillEllipse(pointBrush, points[0].X - 3.5F, points[0].Y - 3.5F, 7F, 7F);
        }
    }

    private sealed record Reading(
        DateTime Timestamp,
        double Level,
        double Temperature,
        string WaterQuality,
        string PumpState);
}
