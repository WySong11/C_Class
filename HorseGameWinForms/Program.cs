// 이 파일에서 사용할 클래스들을 HorseGameWinForms라는 이름 공간으로 묶습니다.
namespace HorseGameWinForms;

// 프로그램이 시작될 때 가장 먼저 사용되는 클래스입니다.
internal static class Program
{
    // Windows Forms 프로그램은 Windows의 COM 기능을 사용할 수 있으므로
    // Main 메서드에 STAThread 특성을 붙입니다.
    [STAThread]
    // 프로그램의 시작점인 Main 메서드입니다.
    private static void Main()
    {
        // 고해상도 화면, 기본 글꼴 등 Windows Forms의 기본 설정을 적용합니다.
        ApplicationConfiguration.Initialize();

        // MainForm 객체를 생성하고 화면에 표시한 뒤 메시지 처리를 시작합니다.
        Application.Run(new MainForm());
    }
}
