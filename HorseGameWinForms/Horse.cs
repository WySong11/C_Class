// 이 파일에서 사용할 클래스들을 HorseGameWinForms라는 이름 공간으로 묶습니다.
namespace HorseGameWinForms;

/// <summary>
/// 말 한 마리의 경기 정보를 저장합니다.
/// </summary>
// sealed는 Horse 클래스를 다른 클래스가 상속하지 못하게 합니다.
internal sealed class Horse
{
    // Horse 객체가 만들어질 때 말 이름과 레인 번호를 전달받습니다.
    public Horse(string name, int lane)
    {
        // 전달받은 말 이름을 Name 속성에 저장합니다.
        Name = name;

        // 전달받은 레인 번호를 Lane 속성에 저장합니다.
        Lane = lane;
    }

    // 말 이름을 읽을 수 있는 속성입니다.
    public string Name { get; }

    // 말이 달리는 레인 번호를 읽을 수 있는 속성입니다.
    public int Lane { get; }

    // 말의 현재 이동 거리를 저장합니다.
    public int Position { get; set; }

    // 말이 결승선을 통과했는지를 저장합니다.
    public bool Finished { get; set; }

    // 말의 최종 순위를 저장합니다.
    public int Rank { get; set; }

    // 경기를 시작한 시각을 저장합니다.
    public DateTime StartTime { get; set; }

    // 결승선을 통과한 시각을 저장합니다.
    public DateTime EndTime { get; set; }

    // 도착 시각에서 출발 시각을 빼서 실제 경기 시간을 계산합니다.
    public TimeSpan RaceTime => EndTime - StartTime;

    // 경기 시간을 "분:초.밀리초" 형태의 문자열로 변환합니다.
    public string RaceTimeText =>
        // TotalMinutes는 전체 분, Seconds는 초, Milliseconds는 밀리초를 나타냅니다.
        $"{(int)RaceTime.TotalMinutes:00}:{RaceTime.Seconds:00}.{RaceTime.Milliseconds:000}";
}
