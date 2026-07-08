namespace ApiStressTester;

partial class MainForm
{
    private TableLayoutPanel _rootLayout = null!;
    private TableLayoutPanel _inputLayout = null!;
    private TabControl _inputTabs = null!;
    private TabPage _basicTab = null!;
    private TabPage _advancedTab = null!;
    private TableLayoutPanel _basicLayout = null!;
    private TableLayoutPanel _advancedLayout = null!;
    private TableLayoutPanel _settingsLayout = null!;
    private TableLayoutPanel _buttonLayoutOne = null!;
    private TableLayoutPanel _buttonLayoutTwo = null!;
    private TableLayoutPanel _resultsLayout = null!;
    private TableLayoutPanel _metricsLayout = null!;
    private TableLayoutPanel _breakdownChartLayout = null!;
    private Panel _progressPanel = null!;
    private TabControl _bottomTabs = null!;
    private TabPage _errorsTab = null!;
    private TabPage _summaryTab = null!;
    private Label _warningLabel = null!;
    private Label _urlLabel = null!;
    private Label _methodLabel = null!;
    private Label _headersLabel = null!;
    private Label _bodyLabel = null!;
    private Label _totalRequestsLabel = null!;
    private Label _concurrentUsersLabel = null!;
    private Label _delayLabel = null!;
    private Label _timeoutLabel = null!;
    private TextBox _exampleTextBox = null!;

