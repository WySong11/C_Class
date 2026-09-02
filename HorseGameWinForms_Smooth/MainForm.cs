// 경기 시간을 정확하게 측정하는 Stopwatch 클래스를 사용하기 위한 네임스페이스입니다.
using System.Diagnostics;

// 이 파일의 클래스를 HorseGameWinForms라는 이름 공간으로 묶습니다.
namespace HorseGameWinForms;

// 게임의 메인 창을 나타내는 클래스입니다.
// sealed를 사용했기 때문에 다른 클래스가 MainForm을 상속할 수 없습니다.
public sealed class MainForm : Form
{
    // 말마다 서로 다른 색상을 보여주기 위한 Color 배열입니다.
    private readonly Color[] _horseColors =
    [
        // 첫 번째 말에 사용할 파란색입니다.
        Color.FromArgb(37, 99, 235),
        // 두 번째 말에 사용할 빨간색입니다.
        Color.FromArgb(239, 68, 68),
        // 세 번째 말에 사용할 초록색입니다.
        Color.FromArgb(16, 185, 129),
        // 네 번째 말에 사용할 주황색입니다.
        Color.FromArgb(245, 158, 11),
        // 다섯 번째 말에 사용할 보라색입니다.
        Color.FromArgb(139, 92, 246),
        // 여섯 번째 말에 사용할 분홍색입니다.
        Color.FromArgb(236, 72, 153),
        // 일곱 번째 말에 사용할 청록색입니다.
        Color.FromArgb(6, 182, 212),
        // 여덟 번째 말에 사용할 회색입니다.
        Color.FromArgb(100, 116, 139)
    ];

    // 사용자가 경기할 말의 수를 선택하는 숫자 입력 컨트롤입니다.
    private readonly NumericUpDown _horseCountInput = new();

    // 사용자가 전체 트랙 길이를 선택하는 숫자 입력 컨트롤입니다.
    private readonly NumericUpDown _trackLengthInput = new();

    // 경기를 시작하는 버튼입니다.
    private readonly Button _startButton = new();

    // 경기를 일시정지하거나 계속하는 버튼입니다.
    private readonly Button _pauseButton = new();

    // 경기를 처음 상태로 되돌리는 버튼입니다.
    private readonly Button _resetButton = new();

    // 여러 말의 레인 컨트롤을 세로로 배치하는 패널입니다.
    private readonly FlowLayoutPanel _trackPanel = new();

    // 도착한 말의 순위와 기록을 표로 보여주는 컨트롤입니다.
    private readonly DataGridView _resultGrid = new();

    // 현재 경기 상태를 문자열로 보여주는 라벨입니다.
    private readonly Label _statusLabel = new();

    // 현재까지 흐른 경기 시간을 보여주는 라벨입니다.
    private readonly Label _elapsedLabel = new();

    // 경기 시간 라벨을 주기적으로 갱신하는 Windows Forms 타이머입니다.
    private readonly System.Windows.Forms.Timer _elapsedTimer = new();

    // 실제 경기 시간을 측정하는 Stopwatch 객체입니다.
    private readonly Stopwatch _stopwatch = new();

    // 경기에 참가하는 Horse 객체들을 저장하는 리스트입니다.
    private readonly List<Horse> _horses = [];

    // Horse 객체와 화면의 HorseLaneControl을 짝지어 저장하는 딕셔너리입니다.
    private readonly Dictionary<Horse, HorseLaneControl> _laneControls = [];

    // 진행 중인 비동기 경주를 취소할 때 사용하는 객체입니다.
    // 물음표는 값이 null일 수도 있다는 뜻입니다.
    private CancellationTokenSource? _raceCancellation;

    // 현재 경기가 진행 중인지를 저장합니다.
    private bool _raceRunning;

    // 현재 경기가 일시정지 상태인지를 저장합니다.
    private bool _isPaused;

    // 다음으로 도착한 말에게 부여할 순위이며 1등부터 시작합니다.
    private int _nextRank = 1;

    // MainForm 객체가 생성될 때 자동으로 호출되는 생성자입니다.
    public MainForm()
    {
        // 창의 제목, 크기, 배경색과 타이머를 설정합니다.
        InitializeForm();

        // 버튼, 트랙, 결과 표 등 화면에 필요한 UI를 만듭니다.
        BuildInterface();

        // 선택된 말 수와 트랙 길이에 맞춰 첫 경기 화면을 준비합니다.
        BuildRace();
    }

    // 메인 창의 기본 속성과 시간 측정 타이머를 설정하는 메서드입니다.
    private void InitializeForm()
    {
        // 창의 제목 표시줄에 나타날 문자열을 지정합니다.
        Text = "Horse Game - Task / async / await";

        // 프로그램을 실행했을 때 창이 화면 중앙에 나타나도록 합니다.
        StartPosition = FormStartPosition.CenterScreen;

        // 사용자가 창을 줄일 수 있는 최소 크기를 지정합니다.
        MinimumSize = new Size(980, 720);

        // 처음 실행할 때 창 안쪽 영역의 크기를 지정합니다.
        ClientSize = new Size(1180, 790);

        // 메인 창의 배경색을 연한 회색으로 지정합니다.
        BackColor = Color.FromArgb(243, 246, 251);

        // 창 안의 컨트롤들이 기본으로 사용할 글꼴을 지정합니다.
        Font = new Font("맑은 고딕", 10F);

        // Windows 화면 배율에 맞춰 UI 크기가 조절되도록 설정합니다.
        AutoScaleMode = AutoScaleMode.Dpi;

        // 시간 표시를 50밀리초마다 갱신하도록 타이머 간격을 지정합니다.
        _elapsedTimer.Interval = 50;

        // 타이머의 Tick 이벤트에 실행할 람다식을 연결합니다.
        _elapsedTimer.Tick += (_, _) =>
        {
            // Stopwatch의 현재 시간을 보기 쉬운 문자열로 바꿔 라벨에 표시합니다.
            _elapsedLabel.Text = $"경기 시간  {FormatTime(_stopwatch.Elapsed)}";
        };

        // 창이 닫히기 직전에 실행할 이벤트 처리 메서드를 연결합니다.
        FormClosing += MainForm_FormClosing;
    }

