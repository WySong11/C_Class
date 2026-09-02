// 부드러운 선과 둥근 사각형을 그리기 위한 네임스페이스입니다.
using System.Drawing.Drawing2D;
// WinForms 컨트롤을 만들기 위한 네임스페이스입니다.
using System.ComponentModel;

// 이 파일의 클래스를 HorseGameWinForms라는 이름 공간으로 묶습니다.
namespace HorseGameWinForms;

/// <summary>
/// 말의 이동 위치를 트랙 위에 직접 그리는 사용자 정의 컨트롤입니다.
/// </summary>
internal sealed class HorseLaneControl : Control
{
    // 화면에 표시할 말의 현재 위치입니다.
    // 소수점 위치를 사용해야 프레임마다 조금씩 부드럽게 이동할 수 있습니다.
    private float _position;

    // 결승선까지의 전체 트랙 길이이며 기본값은 100입니다.
    private int _trackLength = 100;

    // 화면에 표시할 말 이름이며 기본값은 "말"입니다.
    private string _horseName = "말";

    // 말의 거리 글자에 사용할 색상입니다.
    private Color _laneColor = Color.MediumSeaGreen;

    // HorseLaneControl 객체를 만들 때 실행되는 생성자입니다.
    public HorseLaneControl()
    {
        // 화면을 이중 버퍼링하여 움직일 때 깜빡이는 현상을 줄입니다.
        DoubleBuffered = true;

        // 컨트롤이 너무 작아지지 않도록 최소 크기를 지정합니다.
        MinimumSize = new Size(300, 58);

        // 컨트롤의 기본 높이를 68픽셀로 지정합니다.
        Height = 68;

        // 각 레인 위아래에 4픽셀의 바깥 여백을 줍니다.
        Margin = new Padding(0, 4, 0, 4);

        // 말 이름에 사용할 기본 글꼴을 지정합니다.
        Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
    }

    // 말의 현재 위치를 읽거나 변경하는 속성입니다.
    // DefaultValue는 실제 값을 설정하는 기능이 아닙니다.
    // WinForms 디자이너에게 “이 값이 기본값과 다를 때만 Designer.cs에 저장하세요”라고 알려주는 역할입니다.
    [DefaultValue(0F)]
    public float Position
    {
        // 현재 위치 값을 반환합니다.
        get => _position;

        // 새로운 위치 값이 전달되면 실행됩니다.
        set
        {
            // 위치가 0보다 작거나 결승선을 넘지 않도록 범위를 제한합니다.
            _position = Math.Clamp(value, 0F, TrackLength);

            // 값이 바뀌었으므로 컨트롤을 다시 그리도록 요청합니다.
            Invalidate();
        }
    }

    // 전체 트랙 길이를 읽거나 변경하는 속성입니다.
    [DefaultValue(100)]
    public int TrackLength
    {
        // 현재 트랙 길이를 반환합니다.
        get => _trackLength;

        // 새로운 트랙 길이가 전달되면 실행됩니다.
        set
        {
            // 0으로 나누는 문제를 막기 위해 최소 길이를 1로 제한합니다.
            _trackLength = Math.Max(1, value);

            // 기존 위치가 새로운 트랙 길이를 넘지 않도록 다시 제한합니다.
            _position = Math.Clamp(_position, 0F, _trackLength);

            // 변경된 트랙을 화면에 다시 그리도록 요청합니다.
            Invalidate();
        }
    }

    // 화면에 표시할 말 이름을 읽거나 변경하는 속성입니다.
    [DefaultValue("말")]
    public string HorseName
    {
        // 현재 말 이름을 반환합니다.
        get => _horseName;

        // 새로운 말 이름이 전달되면 실행됩니다.
        set
        {
            // 전달받은 이름을 필드에 저장합니다.
            _horseName = value;

            // 이름이 바뀌었으므로 화면을 다시 그립니다.
            Invalidate();
        }
    }

    // 레인에서 사용할 강조 색상을 읽거나 변경하는 속성입니다.
    [DefaultValue(typeof(Color), "MediumSeaGreen")]
    public Color LaneColor
    {
        // 현재 강조 색상을 반환합니다.
        get => _laneColor;

        // 새로운 색상이 전달되면 실행됩니다.
        set
        {
            // 전달받은 색상을 필드에 저장합니다.
            _laneColor = value;

            // 색상이 바뀌었으므로 화면을 다시 그립니다.
            Invalidate();
        }
    }