    private TextBox _urlTextBox = null!;
    private ComboBox _methodComboBox = null!;
    private TextBox _headersTextBox = null!;
    private TextBox _bodyTextBox = null!;
    private NumericUpDown _totalRequestsInput = null!;
    private NumericUpDown _concurrentUsersInput = null!;
    private NumericUpDown _delayInput = null!;
    private NumericUpDown _timeoutInput = null!;
    private Button _startButton = null!;
    private Button _stopButton = null!;
    private Button _clearButton = null!;
    private Button _exportCsvButton = null!;
    private Button _exportSummaryButton = null!;
    private ProgressBar _progressBar = null!;
    private Label _progressLabel = null!;
    private Label _completedLabel = null!;
    private Label _successLabel = null!;
    private Label _failedLabel = null!;
    private Label _averageLabel = null!;
    private Label _minLabel = null!;
    private Label _maxLabel = null!;
    private Label _rpsLabel = null!;
    private TextBox _statusBreakdownTextBox = null!;
    private DataGridView _resultsGrid = null!;
    private DataGridView _errorsGrid = null!;
    private TextBox _summaryTextBox = null!;
    private Panel _chartPanel = null!;

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        _rootLayout = new TableLayoutPanel();
        _inputLayout = new TableLayoutPanel();
        _warningLabel = new Label();
        _inputTabs = new TabControl();
        _basicTab = new TabPage();
        _basicLayout = new TableLayoutPanel();
        _urlLabel = new Label();
        _urlTextBox = new TextBox();
        _methodLabel = new Label();
        _methodComboBox = new ComboBox();
        _settingsLayout = new TableLayoutPanel();
        _totalRequestsLabel = new Label();
        _totalRequestsInput = new NumericUpDown();
        _concurrentUsersLabel = new Label();
        _concurrentUsersInput = new NumericUpDown();
        _delayLabel = new Label();
        _delayInput = new NumericUpDown();
        _timeoutLabel = new Label();
        _timeoutInput = new NumericUpDown();
        _buttonLayoutOne = new TableLayoutPanel();
        _startButton = new Button();
        _stopButton = new Button();
        _advancedTab = new TabPage();
        _advancedLayout = new TableLayoutPanel();
        _headersLabel = new Label();
        _headersTextBox = new TextBox();
        _bodyLabel = new Label();
        _bodyTextBox = new TextBox();
        _buttonLayoutTwo = new TableLayoutPanel();
        _clearButton = new Button();
        _exportCsvButton = new Button();
        _exportSummaryButton = new Button();
        _exampleTextBox = new TextBox();
        _resultsLayout = new TableLayoutPanel();
        _progressPanel = new Panel();
        _progressBar = new ProgressBar();
        _progressLabel = new Label();
        _metricsLayout = new TableLayoutPanel();
        _completedLabel = new Label();
        _successLabel = new Label();
        _failedLabel = new Label();
        _rpsLabel = new Label();
        _averageLabel = new Label();
        _minLabel = new Label();
        _maxLabel = new Label();
        _breakdownChartLayout = new TableLayoutPanel();
        _statusBreakdownTextBox = new TextBox();
        _chartPanel = new Panel();
        _resultsGrid = new DataGridView();
        dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
        _bottomTabs = new TabControl();
        _errorsTab = new TabPage();
        _errorsGrid = new DataGridView();
        dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
        _summaryTab = new TabPage();
        _summaryTextBox = new TextBox();
        _rootLayout.SuspendLayout();
        _inputLayout.SuspendLayout();
        _inputTabs.SuspendLayout();
        _basicTab.SuspendLayout();
        _basicLayout.SuspendLayout();
        _settingsLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_totalRequestsInput).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_concurrentUsersInput).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_delayInput).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_timeoutInput).BeginInit();
        _buttonLayoutOne.SuspendLayout();
        _advancedTab.SuspendLayout();
        _advancedLayout.SuspendLayout();
        _buttonLayoutTwo.SuspendLayout();
        _resultsLayout.SuspendLayout();
        _progressPanel.SuspendLayout();
        _metricsLayout.SuspendLayout();
        _breakdownChartLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_resultsGrid).BeginInit();
        _bottomTabs.SuspendLayout();
        _errorsTab.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_errorsGrid).BeginInit();
        _summaryTab.SuspendLayout();
        SuspendLayout();
        // 
        // _rootLayout
        // 
        _rootLayout.ColumnCount = 2;
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 480F));
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _rootLayout.Controls.Add(_inputLayout, 0, 0);
        _rootLayout.Controls.Add(_resultsLayout, 1, 0);
        _rootLayout.Dock = DockStyle.Fill;
        _rootLayout.Location = new Point(0, 0);
        _rootLayout.Margin = new Padding(3, 4, 3, 4);
        _rootLayout.Name = "_rootLayout";
        _rootLayout.Padding = new Padding(14, 16, 14, 16);
        _rootLayout.RowCount = 1;
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _rootLayout.Size = new Size(1605, 1055);
        _rootLayout.TabIndex = 0;
        // 
        // _inputLayout
        // 
        _inputLayout.ColumnCount = 1;
        _inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _inputLayout.Controls.Add(_warningLabel, 0, 0);
        _inputLayout.Controls.Add(_inputTabs, 0, 1);
        _inputLayout.Dock = DockStyle.Fill;
        _inputLayout.Location = new Point(17, 20);
        _inputLayout.Margin = new Padding(3, 4, 3, 4);
        _inputLayout.Name = "_inputLayout";
        _inputLayout.Padding = new Padding(0, 0, 14, 0);
        _inputLayout.RowCount = 2;
        _inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
        _inputLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _inputLayout.Size = new Size(474, 1015);
        _inputLayout.TabIndex = 0;
        // 
        // _warningLabel
        // 
        _warningLabel.Dock = DockStyle.Fill;
        _warningLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _warningLabel.ForeColor = Color.DarkRed;
        _warningLabel.Location = new Point(3, 0);
        _warningLabel.Name = "_warningLabel";
        _warningLabel.Size = new Size(454, 69);
        _warningLabel.TabIndex = 0;
        _warningLabel.Text = "Responsible use: test only APIs you own or have explicit permission to test.";
        _warningLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _inputTabs
        // 
        _inputTabs.Controls.Add(_basicTab);
        _inputTabs.Controls.Add(_advancedTab);
        _inputTabs.Dock = DockStyle.Fill;
        _inputTabs.Location = new Point(3, 72);
        _inputTabs.Name = "_inputTabs";
        _inputTabs.SelectedIndex = 0;
        _inputTabs.Size = new Size(454, 940);
        _inputTabs.TabIndex = 1;
        // 
        // _basicTab
        // 
        _basicTab.Controls.Add(_basicLayout);
        _basicTab.Location = new Point(4, 29);
        _basicTab.Name = "_basicTab";
        _basicTab.Padding = new Padding(8);
        _basicTab.Size = new Size(446, 907);
        _basicTab.TabIndex = 0;
        _basicTab.Text = "Basic";
        _basicTab.UseVisualStyleBackColor = true;
        // 
        // _basicLayout
        // 
        _basicLayout.ColumnCount = 1;
        _basicLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _basicLayout.Controls.Add(_urlLabel, 0, 0);
        _basicLayout.Controls.Add(_urlTextBox, 0, 1);
        _basicLayout.Controls.Add(_methodLabel, 0, 2);
        _basicLayout.Controls.Add(_methodComboBox, 0, 3);
        _basicLayout.Controls.Add(_settingsLayout, 0, 4);
        _basicLayout.Controls.Add(_buttonLayoutOne, 0, 5);
        _basicLayout.Dock = DockStyle.Fill;
        _basicLayout.Location = new Point(8, 8);
        _basicLayout.Name = "_basicLayout";
        _basicLayout.RowCount = 7;
        _basicLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        _basicLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        _basicLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        _basicLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        _basicLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 184F));
        _basicLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        _basicLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _basicLayout.Size = new Size(430, 891);
        _basicLayout.TabIndex = 100;
        // 
        // _urlLabel
        // 
        _urlLabel.AutoSize = true;
        _urlLabel.Dock = DockStyle.Fill;
        _urlLabel.Location = new Point(3, 0);
        _urlLabel.Name = "_urlLabel";
        _urlLabel.Size = new Size(424, 28);
        _urlLabel.TabIndex = 1;
        _urlLabel.Text = "API URL";
        _urlLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // _urlTextBox
        // 
        _urlTextBox.Dock = DockStyle.Fill;
        _urlTextBox.Location = new Point(3, 32);
        _urlTextBox.Margin = new Padding(3, 4, 3, 4);
        _urlTextBox.Name = "_urlTextBox";
        _urlTextBox.Size = new Size(424, 27);
        _urlTextBox.TabIndex = 2;
        _urlTextBox.Text = "https://localhost:5001/api/health";
        // 
        // _methodLabel
        // 
        _methodLabel.AutoSize = true;
        _methodLabel.Dock = DockStyle.Fill;
        _methodLabel.Location = new Point(3, 68);
        _methodLabel.Name = "_methodLabel";
        _methodLabel.Size = new Size(424, 28);
        _methodLabel.TabIndex = 3;
        _methodLabel.Text = "HTTP Method";
        _methodLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // _methodComboBox
        // 
        _methodComboBox.Dock = DockStyle.Fill;
        _methodComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _methodComboBox.FormattingEnabled = true;
        _methodComboBox.Items.AddRange(new object[] { "GET", "POST", "PUT", "PATCH", "DELETE" });
        _methodComboBox.Location = new Point(3, 100);
        _methodComboBox.Margin = new Padding(3, 4, 3, 4);
        _methodComboBox.Name = "_methodComboBox";
        _methodComboBox.Size = new Size(424, 28);
        _methodComboBox.TabIndex = 4;
        _methodComboBox.SelectedIndexChanged += MethodComboBox_SelectedIndexChanged;
        // 
        // _settingsLayout
        // 
        _settingsLayout.ColumnCount = 2;
        _settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        _settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        _settingsLayout.Controls.Add(_totalRequestsLabel, 0, 0);
        _settingsLayout.Controls.Add(_totalRequestsInput, 1, 0);
        _settingsLayout.Controls.Add(_concurrentUsersLabel, 0, 1);
        _settingsLayout.Controls.Add(_concurrentUsersInput, 1, 1);
        _settingsLayout.Controls.Add(_delayLabel, 0, 2);
        _settingsLayout.Controls.Add(_delayInput, 1, 2);
        _settingsLayout.Controls.Add(_timeoutLabel, 0, 3);
        _settingsLayout.Controls.Add(_timeoutInput, 1, 3);
        _settingsLayout.Dock = DockStyle.Fill;
        _settingsLayout.Location = new Point(3, 140);
        _settingsLayout.Margin = new Padding(3, 4, 3, 4);
        _settingsLayout.Name = "_settingsLayout";
        _settingsLayout.Padding = new Padding(0, 8, 0, 8);
        _settingsLayout.RowCount = 4;
        _settingsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _settingsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _settingsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _settingsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _settingsLayout.Size = new Size(424, 176);
        _settingsLayout.TabIndex = 9;
        // 
        // _totalRequestsLabel
        // 
        _totalRequestsLabel.AutoSize = true;
        _totalRequestsLabel.Dock = DockStyle.Fill;
        _totalRequestsLabel.Location = new Point(3, 8);
        _totalRequestsLabel.Name = "_totalRequestsLabel";
        _totalRequestsLabel.Padding = new Padding(0, 4, 8, 4);
        _totalRequestsLabel.Size = new Size(248, 40);
        _totalRequestsLabel.TabIndex = 0;
        _totalRequestsLabel.Text = "Number of requests";
        _totalRequestsLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _totalRequestsInput
        // 
        _totalRequestsInput.Dock = DockStyle.Fill;
        _totalRequestsInput.Location = new Point(257, 12);
        _totalRequestsInput.Margin = new Padding(3, 4, 3, 4);
        _totalRequestsInput.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        _totalRequestsInput.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _totalRequestsInput.Name = "_totalRequestsInput";
        _totalRequestsInput.Size = new Size(164, 27);
        _totalRequestsInput.TabIndex = 1;
        _totalRequestsInput.ThousandsSeparator = true;
        _totalRequestsInput.Value = new decimal(new int[] { 100, 0, 0, 0 });
        // 
        // _concurrentUsersLabel
        // 
        _concurrentUsersLabel.AutoSize = true;
        _concurrentUsersLabel.Dock = DockStyle.Fill;
        _concurrentUsersLabel.Location = new Point(3, 48);
        _concurrentUsersLabel.Name = "_concurrentUsersLabel";
        _concurrentUsersLabel.Padding = new Padding(0, 4, 8, 4);
        _concurrentUsersLabel.Size = new Size(248, 40);
        _concurrentUsersLabel.TabIndex = 2;
        _concurrentUsersLabel.Text = "Concurrent users";
        _concurrentUsersLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _concurrentUsersInput
        // 
        _concurrentUsersInput.Dock = DockStyle.Fill;
        _concurrentUsersInput.Location = new Point(257, 52);
        _concurrentUsersInput.Margin = new Padding(3, 4, 3, 4);
        _concurrentUsersInput.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        _concurrentUsersInput.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _concurrentUsersInput.Name = "_concurrentUsersInput";
        _concurrentUsersInput.Size = new Size(164, 27);
        _concurrentUsersInput.TabIndex = 3;
        _concurrentUsersInput.ThousandsSeparator = true;
        _concurrentUsersInput.Value = new decimal(new int[] { 10, 0, 0, 0 });
        // 
        // _delayLabel
        // 
        _delayLabel.AutoSize = true;
        _delayLabel.Dock = DockStyle.Fill;
        _delayLabel.Location = new Point(3, 88);
        _delayLabel.Name = "_delayLabel";
        _delayLabel.Padding = new Padding(0, 4, 8, 4);
        _delayLabel.Size = new Size(248, 40);
        _delayLabel.TabIndex = 4;
        _delayLabel.Text = "Delay between requests (ms)";
        _delayLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _delayInput
        // 
        _delayInput.Dock = DockStyle.Fill;
        _delayInput.Location = new Point(257, 92);
        _delayInput.Margin = new Padding(3, 4, 3, 4);
        _delayInput.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
        _delayInput.Name = "_delayInput";
        _delayInput.Size = new Size(164, 27);
        _delayInput.TabIndex = 5;
        _delayInput.ThousandsSeparator = true;
        // 
        // _timeoutLabel
        // 
        _timeoutLabel.AutoSize = true;
        _timeoutLabel.Dock = DockStyle.Fill;
        _timeoutLabel.Location = new Point(3, 128);
        _timeoutLabel.Name = "_timeoutLabel";
        _timeoutLabel.Padding = new Padding(0, 4, 8, 4);
        _timeoutLabel.Size = new Size(248, 40);
        _timeoutLabel.TabIndex = 6;
        _timeoutLabel.Text = "Timeout (seconds)";
        _timeoutLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _timeoutInput
        // 
        _timeoutInput.Dock = DockStyle.Fill;
        _timeoutInput.Location = new Point(257, 132);
        _timeoutInput.Margin = new Padding(3, 4, 3, 4);
        _timeoutInput.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
        _timeoutInput.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _timeoutInput.Name = "_timeoutInput";
        _timeoutInput.Size = new Size(164, 27);
        _timeoutInput.TabIndex = 7;
        _timeoutInput.Value = new decimal(new int[] { 30, 0, 0, 0 });
        // 
        // _buttonLayoutOne
        // 
        _buttonLayoutOne.ColumnCount = 2;
        _buttonLayoutOne.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _buttonLayoutOne.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _buttonLayoutOne.Controls.Add(_startButton, 0, 0);
        _buttonLayoutOne.Controls.Add(_stopButton, 1, 0);
        _buttonLayoutOne.Dock = DockStyle.Top;
        _buttonLayoutOne.Location = new Point(3, 324);
        _buttonLayoutOne.Margin = new Padding(3, 4, 3, 4);
        _buttonLayoutOne.Name = "_buttonLayoutOne";
        _buttonLayoutOne.RowCount = 1;
        _buttonLayoutOne.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _buttonLayoutOne.Size = new Size(424, 40);
        _buttonLayoutOne.TabIndex = 10;
        // 
        // _startButton
        // 
        _startButton.Dock = DockStyle.Fill;
        _startButton.Location = new Point(3, 4);
        _startButton.Margin = new Padding(3, 4, 3, 4);
        _startButton.Name = "_startButton";
        _startButton.Size = new Size(206, 32);
        _startButton.TabIndex = 0;
        _startButton.Text = "Start test";
        _startButton.UseVisualStyleBackColor = true;
        _startButton.Click += StartButton_Click;
        // 
        // _stopButton
        // 
        _stopButton.Dock = DockStyle.Fill;
        _stopButton.Location = new Point(215, 4);
        _stopButton.Margin = new Padding(3, 4, 3, 4);
        _stopButton.Name = "_stopButton";
        _stopButton.Size = new Size(206, 32);
        _stopButton.TabIndex = 1;
        _stopButton.Text = "Stop";
        _stopButton.UseVisualStyleBackColor = true;
        _stopButton.Click += StopButton_Click;
        // 
        // _advancedTab
        // 
        _advancedTab.Controls.Add(_advancedLayout);
        _advancedTab.Location = new Point(4, 29);
        _advancedTab.Name = "_advancedTab";
        _advancedTab.Padding = new Padding(8);
        _advancedTab.Size = new Size(446, 907);
        _advancedTab.TabIndex = 1;
        _advancedTab.Text = "Advanced";
        _advancedTab.UseVisualStyleBackColor = true;
        // 
        // _advancedLayout
        // 
        _advancedLayout.ColumnCount = 1;
        _advancedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _advancedLayout.Controls.Add(_headersLabel, 0, 0);
        _advancedLayout.Controls.Add(_headersTextBox, 0, 1);
        _advancedLayout.Controls.Add(_bodyLabel, 0, 2);
        _advancedLayout.Controls.Add(_bodyTextBox, 0, 3);
        _advancedLayout.Controls.Add(_buttonLayoutTwo, 0, 4);
        _advancedLayout.Controls.Add(_exportSummaryButton, 0, 5);
        _advancedLayout.Controls.Add(_exampleTextBox, 0, 6);
        _advancedLayout.Dock = DockStyle.Fill;
        _advancedLayout.Location = new Point(8, 8);
        _advancedLayout.Name = "_advancedLayout";
        _advancedLayout.RowCount = 7;
        _advancedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        _advancedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
        _advancedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        _advancedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220F));
        _advancedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        _advancedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        _advancedLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _advancedLayout.Size = new Size(430, 891);
        _advancedLayout.TabIndex = 110;
        // 
        // _headersLabel
        // 
        _headersLabel.AutoSize = true;
        _headersLabel.Dock = DockStyle.Fill;
        _headersLabel.Location = new Point(3, 0);
        _headersLabel.Name = "_headersLabel";
        _headersLabel.Size = new Size(424, 28);
        _headersLabel.TabIndex = 5;
        _headersLabel.Text = "Headers (one per line, Name: Value)";
        _headersLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // _headersTextBox
        // 
        _headersTextBox.Dock = DockStyle.Fill;
        _headersTextBox.Font = new Font("Consolas", 9F);
        _headersTextBox.Location = new Point(3, 32);
        _headersTextBox.Margin = new Padding(3, 4, 3, 4);
        _headersTextBox.Multiline = true;
        _headersTextBox.Name = "_headersTextBox";
        _headersTextBox.ScrollBars = ScrollBars.Vertical;
        _headersTextBox.Size = new Size(424, 152);
        _headersTextBox.TabIndex = 6;
        _headersTextBox.Text = "Accept: application/json";
        // 
        // _bodyLabel
        // 
        _bodyLabel.AutoSize = true;
        _bodyLabel.Dock = DockStyle.Fill;
        _bodyLabel.Location = new Point(3, 188);
        _bodyLabel.Name = "_bodyLabel";
        _bodyLabel.Size = new Size(424, 28);
        _bodyLabel.TabIndex = 7;
        _bodyLabel.Text = "Request Body JSON";
        _bodyLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // _bodyTextBox
        // 
        _bodyTextBox.Dock = DockStyle.Fill;
        _bodyTextBox.Font = new Font("Consolas", 9F);
        _bodyTextBox.Location = new Point(3, 220);
        _bodyTextBox.Margin = new Padding(3, 4, 3, 4);
        _bodyTextBox.Multiline = true;
        _bodyTextBox.Name = "_bodyTextBox";
        _bodyTextBox.ScrollBars = ScrollBars.Vertical;
        _bodyTextBox.Size = new Size(424, 212);
        _bodyTextBox.TabIndex = 8;
        _bodyTextBox.Text = "{\r\n  \"name\": \"Stress Test\",\r\n  \"message\": \"Testing API performance\"\r\n}";
        // 
        // _buttonLayoutTwo
        // 
        _buttonLayoutTwo.ColumnCount = 2;
        _buttonLayoutTwo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _buttonLayoutTwo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _buttonLayoutTwo.Controls.Add(_clearButton, 0, 0);
        _buttonLayoutTwo.Controls.Add(_exportCsvButton, 1, 0);
        _buttonLayoutTwo.Dock = DockStyle.Fill;
        _buttonLayoutTwo.Location = new Point(3, 440);
        _buttonLayoutTwo.Margin = new Padding(3, 4, 3, 4);
        _buttonLayoutTwo.Name = "_buttonLayoutTwo";
        _buttonLayoutTwo.RowCount = 1;
        _buttonLayoutTwo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _buttonLayoutTwo.Size = new Size(424, 40);
        _buttonLayoutTwo.TabIndex = 11;
        // 
        // _clearButton
        // 
        _clearButton.Dock = DockStyle.Fill;
        _clearButton.Location = new Point(3, 4);
        _clearButton.Margin = new Padding(3, 4, 3, 4);
        _clearButton.Name = "_clearButton";
        _clearButton.Size = new Size(206, 32);
        _clearButton.TabIndex = 0;
        _clearButton.Text = "Clear";
        _clearButton.UseVisualStyleBackColor = true;
        _clearButton.Click += ClearButton_Click;
        // 
        // _exportCsvButton
        // 
        _exportCsvButton.Dock = DockStyle.Fill;
        _exportCsvButton.Location = new Point(215, 4);
        _exportCsvButton.Margin = new Padding(3, 4, 3, 4);
        _exportCsvButton.Name = "_exportCsvButton";
        _exportCsvButton.Size = new Size(206, 32);
        _exportCsvButton.TabIndex = 1;
        _exportCsvButton.Text = "Export CSV";
        _exportCsvButton.UseVisualStyleBackColor = true;
        _exportCsvButton.Click += ExportCsvButton_Click;
        // 
        // _exportSummaryButton
        // 
        _exportSummaryButton.Dock = DockStyle.Top;
        _exportSummaryButton.Location = new Point(3, 488);
        _exportSummaryButton.Margin = new Padding(3, 4, 3, 4);
        _exportSummaryButton.Name = "_exportSummaryButton";
        _exportSummaryButton.Size = new Size(424, 36);
        _exportSummaryButton.TabIndex = 12;
        _exportSummaryButton.Text = "Export summary";
        _exportSummaryButton.UseVisualStyleBackColor = true;
        _exportSummaryButton.Click += ExportSummaryButton_Click;
        // 
        // _exampleTextBox
        // 
        _exampleTextBox.Dock = DockStyle.Fill;
        _exampleTextBox.Font = new Font("Consolas", 9F);
        _exampleTextBox.Location = new Point(3, 532);
        _exampleTextBox.Margin = new Padding(3, 4, 3, 4);
        _exampleTextBox.Multiline = true;
        _exampleTextBox.Name = "_exampleTextBox";
        _exampleTextBox.ReadOnly = true;
        _exampleTextBox.ScrollBars = ScrollBars.Vertical;
        _exampleTextBox.Size = new Size(424, 355);
        _exampleTextBox.TabIndex = 13;
        _exampleTextBox.Text = resources.GetString("_exampleTextBox.Text");
        // 
        // _resultsLayout
        // 
        _resultsLayout.ColumnCount = 1;
        _resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _resultsLayout.Controls.Add(_progressPanel, 0, 0);
        _resultsLayout.Controls.Add(_metricsLayout, 0, 1);
        _resultsLayout.Controls.Add(_breakdownChartLayout, 0, 2);
        _resultsLayout.Controls.Add(_resultsGrid, 0, 3);
        _resultsLayout.Controls.Add(_bottomTabs, 0, 4);
        _resultsLayout.Dock = DockStyle.Fill;
        _resultsLayout.Location = new Point(497, 20);
        _resultsLayout.Margin = new Padding(3, 4, 3, 4);
        _resultsLayout.Name = "_resultsLayout";
        _resultsLayout.RowCount = 5;
        _resultsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        _resultsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 147F));
        _resultsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 200F));
        _resultsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _resultsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 200F));
        _resultsLayout.Size = new Size(1091, 1015);
        _resultsLayout.TabIndex = 1;
        // 
        // _progressPanel
        // 
        _progressPanel.Controls.Add(_progressBar);
        _progressPanel.Controls.Add(_progressLabel);
        _progressPanel.Dock = DockStyle.Fill;
        _progressPanel.Location = new Point(3, 4);
        _progressPanel.Margin = new Padding(3, 4, 3, 4);
        _progressPanel.Name = "_progressPanel";
        _progressPanel.Size = new Size(1085, 64);
        _progressPanel.TabIndex = 0;
        // 
        // _progressBar
        // 
        _progressBar.Dock = DockStyle.Bottom;
        _progressBar.Location = new Point(0, 35);
        _progressBar.Margin = new Padding(3, 4, 3, 4);
        _progressBar.Name = "_progressBar";
        _progressBar.Size = new Size(1085, 29);
        _progressBar.TabIndex = 0;
        // 
        // _progressLabel
        // 
        _progressLabel.AutoSize = true;
        _progressLabel.Dock = DockStyle.Top;
        _progressLabel.Location = new Point(0, 0);
        _progressLabel.Name = "_progressLabel";
        _progressLabel.Padding = new Padding(0, 5, 0, 8);
        _progressLabel.Size = new Size(92, 33);
        _progressLabel.TabIndex = 1;
        _progressLabel.Text = "Progress: 0%";
        // 
        // _metricsLayout
        // 
        _metricsLayout.ColumnCount = 4;
        _metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _metricsLayout.Controls.Add(_completedLabel, 0, 0);
        _metricsLayout.Controls.Add(_successLabel, 1, 0);
        _metricsLayout.Controls.Add(_failedLabel, 2, 0);
        _metricsLayout.Controls.Add(_rpsLabel, 3, 0);
        _metricsLayout.Controls.Add(_averageLabel, 0, 1);
        _metricsLayout.Controls.Add(_minLabel, 1, 1);
        _metricsLayout.Controls.Add(_maxLabel, 2, 1);
        _metricsLayout.Dock = DockStyle.Fill;
        _metricsLayout.Location = new Point(3, 76);
        _metricsLayout.Margin = new Padding(3, 4, 3, 4);
        _metricsLayout.Name = "_metricsLayout";
        _metricsLayout.Padding = new Padding(0, 8, 0, 11);
        _metricsLayout.RowCount = 2;
        _metricsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        _metricsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        _metricsLayout.Size = new Size(1085, 139);
        _metricsLayout.TabIndex = 1;
        // 
        // _completedLabel
        // 
        _completedLabel.Dock = DockStyle.Fill;
        _completedLabel.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
        _completedLabel.Location = new Point(3, 8);
        _completedLabel.Name = "_completedLabel";
        _completedLabel.Size = new Size(265, 60);
        _completedLabel.TabIndex = 0;
        _completedLabel.Text = "Completed: 0";
        _completedLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _successLabel
        // 
        _successLabel.Dock = DockStyle.Fill;
        _successLabel.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
        _successLabel.Location = new Point(274, 8);
        _successLabel.Name = "_successLabel";
        _successLabel.Size = new Size(265, 60);
        _successLabel.TabIndex = 1;
        _successLabel.Text = "Successful: 0";
        _successLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _failedLabel
        // 
        _failedLabel.Dock = DockStyle.Fill;
        _failedLabel.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
        _failedLabel.Location = new Point(545, 8);
        _failedLabel.Name = "_failedLabel";
        _failedLabel.Size = new Size(265, 60);
        _failedLabel.TabIndex = 2;
        _failedLabel.Text = "Failed: 0";
        _failedLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _rpsLabel
        // 
        _rpsLabel.Dock = DockStyle.Fill;
        _rpsLabel.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
        _rpsLabel.Location = new Point(816, 8);
        _rpsLabel.Name = "_rpsLabel";
        _rpsLabel.Size = new Size(266, 60);
        _rpsLabel.TabIndex = 3;
        _rpsLabel.Text = "Requests/sec: 0.00";
        _rpsLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _averageLabel
        // 
        _averageLabel.Dock = DockStyle.Fill;
        _averageLabel.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
        _averageLabel.Location = new Point(3, 68);
        _averageLabel.Name = "_averageLabel";
        _averageLabel.Size = new Size(265, 60);
        _averageLabel.TabIndex = 4;
        _averageLabel.Text = "Average ms: 0.00";
        _averageLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _minLabel
        // 
        _minLabel.Dock = DockStyle.Fill;
        _minLabel.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
        _minLabel.Location = new Point(274, 68);
        _minLabel.Name = "_minLabel";
        _minLabel.Size = new Size(265, 60);
        _minLabel.TabIndex = 5;
        _minLabel.Text = "Min ms: 0";
        _minLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _maxLabel
        // 
        _maxLabel.Dock = DockStyle.Fill;
        _maxLabel.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
        _maxLabel.Location = new Point(545, 68);
        _maxLabel.Name = "_maxLabel";
        _maxLabel.Size = new Size(265, 60);
        _maxLabel.TabIndex = 6;
        _maxLabel.Text = "Max ms: 0";
        _maxLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _breakdownChartLayout
        // 
        _breakdownChartLayout.ColumnCount = 2;
        _breakdownChartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 274F));
        _breakdownChartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _breakdownChartLayout.Controls.Add(_statusBreakdownTextBox, 0, 0);
        _breakdownChartLayout.Controls.Add(_chartPanel, 1, 0);
        _breakdownChartLayout.Dock = DockStyle.Fill;
        _breakdownChartLayout.Location = new Point(3, 223);
        _breakdownChartLayout.Margin = new Padding(3, 4, 3, 4);
        _breakdownChartLayout.Name = "_breakdownChartLayout";
        _breakdownChartLayout.Padding = new Padding(0, 0, 0, 11);
        _breakdownChartLayout.RowCount = 1;
        _breakdownChartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _breakdownChartLayout.Size = new Size(1085, 192);
        _breakdownChartLayout.TabIndex = 2;
        // 
        // _statusBreakdownTextBox
        // 
        _statusBreakdownTextBox.Dock = DockStyle.Fill;
        _statusBreakdownTextBox.Font = new Font("Consolas", 9F);
        _statusBreakdownTextBox.Location = new Point(3, 4);
        _statusBreakdownTextBox.Margin = new Padding(3, 4, 3, 4);
        _statusBreakdownTextBox.Multiline = true;
        _statusBreakdownTextBox.Name = "_statusBreakdownTextBox";
        _statusBreakdownTextBox.ReadOnly = true;
        _statusBreakdownTextBox.ScrollBars = ScrollBars.Vertical;
        _statusBreakdownTextBox.Size = new Size(268, 173);
        _statusBreakdownTextBox.TabIndex = 0;
        _statusBreakdownTextBox.Text = "Status codes\r\n";
        // 
        // _chartPanel
        // 
        _chartPanel.BackColor = Color.White;
        _chartPanel.BorderStyle = BorderStyle.FixedSingle;
        _chartPanel.Dock = DockStyle.Fill;
        _chartPanel.Location = new Point(277, 4);
        _chartPanel.Margin = new Padding(3, 4, 3, 4);
        _chartPanel.Name = "_chartPanel";
        _chartPanel.Size = new Size(805, 173);
        _chartPanel.TabIndex = 1;
        _chartPanel.Paint += ChartPanel_Paint;
        // 
        // _resultsGrid
        // 
        _resultsGrid.AllowUserToAddRows = false;
        _resultsGrid.AllowUserToDeleteRows = false;
        _resultsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _resultsGrid.ColumnHeadersHeight = 29;
        _resultsGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn11 });
        _resultsGrid.Dock = DockStyle.Fill;
        _resultsGrid.Location = new Point(3, 423);
        _resultsGrid.Margin = new Padding(3, 4, 3, 4);
        _resultsGrid.Name = "_resultsGrid";
        _resultsGrid.ReadOnly = true;
        _resultsGrid.RowHeadersVisible = false;
        _resultsGrid.RowHeadersWidth = 51;
        _resultsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _resultsGrid.Size = new Size(1085, 388);
        _resultsGrid.TabIndex = 3;
        // 
        // dataGridViewTextBoxColumn4
        // 
        dataGridViewTextBoxColumn4.HeaderText = "Request #";
        dataGridViewTextBoxColumn4.MinimumWidth = 6;
        dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
        dataGridViewTextBoxColumn4.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn5
        // 
        dataGridViewTextBoxColumn5.HeaderText = "Method";
        dataGridViewTextBoxColumn5.MinimumWidth = 6;
        dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
        dataGridViewTextBoxColumn5.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn6
        // 
        dataGridViewTextBoxColumn6.HeaderText = "URL";
        dataGridViewTextBoxColumn6.MinimumWidth = 6;
        dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
        dataGridViewTextBoxColumn6.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn7
        // 
        dataGridViewTextBoxColumn7.HeaderText = "Status";
        dataGridViewTextBoxColumn7.MinimumWidth = 6;
        dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
        dataGridViewTextBoxColumn7.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn8
        // 
        dataGridViewTextBoxColumn8.HeaderText = "Success";
        dataGridViewTextBoxColumn8.MinimumWidth = 6;
        dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
        dataGridViewTextBoxColumn8.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn9
        // 
        dataGridViewTextBoxColumn9.HeaderText = "Response ms";
        dataGridViewTextBoxColumn9.MinimumWidth = 6;
        dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
        dataGridViewTextBoxColumn9.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn10
        // 
        dataGridViewTextBoxColumn10.HeaderText = "Error";
        dataGridViewTextBoxColumn10.MinimumWidth = 6;
        dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
        dataGridViewTextBoxColumn10.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn11
        // 
        dataGridViewTextBoxColumn11.HeaderText = "Timestamp";
        dataGridViewTextBoxColumn11.MinimumWidth = 6;
        dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
        dataGridViewTextBoxColumn11.ReadOnly = true;
        // 
        // _bottomTabs
        // 
        _bottomTabs.Controls.Add(_errorsTab);
        _bottomTabs.Controls.Add(_summaryTab);
        _bottomTabs.Dock = DockStyle.Fill;
        _bottomTabs.Location = new Point(3, 819);
        _bottomTabs.Margin = new Padding(3, 4, 3, 4);
        _bottomTabs.Name = "_bottomTabs";
        _bottomTabs.SelectedIndex = 0;
        _bottomTabs.Size = new Size(1085, 192);
        _bottomTabs.TabIndex = 4;
        // 
        // _errorsTab
        // 
        _errorsTab.Controls.Add(_errorsGrid);
        _errorsTab.Location = new Point(4, 29);
        _errorsTab.Margin = new Padding(3, 4, 3, 4);
        _errorsTab.Name = "_errorsTab";
        _errorsTab.Size = new Size(1077, 159);
        _errorsTab.TabIndex = 0;
        _errorsTab.Text = "Errors";
        _errorsTab.UseVisualStyleBackColor = true;
        // 
        // _errorsGrid
        // 
        _errorsGrid.AllowUserToAddRows = false;
        _errorsGrid.AllowUserToDeleteRows = false;
        _errorsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _errorsGrid.ColumnHeadersHeight = 29;
        _errorsGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
        _errorsGrid.Dock = DockStyle.Fill;
        _errorsGrid.Location = new Point(0, 0);
        _errorsGrid.Margin = new Padding(3, 4, 3, 4);
        _errorsGrid.Name = "_errorsGrid";
        _errorsGrid.ReadOnly = true;
        _errorsGrid.RowHeadersVisible = false;
        _errorsGrid.RowHeadersWidth = 51;
        _errorsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _errorsGrid.Size = new Size(1077, 159);
        _errorsGrid.TabIndex = 0;
        // 
        // dataGridViewTextBoxColumn1
        // 
        dataGridViewTextBoxColumn1.HeaderText = "Request #";
        dataGridViewTextBoxColumn1.MinimumWidth = 6;
        dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
        dataGridViewTextBoxColumn1.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn2
        // 
        dataGridViewTextBoxColumn2.HeaderText = "Timestamp";
        dataGridViewTextBoxColumn2.MinimumWidth = 6;
        dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
        dataGridViewTextBoxColumn2.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn3
        // 
        dataGridViewTextBoxColumn3.HeaderText = "Error message";
        dataGridViewTextBoxColumn3.MinimumWidth = 6;
        dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
        dataGridViewTextBoxColumn3.ReadOnly = true;
        // 
        // _summaryTab
        // 
        _summaryTab.Controls.Add(_summaryTextBox);
        _summaryTab.Location = new Point(4, 29);
        _summaryTab.Margin = new Padding(3, 4, 3, 4);
        _summaryTab.Name = "_summaryTab";
        _summaryTab.Size = new Size(1077, 159);
        _summaryTab.TabIndex = 1;
        _summaryTab.Text = "Summary";
        _summaryTab.UseVisualStyleBackColor = true;
        // 
        // _summaryTextBox
        // 
        _summaryTextBox.Dock = DockStyle.Fill;
        _summaryTextBox.Font = new Font("Consolas", 9F);
        _summaryTextBox.Location = new Point(0, 0);
        _summaryTextBox.Margin = new Padding(3, 4, 3, 4);
        _summaryTextBox.Multiline = true;
        _summaryTextBox.Name = "_summaryTextBox";
        _summaryTextBox.ReadOnly = true;
        _summaryTextBox.ScrollBars = ScrollBars.Vertical;
        _summaryTextBox.Size = new Size(1077, 159);
        _summaryTextBox.TabIndex = 0;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1605, 1055);
        Controls.Add(_rootLayout);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1323, 998);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "API Stress Tester";
        _rootLayout.ResumeLayout(false);
        _inputLayout.ResumeLayout(false);
        _inputTabs.ResumeLayout(false);
        _basicTab.ResumeLayout(false);
        _basicLayout.ResumeLayout(false);
        _basicLayout.PerformLayout();
        _settingsLayout.ResumeLayout(false);
        _settingsLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_totalRequestsInput).EndInit();
        ((System.ComponentModel.ISupportInitialize)_concurrentUsersInput).EndInit();
        ((System.ComponentModel.ISupportInitialize)_delayInput).EndInit();
        ((System.ComponentModel.ISupportInitialize)_timeoutInput).EndInit();
        _buttonLayoutOne.ResumeLayout(false);
        _advancedTab.ResumeLayout(false);
        _advancedLayout.ResumeLayout(false);
        _advancedLayout.PerformLayout();
        _buttonLayoutTwo.ResumeLayout(false);
        _resultsLayout.ResumeLayout(false);
        _progressPanel.ResumeLayout(false);
        _progressPanel.PerformLayout();
        _metricsLayout.ResumeLayout(false);
        _breakdownChartLayout.ResumeLayout(false);
        _breakdownChartLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_resultsGrid).EndInit();
        _bottomTabs.ResumeLayout(false);
        _errorsTab.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_errorsGrid).EndInit();
        _summaryTab.ResumeLayout(false);
        _summaryTab.PerformLayout();
        ResumeLayout(false);
    }

    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
}