    // 프로그램 화면에 필요한 모든 UI 컨트롤을 만들고 배치하는 메서드입니다.
    private void BuildInterface()
    {
        // 화면 전체를 네 개의 행으로 나눌 TableLayoutPanel을 만듭니다.
        TableLayoutPanel root = new()
        {
            // 부모 창의 전체 영역을 채우도록 설정합니다.
            Dock = DockStyle.Fill,
            // 패널 안쪽의 네 방향에 24픽셀 여백을 줍니다.
            Padding = new Padding(24),
            // 세로 한 줄로 배치하므로 열 개수를 1개로 지정합니다.
            ColumnCount = 1,
            // 제목, 설정, 트랙, 결과 영역을 위해 행 개수를 4개로 지정합니다.
            RowCount = 4,
            // 메인 창과 같은 배경색을 사용합니다.
            BackColor = BackColor
        };

        // 첫 번째 제목 행의 높이를 76픽셀로 고정합니다.
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));

        // 두 번째 설정 행의 높이를 68픽셀로 고정합니다.
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));

        // 남은 공간 중 58%를 트랙 영역에 사용합니다.
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 58));

        // 남은 공간 중 42%를 결과 영역에 사용합니다.
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 42));

        // 완성한 root 패널을 메인 창의 Controls 컬렉션에 추가합니다.
        Controls.Add(root);

        // 제목과 설명을 담을 패널을 만듭니다.
        Panel titlePanel = new() { Dock = DockStyle.Fill };

        // 큰 게임 제목을 보여줄 Label을 만듭니다.
        Label title = new()
        {
            // 글자 크기에 맞춰 Label 크기가 자동으로 조절되게 합니다.
            AutoSize = true,
            // 말 이모지와 게임 제목을 지정합니다.
            Text = "🏇  HORSE GAME",
            // 크고 굵은 글꼴을 사용합니다.
            Font = new Font("Segoe UI", 23F, FontStyle.Bold),
            // 제목 글자색을 진한 남색으로 지정합니다.
            ForeColor = Color.FromArgb(30, 41, 59),
            // 제목이 표시될 좌표를 지정합니다.
            Location = new Point(4, 1)
        };

        // 게임에서 사용하는 기술을 설명할 작은 Label을 만듭니다.
        Label subtitle = new()
        {
            // 글자 크기에 맞춰 Label 크기가 자동으로 조절되게 합니다.
            AutoSize = true,
            // 화면에 표시할 설명 문자열입니다.
            Text = "Task와 async/await로 구현한 Windows Forms 말 달리기",
            // 설명에 사용할 글꼴을 지정합니다.
            Font = new Font("맑은 고딕", 10F),
            // 설명 글자색을 회색 계열로 지정합니다.
            ForeColor = Color.FromArgb(100, 116, 139),
            // 설명이 제목 아래에 표시되도록 좌표를 지정합니다.
            Location = new Point(8, 47)
        };

        // 큰 제목 Label을 제목 패널에 추가합니다.
        titlePanel.Controls.Add(title);

        // 작은 설명 Label을 제목 패널에 추가합니다.
        titlePanel.Controls.Add(subtitle);

        // 제목 패널을 root 패널의 첫 번째 열, 첫 번째 행에 추가합니다.
        root.Controls.Add(titlePanel, 0, 0);

        // 말 수, 트랙 길이, 버튼을 담을 흰색 카드 패널을 만듭니다.
        Panel controlCard = CreateCard();

        // 설정 컨트롤들을 왼쪽부터 오른쪽으로 배치할 패널을 만듭니다.
        FlowLayoutPanel controls = new()
        {
            // 부모 카드 전체를 채우도록 설정합니다.
            Dock = DockStyle.Fill,
            // 컨트롤을 왼쪽에서 오른쪽 순서로 배치합니다.
            FlowDirection = FlowDirection.LeftToRight,
            // 공간이 부족해도 컨트롤을 다음 줄로 내리지 않도록 합니다.
            WrapContents = false,
            // 패널 안쪽에 여백을 줍니다.
            Padding = new Padding(14, 10, 14, 8)
        };

        // 가로 배치 패널을 설정 카드 안에 추가합니다.
        controlCard.Controls.Add(controls);

        // "말 수" 설명 라벨을 설정 패널에 추가합니다.
        controls.Controls.Add(CreateCaption("말 수"));

        // 말 수 입력 범위를 2~8, 기본값을 4로 설정합니다.
        ConfigureNumberInput(_horseCountInput, 2, 8, 4, 62);

        // 설정이 끝난 말 수 입력 컨트롤을 패널에 추가합니다.
        controls.Controls.Add(_horseCountInput);

        // 말 수 입력과 트랙 길이 입력 사이에 12픽셀 빈 공간을 추가합니다.
        controls.Controls.Add(CreateSpacer(12));

        // "트랙 길이" 설명 라벨을 설정 패널에 추가합니다.
        controls.Controls.Add(CreateCaption("트랙 길이"));

        // 트랙 길이 범위를 50~300, 기본값을 100으로 설정합니다.
        ConfigureNumberInput(_trackLengthInput, 50, 300, 100, 72);

        // 설정이 끝난 트랙 길이 입력 컨트롤을 패널에 추가합니다.
        controls.Controls.Add(_trackLengthInput);

        // 숫자 입력과 버튼 사이에 22픽셀 빈 공간을 추가합니다.
        controls.Controls.Add(CreateSpacer(22));

        // 경기 시작 버튼의 글자, 색상, 너비를 설정합니다.
        ConfigureButton(_startButton, "▶  경기 시작", Color.FromArgb(37, 99, 235), 126);

        // 일시정지 버튼의 글자, 색상, 너비를 설정합니다.
        ConfigureButton(_pauseButton, "Ⅱ  일시정지", Color.FromArgb(245, 158, 11), 126);

        // 초기화 버튼의 글자, 색상, 너비를 설정합니다.
        ConfigureButton(_resetButton, "↻  초기화", Color.FromArgb(100, 116, 139), 106);

        // 경기 시작 전에는 일시정지할 수 없으므로 버튼을 비활성화합니다.
        _pauseButton.Enabled = false;

        // 경기 시작 버튼을 설정 패널에 추가합니다.
        controls.Controls.Add(_startButton);

        // 일시정지 버튼을 설정 패널에 추가합니다.
        controls.Controls.Add(_pauseButton);

        // 초기화 버튼을 설정 패널에 추가합니다.
        controls.Controls.Add(_resetButton);

        // 시작 버튼을 클릭하면 StartButton_Click 메서드가 실행되도록 연결합니다.
        _startButton.Click += StartButton_Click;

        // 일시정지 버튼을 클릭하면 PauseButton_Click 메서드가 실행되도록 연결합니다.
        _pauseButton.Click += PauseButton_Click;

        // 초기화 버튼을 클릭하면 ResetButton_Click 메서드가 실행되도록 연결합니다.
        _resetButton.Click += ResetButton_Click;

        // 사용자가 말 수를 변경했을 때 실행할 람다식을 연결합니다.
        _horseCountInput.ValueChanged += (_, _) =>
        {
            // 경기가 진행 중이 아닐 때만 새 말 수로 화면을 다시 만듭니다.
            if (!_raceRunning)
            {
                // 변경된 말 수를 반영해 경기 화면을 다시 구성합니다.
                BuildRace();
            }
        };

        // 사용자가 트랙 길이를 변경했을 때 실행할 람다식을 연결합니다.
        _trackLengthInput.ValueChanged += (_, _) =>
        {
            // 경기가 진행 중이 아닐 때만 새 트랙 길이를 적용합니다.
            if (!_raceRunning)
            {
                // 변경된 트랙 길이를 반영해 경기 화면을 다시 구성합니다.
                BuildRace();
            }
        };

        // 설정 카드를 root 패널의 첫 번째 열, 두 번째 행에 추가합니다.
        root.Controls.Add(controlCard, 0, 1);

        // 말들이 달리는 트랙을 담을 흰색 카드 패널을 만듭니다.
        Panel trackCard = CreateCard();

        // 트랙 카드 안쪽에 여백을 지정합니다.
        trackCard.Padding = new Padding(14, 10, 14, 10);

        // 트랙 목록 패널이 카드 전체를 채우게 합니다.
        _trackPanel.Dock = DockStyle.Fill;

        // 말이 많아 공간이 부족하면 스크롤바가 나타나게 합니다.
        _trackPanel.AutoScroll = true;

        // 말 레인을 위에서 아래 방향으로 배치합니다.
        _trackPanel.FlowDirection = FlowDirection.TopDown;

        // 공간이 부족해도 다음 열로 넘어가지 않게 합니다.
        _trackPanel.WrapContents = false;

        // 트랙 패널 크기가 바뀌면 각 레인의 너비도 다시 계산합니다.
        _trackPanel.SizeChanged += (_, _) => ResizeLaneControls();

        // 트랙 목록 패널을 트랙 카드 안에 추가합니다.
        trackCard.Controls.Add(_trackPanel);

        // 트랙 카드를 root 패널의 첫 번째 열, 세 번째 행에 추가합니다.
        root.Controls.Add(trackCard, 0, 2);

        // 경기 결과를 담을 흰색 카드 패널을 만듭니다.
        Panel resultCard = CreateCard();

        // 결과 카드 안쪽에 14픽셀 여백을 줍니다.
        resultCard.Padding = new Padding(14);

        // 결과 제목과 결과 표를 세로로 배치할 패널을 만듭니다.
        TableLayoutPanel resultLayout = new()
        {
            // 결과 카드 전체를 채우도록 설정합니다.
            Dock = DockStyle.Fill,
            // 세로 배치이므로 열은 1개만 사용합니다.
            ColumnCount = 1,
            // 결과 제목 행과 결과 표 행을 위해 행을 2개 사용합니다.
            RowCount = 2
        };

        // 결과 제목 행의 높이를 40픽셀로 고정합니다.
        resultLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

        // 나머지 공간 전체를 결과 표가 사용하게 합니다.
        resultLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // 결과 배치 패널을 결과 카드에 추가합니다.
        resultCard.Controls.Add(resultLayout);

        // 결과 제목, 경기 상태, 경기 시간을 가로로 배치할 패널을 만듭니다.
        TableLayoutPanel resultHeader = new()
        {
            // 부모 영역 전체를 채우도록 설정합니다.
            Dock = DockStyle.Fill,
            // 제목, 상태, 시간을 위해 열을 3개 사용합니다.
            ColumnCount = 3
        };

        // 첫 번째 열이 전체 너비의 45%를 사용하게 합니다.
        resultHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));

        // 두 번째 열이 전체 너비의 35%를 사용하게 합니다.
        resultHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

        // 세 번째 열이 전체 너비의 20%를 사용하게 합니다.
        resultHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

        // "경기 결과"라는 제목을 표시할 Label을 만듭니다.
        Label resultTitle = new()
        {
            // 화면에 표시할 제목 문자열입니다.
            Text = "경기 결과",
            // 첫 번째 셀 전체를 채우도록 설정합니다.
            Dock = DockStyle.Fill,
            // 굵고 큰 글꼴을 사용합니다.
            Font = new Font("맑은 고딕", 13F, FontStyle.Bold),
            // 제목 글자색을 진한 남색으로 지정합니다.
            ForeColor = Color.FromArgb(30, 41, 59),
            // 글자를 셀의 왼쪽 가운데에 맞춥니다.
            TextAlign = ContentAlignment.MiddleLeft
        };

        // 경기 상태 Label이 셀 전체를 채우게 합니다.
        _statusLabel.Dock = DockStyle.Fill;

        // 경기 상태 글자색을 회색으로 지정합니다.
        _statusLabel.ForeColor = Color.FromArgb(71, 85, 105);

        // 경기 상태 문자열을 셀 가운데에 맞춥니다.
        _statusLabel.TextAlign = ContentAlignment.MiddleCenter;

        // 처음 화면에 표시할 경기 상태를 지정합니다.
        _statusLabel.Text = "경기 준비 완료";

        // 경기 시간 Label이 셀 전체를 채우게 합니다.
        _elapsedLabel.Dock = DockStyle.Fill;

        // 경기 시간 글자색을 파란색으로 지정합니다.
        _elapsedLabel.ForeColor = Color.FromArgb(37, 99, 235);

        // 숫자 너비가 일정한 Consolas 굵은 글꼴을 사용합니다.
        _elapsedLabel.Font = new Font("Consolas", 10.5F, FontStyle.Bold);

        // 경기 시간 문자열을 셀의 오른쪽 가운데에 맞춥니다.
        _elapsedLabel.TextAlign = ContentAlignment.MiddleRight;

        // 처음 화면에 표시할 경기 시간을 0으로 설정합니다.
        _elapsedLabel.Text = "경기 시간  00:00.000";

        // 결과 제목을 헤더의 첫 번째 열에 추가합니다.
        resultHeader.Controls.Add(resultTitle, 0, 0);

        // 경기 상태 Label을 헤더의 두 번째 열에 추가합니다.
        resultHeader.Controls.Add(_statusLabel, 1, 0);

        // 경기 시간 Label을 헤더의 세 번째 열에 추가합니다.
        resultHeader.Controls.Add(_elapsedLabel, 2, 0);

        // 완성한 헤더를 결과 배치 패널의 첫 번째 행에 추가합니다.
        resultLayout.Controls.Add(resultHeader, 0, 0);

        // 결과 표의 모양과 열을 설정합니다.
        ConfigureResultGrid();

        // 설정된 결과 표를 결과 배치 패널의 두 번째 행에 추가합니다.
        resultLayout.Controls.Add(_resultGrid, 0, 1);

        // 결과 카드를 root 패널의 첫 번째 열, 네 번째 행에 추가합니다.
        root.Controls.Add(resultCard, 0, 3);
    }

    // 경기 결과를 표시할 DataGridView의 모양과 열을 설정하는 메서드입니다.
    private void ConfigureResultGrid()
    {
        // 결과 표가 부모 영역 전체를 채우도록 합니다.
        _resultGrid.Dock = DockStyle.Fill;

        // 결과 표의 빈 영역 배경색을 흰색으로 지정합니다.
        _resultGrid.BackgroundColor = Color.White;

        // 결과 표 바깥쪽 테두리를 제거합니다.
        _resultGrid.BorderStyle = BorderStyle.None;

        // 사용자가 직접 새 행을 추가하지 못하게 합니다.
        _resultGrid.AllowUserToAddRows = false;

        // 사용자가 직접 행을 삭제하지 못하게 합니다.
        _resultGrid.AllowUserToDeleteRows = false;

        // 사용자가 마우스로 행 높이를 변경하지 못하게 합니다.
        _resultGrid.AllowUserToResizeRows = false;

        // 결과 표의 값을 사용자가 수정하지 못하도록 읽기 전용으로 만듭니다.
        _resultGrid.ReadOnly = true;

        // 표 왼쪽에 자동으로 나타나는 행 머리글을 숨깁니다.
        _resultGrid.RowHeadersVisible = false;

        // 모든 열이 표 너비를 알맞게 나누어 사용하게 합니다.
        _resultGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // 셀을 클릭하면 해당 행 전체가 선택되게 합니다.
        _resultGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        // 여러 행을 동시에 선택하지 못하게 합니다.
        _resultGrid.MultiSelect = false;

        // Windows 기본 헤더 스타일 대신 아래에서 지정한 색상을 사용하게 합니다.
        _resultGrid.EnableHeadersVisualStyles = false;

        // 열 제목 부분의 배경색을 진한 남색으로 지정합니다.
        _resultGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);

        // 열 제목 글자색을 흰색으로 지정합니다.
        _resultGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

        // 열 제목에 사용할 굵은 글꼴을 지정합니다.
        _resultGrid.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 9.5F, FontStyle.Bold);

        // 열 제목 행의 높이를 34픽셀로 지정합니다.
        _resultGrid.ColumnHeadersHeight = 34;

        // 선택된 행의 배경색을 연한 파란색으로 지정합니다.
        _resultGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);

        // 선택된 행의 글자색을 진한 남색으로 지정합니다.
        _resultGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);

        // 모든 셀의 글자를 가운데 정렬합니다.
        _resultGrid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        // 셀 안쪽에 4픽셀 여백을 줍니다.
        _resultGrid.DefaultCellStyle.Padding = new Padding(4);

        // 결과 행 하나의 기본 높이를 32픽셀로 지정합니다.
        _resultGrid.RowTemplate.Height = 32;

        // 순위를 표시할 열을 추가합니다.
        _resultGrid.Columns.Add("Rank", "순위");

        // 말 이름을 표시할 열을 추가합니다.
        _resultGrid.Columns.Add("Name", "말 이름");

        // 이동 거리를 표시할 열을 추가합니다.
        _resultGrid.Columns.Add("Distance", "이동 거리");

        // 출발 시각을 표시할 열을 추가합니다.
        _resultGrid.Columns.Add("StartTime", "출발 시간");

        // 도착 시각을 표시할 열을 추가합니다.
        _resultGrid.Columns.Add("EndTime", "도착 시간");

        // 경기 소요 시간을 표시할 열을 추가합니다.
        _resultGrid.Columns.Add("RaceTime", "경기 기록");

        // 순위 열의 상대적인 너비를 작게 설정합니다.
        _resultGrid.Columns[0].FillWeight = 55;

        // 말 이름 열의 상대적인 너비를 설정합니다.
        _resultGrid.Columns[1].FillWeight = 80;

        // 이동 거리 열의 상대적인 너비를 설정합니다.
        _resultGrid.Columns[2].FillWeight = 90;
    }

    // 현재 선택된 말 수와 트랙 길이에 맞춰 경기를 새로 준비하는 메서드입니다.
    private void BuildRace()
    {
        // 이전 경기에서 사용했던 Horse 객체를 모두 제거합니다.
        _horses.Clear();

        // 이전 Horse 객체와 레인 컨트롤의 연결 정보를 모두 제거합니다.
        _laneControls.Clear();

        // 화면에 표시된 기존 말 레인 컨트롤을 모두 제거합니다.
        _trackPanel.Controls.Clear();

        // 이전 경기의 결과 행을 모두 제거합니다.
        _resultGrid.Rows.Clear();

        // 사용자가 선택한 말 수를 int 자료형으로 가져옵니다.
        int horseCount = (int)_horseCountInput.Value;

        // 사용자가 선택한 트랙 길이를 int 자료형으로 가져옵니다.
        int trackLength = (int)_trackLengthInput.Value;

        // 선택한 말 수만큼 Horse 객체와 레인 컨트롤을 반복해서 만듭니다.
        for (int index = 0; index < horseCount; index++)
        {
            // 현재 반복 번호를 이용해 "말 1", "말 2"와 같은 Horse 객체를 만듭니다.
            Horse horse = new($"말 {index + 1}", index + 1);

            // 현재 말의 이동 모습을 보여줄 HorseLaneControl을 만듭니다.
            HorseLaneControl lane = new()
            {
                // 레인 왼쪽에 현재 말의 이름을 표시합니다.
                HorseName = horse.Name,
                // 사용자가 선택한 전체 트랙 길이를 전달합니다.
                TrackLength = trackLength,
                // 경기 시작 위치를 0으로 지정합니다.
                Position = 0,
                // 현재 말 번호에 해당하는 색상을 지정합니다.
                LaneColor = _horseColors[index]
            };

            // 만든 Horse 객체를 참가 말 리스트에 저장합니다.
            _horses.Add(horse);

            // Horse 객체를 이용해 해당 레인 컨트롤을 찾을 수 있도록 딕셔너리에 저장합니다.
            _laneControls.Add(horse, lane);

            // 만든 레인 컨트롤을 트랙 패널에 추가해 화면에 표시합니다.
            _trackPanel.Controls.Add(lane);
        }

        // 트랙 패널 너비에 맞춰 각 말 레인의 너비를 조절합니다.
        ResizeLaneControls();

        // 새 경기의 첫 도착 말이 1등을 받도록 다음 순위를 1로 초기화합니다.
        _nextRank = 1;

        // 현재 준비된 말의 수를 경기 상태 Label에 표시합니다.
        _statusLabel.Text = $"{horseCount}마리 출발 준비 완료";

        // 경기 시간 Label을 0으로 초기화합니다.
        _elapsedLabel.Text = "경기 시간  00:00.000";
    }

    // 사용자가 경기 시작 버튼을 클릭했을 때 실행되는 이벤트 처리 메서드입니다.
    // await를 사용해야 하므로 async를 붙였고, 이벤트 메서드이므로 반환형은 void입니다.
    private async void StartButton_Click(object? sender, EventArgs e)
    {
        // 이미 경기가 진행 중인지 확인합니다.
        if (_raceRunning)
        {
            // 중복으로 새 경기를 시작하지 않고 메서드를 즉시 종료합니다.
            return;
        }

        // 이전 결과를 지우고 현재 설정에 맞춰 경기 화면을 새로 준비합니다.
        BuildRace();

        // 경기 중에 사용할 수 있는 버튼과 입력 컨트롤의 상태를 설정합니다.
        SetRaceControls(running: true);

        // 현재 경기가 진행 중임을 저장합니다.
        _raceRunning = true;

        // 새 경기는 일시정지하지 않은 상태로 시작합니다.
        _isPaused = false;

        // 첫 번째 도착 말이 1등을 받도록 순위를 초기화합니다.
        _nextRank = 1;

        // 초기화 버튼으로 비동기 Task를 취소할 수 있도록 취소 객체를 만듭니다.
        _raceCancellation = new CancellationTokenSource();

        // 모든 말이 같은 출발 시각을 갖도록 현재 시각을 한 번만 가져옵니다.
        DateTime commonStartTime = DateTime.Now;

        // 경기에 참가하는 모든 말을 하나씩 반복합니다.
        foreach (Horse horse in _horses)
        {
            // 현재 말의 출발 시각을 공통 출발 시각으로 저장합니다.
            horse.StartTime = commonStartTime;
        }

        // Stopwatch를 0부터 다시 시작합니다.
        _stopwatch.Restart();

        // 경기 시간 Label을 갱신하는 Windows Forms 타이머를 시작합니다.
        _elapsedTimer.Start();

        // 화면에 경기가 진행 중이라고 표시합니다.
        _statusLabel.Text = "경기 진행 중";

        // 비동기 경주 중 발생할 수 있는 정상 완료와 취소를 처리하기 위한 try 블록입니다.
        try
        {
            // 말마다 RunHorseAsync를 호출해 여러 개의 Task를 만들고 리스트에 저장합니다.
            List<Task> raceTasks = _horses
                // 각 Horse 객체를 해당 말의 비동기 달리기 Task로 변환합니다.
                .Select(horse => RunHorseAsync(horse, _raceCancellation.Token))
                // LINQ 결과를 실제 List<Task> 객체로 만듭니다.
                .ToList();

            // 모든 말의 Task가 끝날 때까지 기다립니다.
            // await를 사용하므로 기다리는 동안에도 WinForms 화면은 멈추지 않습니다.
            await Task.WhenAll(raceTasks);

            // 모든 말이 도착했으므로 Stopwatch를 멈춥니다.
            _stopwatch.Stop();

            // 경기 시간 Label을 갱신하던 타이머를 멈춥니다.
            _elapsedTimer.Stop();

            // Rank가 가장 작은 말을 찾아 우승 말 이름을 화면에 표시합니다.
            _statusLabel.Text = $"우승: {_horses.OrderBy(horse => horse.Rank).First().Name}!";
        }
        // 초기화 버튼 등으로 CancellationToken이 취소되면 이 블록이 실행됩니다.
        catch (OperationCanceledException)
        {
            // 취소를 오류로 표시하지 않고 정상적으로 초기화되었다고 안내합니다.
            _statusLabel.Text = "경기가 초기화되었습니다";
        }
        // 경기 완료 여부나 취소 여부와 관계없이 마지막에 항상 실행됩니다.
        finally
        {
            // 취소 객체가 사용한 자원을 정리합니다.
            _raceCancellation?.Dispose();

            // 더 이상 사용할 취소 객체가 없음을 null로 표시합니다.
            _raceCancellation = null;

            // 현재 경기가 끝났음을 저장합니다.
            _raceRunning = false;

            // 일시정지 상태도 해제합니다.
            _isPaused = false;

            // 경기 종료 상태에 맞게 버튼과 숫자 입력을 다시 설정합니다.
            SetRaceControls(running: false);
        }
    }

    // 말 한 마리가 결승선까지 달리는 동작을 비동기로 처리하는 메서드입니다.
    // Task를 반환하므로 호출한 곳에서 await로 완료를 기다릴 수 있습니다.
    private async Task RunHorseAsync(Horse horse, CancellationToken cancellationToken)
    {
        // 사용자가 선택한 전체 트랙 길이를 int 자료형으로 가져옵니다.
        int trackLength = (int)_trackLengthInput.Value;

        // 화면 이동 계산에 사용할 소수점 위치입니다.
        // int만 사용하면 위치가 한 칸씩 뛰지만 float를 사용하면 조금씩 이동할 수 있습니다.
        float precisePosition = 0F;

        // 현재 말의 초당 이동 속도를 17~23 사이에서 무작위로 정합니다.
        float currentSpeed = Random.Shared.NextSingle() * 6F + 17F;

        // 말이 서서히 도달할 목표 속도이며 처음에는 현재 속도와 같습니다.
        float targetSpeed = currentSpeed;

        // 목표 속도를 변경할 때까지 흐른 시간을 저장합니다.
        float speedChangeTimer = 0F;

        // 다음 목표 속도를 변경할 간격을 0.4~0.8초 사이에서 정합니다.
        float speedChangeInterval = Random.Shared.NextSingle() * 0.4F + 0.4F;

        // 프레임 사이에 실제로 흐른 시간을 측정하는 Stopwatch입니다.
        Stopwatch frameWatch = Stopwatch.StartNew();

        // 현재 말이 결승선을 통과하지 않은 동안 계속 반복합니다.
        while (!horse.Finished)
        {
            // 초기화 버튼 등으로 경기 취소가 요청되었는지 확인합니다.
            cancellationToken.ThrowIfCancellationRequested();

            // 경기가 일시정지된 상태인지 확인합니다.
            if (_isPaused)
            {
                // UI Thread를 막지 않고 약 16밀리초 기다립니다.
                await Task.Delay(16, cancellationToken);

                // 일시정지 시간은 이동 시간에 포함하지 않도록 다시 측정합니다.
                frameWatch.Restart();

                // 아래 이동 코드를 실행하지 않고 반복문의 처음으로 돌아갑니다.
                continue;
            }

            // 약 60FPS 간격으로 다음 화면 갱신 시점까지 기다립니다.
            await Task.Delay(16, cancellationToken);

            // 이전 화면 갱신 이후 실제로 흐른 시간을 초 단위로 구합니다.
            float deltaTime = (float)frameWatch.Elapsed.TotalSeconds;

            // 다음 프레임의 경과 시간을 측정하기 위해 Stopwatch를 다시 시작합니다.
            frameWatch.Restart();

            // 창 이동이나 순간적인 지연으로 deltaTime이 너무 커졌을 때
            // 말이 갑자기 멀리 순간 이동하지 않도록 최대 0.05초로 제한합니다.
            deltaTime = Math.Min(deltaTime, 0.05F);

            // 이번 프레임에서 흐른 시간을 속도 변경 타이머에 더합니다.
            speedChangeTimer += deltaTime;

            // 정해진 속도 변경 시간이 지났는지 확인합니다.
            if (speedChangeTimer >= speedChangeInterval)
            {
                // 새로운 목표 속도를 초당 15~25 사이에서 무작위로 정합니다.
                targetSpeed = Random.Shared.NextSingle() * 10F + 15F;

                // 다음 속도 변경을 측정하기 위해 타이머를 0으로 되돌립니다.
                speedChangeTimer = 0F;

                // 모든 말의 속도 변경 시점이 같아지지 않도록 다음 간격도 다시 정합니다.
                speedChangeInterval = Random.Shared.NextSingle() * 0.4F + 0.4F;
            }

            // 현재 속도를 목표 속도 방향으로 조금씩 변경합니다.
            // 속도가 갑자기 바뀌지 않아 가속과 감속도 자연스럽게 보입니다.
            currentSpeed +=
                (targetSpeed - currentSpeed) *
                Math.Min(1F, deltaTime * 3F);

            // 이동 거리 공식인 "속도 × 시간"을 이용해 새 위치를 계산합니다.
            precisePosition += currentSpeed * deltaTime;

            // 계산된 위치가 결승선을 넘어가지 않도록 제한합니다.
            precisePosition = Math.Min(precisePosition, trackLength);

            // 게임 데이터에는 기존 구조를 유지하기 위해 정수 위치를 저장합니다.
            horse.Position = (int)precisePosition;

            // 화면에는 소수점 위치를 전달하여 말이 조금씩 부드럽게 이동하게 합니다.
            _laneControls[horse].Position = precisePosition;

            // 소수점 기준 현재 위치가 결승선에 도착했는지 확인합니다.
            if (precisePosition >= trackLength)
            {
                // 데이터 위치도 정확한 결승선 값으로 맞춥니다.
                horse.Position = trackLength;

                // 이 말의 경기가 끝났음을 저장합니다.
                horse.Finished = true;

                // 결승선을 통과한 현재 시각을 저장합니다.
                horse.EndTime = DateTime.Now;

                // 현재 nextRank 값을 순위로 저장한 뒤 다음 순위를 1 증가시킵니다.
                horse.Rank = _nextRank++;

                // 도착한 말의 정보를 경기 결과 표에 한 행으로 추가합니다.
                AddResultRow(horse, trackLength);

                // 방금 도착한 말의 이름과 순위를 상태 Label에 표시합니다.
                _statusLabel.Text = $"{horse.Name} 결승선 통과 - {horse.Rank}등";

                // 결승선에 도착했으므로 while 반복문을 종료합니다.
                break;
            }
        }
    }

    // 결승선을 통과한 말의 정보를 결과 표에 추가하는 메서드입니다.
    private void AddResultRow(Horse horse, int trackLength)
    {
        // DataGridView에 새 행을 추가하고 추가된 행 번호를 저장합니다.
        int rowIndex = _resultGrid.Rows.Add(
            // 첫 번째 셀에는 "1등" 형태의 순위를 표시합니다.
            $"{horse.Rank}등",
            // 두 번째 셀에는 말 이름을 표시합니다.
            horse.Name,
            // 세 번째 셀에는 결승선까지 이동했음을 표시합니다.
            $"{trackLength}/{trackLength}",
            // 네 번째 셀에는 출발 시각을 시:분:초.밀리초로 표시합니다.
            horse.StartTime.ToString("HH:mm:ss.fff"),
            // 다섯 번째 셀에는 도착 시각을 시:분:초.밀리초로 표시합니다.
            horse.EndTime.ToString("HH:mm:ss.fff"),
            // 여섯 번째 셀에는 계산된 경기 소요 시간을 표시합니다.
            horse.RaceTimeText);

        // 방금 추가한 행을 행 번호를 이용해 가져옵니다.
        DataGridViewRow row = _resultGrid.Rows[rowIndex];

        // 현재 말의 레인 색상을 해당 결과 행의 글자색으로 사용합니다.
        row.DefaultCellStyle.ForeColor = _horseColors[horse.Lane - 1];

        // 도착 결과가 잘 보이도록 굵은 글꼴을 사용합니다.
        row.DefaultCellStyle.Font = new Font("맑은 고딕", 9.5F, FontStyle.Bold);
    }

    // 사용자가 일시정지 또는 계속하기 버튼을 클릭했을 때 실행됩니다.
    private void PauseButton_Click(object? sender, EventArgs e)
    {
        // 현재 경기가 진행 중인지 확인합니다.
        if (!_raceRunning)
        {
            // 진행 중인 경기가 없다면 아무 작업도 하지 않고 종료합니다.
            return;
        }

        // true는 false로, false는 true로 바꿔 일시정지 상태를 전환합니다.
        _isPaused = !_isPaused;

        // 상태를 전환한 결과가 일시정지인지 확인합니다.
        if (_isPaused)
        {
            // 일시정지 시간은 표시 경기 시간에서 제외되도록 Stopwatch를 멈춥니다.
            _stopwatch.Stop();

            // 버튼을 누르면 다시 진행할 수 있다는 의미로 글자를 변경합니다.
            _pauseButton.Text = "▶  계속하기";

            // 계속하기 버튼임을 쉽게 구분하도록 초록색으로 변경합니다.
            _pauseButton.BackColor = Color.FromArgb(16, 185, 129);

            // 현재 경기가 일시정지되었다고 화면에 표시합니다.
            _statusLabel.Text = "경기 일시정지";
        }
        // 현재 상태가 일시정지가 아니라면 경기를 계속 진행합니다.
        else
        {
            // 멈춰 두었던 Stopwatch를 이어서 시작합니다.
            _stopwatch.Start();

            // 버튼 글자를 다시 일시정지로 변경합니다.
            _pauseButton.Text = "Ⅱ  일시정지";

            // 일시정지 버튼의 원래 주황색으로 되돌립니다.
            _pauseButton.BackColor = Color.FromArgb(245, 158, 11);

            // 경기가 다시 진행 중이라고 화면에 표시합니다.
            _statusLabel.Text = "경기 진행 중";
        }
    }

    // 사용자가 초기화 버튼을 클릭했을 때 실행되는 이벤트 처리 메서드입니다.
    private void ResetButton_Click(object? sender, EventArgs e)
    {
        // 취소 객체가 존재한다면 진행 중인 모든 말의 Task에 취소를 요청합니다.
        _raceCancellation?.Cancel();

        // 경기 시간 Label을 갱신하는 타이머를 멈춥니다.
        _elapsedTimer.Stop();

        // Stopwatch를 멈추고 측정 시간을 0으로 되돌립니다.
        _stopwatch.Reset();

        // 초기화 후에는 일시정지 상태가 아니도록 만듭니다.
        _isPaused = false;

        // 모든 말과 결과를 지우고 경기 화면을 처음 상태로 다시 만듭니다.
        BuildRace();

        // 경기가 실행 중이었다면 취소된 Task들의 finally에서
        // 버튼 상태를 되돌립니다. 이렇게 해야 새 경기와 이전 경기의
        // 취소 처리가 서로 겹치지 않습니다.
        // 이미 경기가 끝난 상태에서 초기화한 경우인지 확인합니다.
        if (!_raceRunning)
        {
            // 경기 전 상태에 맞게 버튼과 숫자 입력을 설정합니다.
            SetRaceControls(running: false);
        }
    }

    // 경기 진행 여부에 맞춰 버튼과 숫자 입력의 활성 상태를 변경하는 메서드입니다.
    private void SetRaceControls(bool running)
    {
        // 경기 중에는 시작 버튼을 비활성화하고, 경기 전에는 활성화합니다.
        _startButton.Enabled = !running;

        // 경기 중에만 일시정지 버튼을 사용할 수 있게 합니다.
        _pauseButton.Enabled = running;

        // 경기 중에는 말 수를 변경하지 못하게 합니다.
        _horseCountInput.Enabled = !running;

        // 경기 중에는 트랙 길이를 변경하지 못하게 합니다.
        _trackLengthInput.Enabled = !running;

        // 일시정지 버튼의 글자를 기본 상태로 되돌립니다.
        _pauseButton.Text = "Ⅱ  일시정지";

        // 일시정지 버튼의 배경색을 기본 주황색으로 되돌립니다.
        _pauseButton.BackColor = Color.FromArgb(245, 158, 11);
    }

    // 트랙 패널의 현재 크기에 맞춰 모든 말 레인의 너비를 조절하는 메서드입니다.
    private void ResizeLaneControls()
    {
        // 스크롤바와 여백을 제외한 레인 너비를 계산하며 최소 300픽셀을 보장합니다.
        int width = Math.Max(300, _trackPanel.ClientSize.Width - 26);

        // 트랙 패널에 들어 있는 모든 컨트롤을 하나씩 반복합니다.
        foreach (Control control in _trackPanel.Controls)
        {
            // 현재 레인 컨트롤의 너비를 계산한 값으로 변경합니다.
            control.Width = width;
        }
    }

    // 사용자가 메인 창을 닫기 직전에 실행되는 이벤트 처리 메서드입니다.
    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        // 진행 중인 경주 Task가 있다면 안전하게 취소를 요청합니다.
        _raceCancellation?.Cancel();

        // 더 이상 시간 Label을 갱신하지 않도록 타이머를 멈춥니다.
        _elapsedTimer.Stop();
    }

    // 화면의 여러 영역에서 공통으로 사용할 흰색 카드 패널을 만드는 메서드입니다.
    private static Panel CreateCard()
    {
        // 설정을 마친 새 Panel 객체를 호출한 곳으로 반환합니다.
        return new Panel
        {
            // 부모 영역 전체를 채우게 합니다.
            Dock = DockStyle.Fill,
            // 카드의 배경색을 흰색으로 지정합니다.
            BackColor = Color.White,
            // 카드 위아래에 5픽셀의 바깥 여백을 줍니다.
            Margin = new Padding(0, 5, 0, 5)
        };
    }

    // 숫자 입력 앞에 표시할 설명 Label을 만드는 메서드입니다.
    private static Label CreateCaption(string text)
    {
        // 설정을 마친 새 Label 객체를 호출한 곳으로 반환합니다.
        return new Label
        {
            // 지정한 너비와 높이를 사용하기 위해 자동 크기 조정을 끕니다.
            AutoSize = false,
            // 매개변수로 전달받은 설명 문자열을 표시합니다.
            Text = text,
            // Label의 너비를 72픽셀로 지정합니다.
            Width = 72,
            // Label의 높이를 36픽셀로 지정합니다.
            Height = 36,
            // 문자열을 Label의 정가운데에 맞춥니다.
            TextAlign = ContentAlignment.MiddleCenter,
            // 글자색을 회색 계열로 지정합니다.
            ForeColor = Color.FromArgb(71, 85, 105),
            // 다른 컨트롤과의 바깥 여백을 0으로 지정합니다.
            Margin = new Padding(0)
        };
    }

    // UI 컨트롤 사이에 원하는 너비의 빈 공간을 만드는 메서드입니다.
    private static Control CreateSpacer(int width)
    {
        // 화면에 색이 보이지 않는 작은 Panel을 빈 공간으로 반환합니다.
        return new Panel
        {
            // 매개변수로 전달받은 값을 빈 공간의 너비로 사용합니다.
            Width = width,
            // 높이는 배치에 영향을 거의 주지 않도록 1픽셀로 지정합니다.
            Height = 1,
            // 추가 바깥 여백을 사용하지 않습니다.
            Margin = new Padding(0)
        };
    }

    // NumericUpDown 컨트롤의 공통 속성을 설정하는 메서드입니다.
    private static void ConfigureNumberInput(
        // 설정할 NumericUpDown 객체를 전달받습니다.
        NumericUpDown input,
        // 사용자가 선택할 수 있는 최솟값입니다.
        int minimum,
        // 사용자가 선택할 수 있는 최댓값입니다.
        int maximum,
        // 프로그램을 처음 실행할 때 표시할 기본값입니다.
        int value,
        // NumericUpDown 컨트롤의 너비입니다.
        int width)
    {
        // 선택 가능한 최솟값을 지정합니다.
        input.Minimum = minimum;

        // 선택 가능한 최댓값을 지정합니다.
        input.Maximum = maximum;

        // 처음 표시할 숫자를 지정합니다.
        input.Value = value;

        // 컨트롤의 너비를 지정합니다.
        input.Width = width;

        // 컨트롤의 높이를 36픽셀로 지정합니다.
        input.Height = 36;

        // 입력된 숫자를 컨트롤 가운데에 맞춥니다.
        input.TextAlign = HorizontalAlignment.Center;

        // 숫자에 사용할 굵은 글꼴을 지정합니다.
        input.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // 위쪽에 3픽셀의 바깥 여백을 줍니다.
        input.Margin = new Padding(0, 3, 0, 0);
    }

    // Button 컨트롤의 공통 모양을 설정하는 메서드입니다.
    private static void ConfigureButton(Button button, string text, Color backColor, int width)
    {
        // 매개변수로 전달받은 문자열을 버튼에 표시합니다.
        button.Text = text;

        // 매개변수로 전달받은 값을 버튼 너비로 사용합니다.
        button.Width = width;

        // 버튼 높이를 38픽셀로 지정합니다.
        button.Height = 38;

        // 운영체제 기본 모양 대신 직접 지정한 색상을 사용할 수 있게 합니다.
        button.FlatStyle = FlatStyle.Flat;

        // 버튼의 테두리 두께를 0으로 만들어 테두리를 숨깁니다.
        button.FlatAppearance.BorderSize = 0;

        // 매개변수로 전달받은 색상을 버튼 배경색으로 사용합니다.
        button.BackColor = backColor;

        // 버튼 글자색을 흰색으로 지정합니다.
        button.ForeColor = Color.White;

        // 버튼에 사용할 굵은 글꼴을 지정합니다.
        button.Font = new Font("맑은 고딕", 9.5F, FontStyle.Bold);

        // 마우스를 버튼 위에 올리면 손가락 모양이 나타나게 합니다.
        button.Cursor = Cursors.Hand;

        // 버튼 좌우에 5픽셀, 위쪽에 2픽셀의 바깥 여백을 줍니다.
        button.Margin = new Padding(5, 2, 5, 0);
    }

    // TimeSpan 값을 "분:초.밀리초" 문자열로 변환하는 메서드입니다.
    private static string FormatTime(TimeSpan time)
    {
        // 00:00.000 형태로 만든 문자열을 호출한 곳으로 반환합니다.
        return $"{(int)time.TotalMinutes:00}:{time.Seconds:00}.{time.Milliseconds:000}";
    }
}