    // Windows가 이 컨트롤을 그려야 할 때 자동으로 호출하는 메서드입니다.
    protected override void OnPaint(PaintEventArgs e)
    {
        // 부모 Control 클래스의 기본 그리기 작업을 먼저 실행합니다.
        base.OnPaint(e);

        // 선과 글자가 거칠게 보이지 않도록 안티앨리어싱을 적용합니다.
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // 컨트롤 안에서 실제 레인으로 사용할 사각형 영역을 계산합니다.
        Rectangle lane = new(6, 8, Math.Max(20, Width - 12), Math.Max(20, Height - 16));

        // 계산한 사각형을 모서리가 둥근 경로로 변환합니다.
        using GraphicsPath path = RoundedRectangle(lane, 12);

        // 레인 내부를 칠할 연한 회색 브러시를 만듭니다.
        using SolidBrush laneBrush = new(Color.FromArgb(245, 247, 250));

        // 레인 테두리를 그릴 펜을 만듭니다.
        using Pen lanePen = new(Color.FromArgb(220, 225, 232), 1.5F);

        // 둥근 레인 내부를 배경색으로 채웁니다.
        e.Graphics.FillPath(laneBrush, path);

        // 둥근 레인의 테두리를 그립니다.
        e.Graphics.DrawPath(lanePen, path);

        // 레인 왼쪽에서 말 이름이 차지할 너비를 지정합니다.
        const int nameWidth = 76;

        // 결승선의 X 좌표를 레인 오른쪽에서 32픽셀 떨어진 곳으로 정합니다.
        int finishX = lane.Right - 32;

        // 말이 출발할 X 좌표를 말 이름 영역 다음 위치로 정합니다.
        int startX = lane.Left + nameWidth;

        // 말이 실제로 이동할 수 있는 화면상의 가로 길이를 계산합니다.
        int usableWidth = Math.Max(1, finishX - startX - 28);

        // 현재 위치를 0.0부터 1.0 사이의 진행 비율로 계산합니다.
        float ratio = Position / TrackLength;

        // 진행 비율을 이용해 말 그림의 현재 X 좌표를 계산합니다.
        // X 좌표도 float로 유지하여 정수 픽셀 단위의 끊김을 줄입니다.
        float horseX = startX + usableWidth * ratio;

        // 말 이름을 그릴 진한 색상의 브러시를 만듭니다.
        using SolidBrush nameBrush = new(Color.FromArgb(45, 55, 72));

        // 레인의 왼쪽 영역에 말 이름을 그립니다.
        e.Graphics.DrawString(HorseName, Font, nameBrush, lane.Left + 12, lane.Top + 16);

        // 출발선부터 결승선까지 이어지는 점선을 그릴 펜을 만듭니다.
        using Pen dashPen = new(Color.FromArgb(205, 210, 218), 2F)
        {
            // 일반 실선이 아니라 점선 형태로 지정합니다.
            DashStyle = DashStyle.Dash
        };

        // 레인 중앙에 출발 지점부터 결승선까지 점선을 그립니다.
        e.Graphics.DrawLine(dashPen, startX, lane.Top + lane.Height / 2, finishX, lane.Top + lane.Height / 2);

        // 계산한 위치에 체크무늬 결승선을 그립니다.
        DrawFinishLine(e.Graphics, finishX, lane.Top + 7, lane.Bottom - 7);

        // 말 이모지를 그리기 위해 이모지를 지원하는 글꼴을 만듭니다.
        using Font horseFont =
            new("Segoe UI Emoji", 20F, FontStyle.Regular);

        // 화면에 표시할 말 이모지입니다.
        string horseEmoji = "🏇";

        // 말 이모지가 차지할 크기를 계산합니다.
        SizeF horseSize =
            e.Graphics.MeasureString(horseEmoji, horseFont);

        // 말 그림의 왼쪽 위치를 계산합니다.
        float horseLeft =
            horseX - horseSize.Width / 2F;

        // 말 그림의 위쪽 위치를 계산합니다.
        float horseTop =
            lane.Top + 8;

        // 현재 Graphics의 변환 상태를 저장합니다.
        GraphicsState savedState =
            e.Graphics.Save();

        // X축 방향을 반전시켜 말이 오른쪽을 바라보게 합니다.
        e.Graphics.ScaleTransform(-1F, 1F);

        // 좌우가 반전된 말 이모지를 그립니다.
        e.Graphics.DrawString(
            horseEmoji,
            horseFont,
            Brushes.SaddleBrown,
            -(horseLeft + horseSize.Width),
            horseTop);

        // 반전하기 전 Graphics 상태로 되돌립니다.
        // 이 작업을 하지 않으면 이후에 그리는 거리 글자까지 반전됩니다.
        e.Graphics.Restore(savedState);

        // 현재 거리와 전체 거리를 "현재/전체" 문자열로 만듭니다.
        string distanceText = $"{Position:0}/{TrackLength}";

        // 거리 표시에 사용할 작은 글꼴을 만듭니다.
        using Font distanceFont = new("맑은 고딕", 8.5F, FontStyle.Regular);

        // 거리 문자열이 화면에서 차지할 크기를 미리 계산합니다.
        SizeF textSize = e.Graphics.MeasureString(distanceText, distanceFont);

        // 각 말에 지정된 강조 색상으로 거리 글자를 그릴 브러시를 만듭니다.
        using SolidBrush distanceBrush = new(LaneColor);

        // 거리 글자가 결승선 오른쪽으로 넘어가지 않도록 위치를 제한해 그립니다.
        e.Graphics.DrawString(
            // 화면에 출력할 거리 문자열입니다.
            distanceText,
            // 거리 문자열에 적용할 글꼴입니다.
            distanceFont,
            // 거리 문자열에 적용할 색상 브러시입니다.
            distanceBrush,
            // 말 위치와 결승선 위치 중 더 왼쪽인 값을 X 좌표로 사용합니다.
            Math.Min(horseX, finishX - textSize.Width),
            // 거리 문자열의 Y 좌표를 레인 아래쪽으로 정합니다.
            lane.Bottom - 20);
    }

    // 체크무늬 결승선을 그리는 메서드입니다.
    private static void DrawFinishLine(Graphics graphics, int x, int top, int bottom)
    {
        // 체크무늬 한 칸의 크기를 6픽셀로 정합니다.
        const int cell = 6;

        // 현재 그리고 있는 체크무늬의 행 번호입니다.
        int row = 0;

        // 결승선의 위쪽부터 아래쪽까지 6픽셀씩 이동하며 반복합니다.
        for (int y = top; y < bottom; y += cell)
        {
            // 체크무늬 한 행에 두 개의 칸을 그립니다.
            for (int column = 0; column < 2; column++)
            {
                // 행과 열 번호에 따라 흰색과 검은색을 번갈아 선택합니다.
                Color color = (row + column) % 2 == 0 ? Color.White : Color.FromArgb(35, 40, 48);

                // 선택한 색상으로 사각형을 칠할 브러시를 만듭니다.
                using SolidBrush brush = new(color);

                // 현재 위치에 체크무늬 사각형 한 칸을 그립니다.
                graphics.FillRectangle(brush, x + column * cell, y, cell, Math.Min(cell, bottom - y));
            }

            // 다음 체크무늬 행으로 이동하기 위해 행 번호를 증가시킵니다.
            row++;
        }
    }

    // 일반 사각형을 모서리가 둥근 GraphicsPath로 만드는 메서드입니다.
    private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
    {
        // 둥근 모서리에 사용할 원의 지름을 계산합니다.
        int diameter = radius * 2;

        // 선과 곡선을 저장할 빈 GraphicsPath 객체를 만듭니다.
        GraphicsPath path = new();

        // 왼쪽 위 모서리의 4분원 곡선을 추가합니다.
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);

        // 오른쪽 위 모서리의 4분원 곡선을 추가합니다.
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);

        // 오른쪽 아래 모서리의 4분원 곡선을 추가합니다.
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);

        // 왼쪽 아래 모서리의 4분원 곡선을 추가합니다.
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);

        // 마지막 곡선과 첫 번째 곡선을 연결해 닫힌 도형으로 만듭니다.
        path.CloseFigure();

        // 완성한 둥근 사각형 경로를 호출한 곳으로 반환합니다.
        return path;
    }
}
