# HorseGame Windows Forms

첨부된 콘솔 기반 HorseGame을 Windows Forms UI로 변환한 프로젝트입니다.

## 개발 기준

- .NET 10 LTS
- C# 14
- Windows Forms
- `Task`, `async`, `await`, `Task.Delay()` 사용

## 주요 기능

- 말 2~8마리 선택
- 트랙 길이 50~300 선택
- 말마다 독립적인 비동기 경주 실행
- 약 16ms 간격과 `deltaTime`을 이용한 부드러운 말 이동
- 목표 속도를 향한 자연스러운 가속 및 감속
- 말 위치 실시간 표시
- 경기 일시정지 및 계속하기
- 경기 초기화
- 결승선 도착 순서와 기록 표시
- 출발/도착 시각 및 경기 소요 시간 표시
- 입문자가 코드를 따라갈 수 있도록 주요 소스의 각 실행문과 속성에 한글 주석 제공

## 입문자용 소스 읽기 순서

1. `Program.cs`에서 Windows Forms 프로그램이 시작되는 과정을 확인합니다.
2. `Horse.cs`에서 말 한 마리의 데이터가 어떻게 저장되는지 확인합니다.
3. `MainForm.cs`의 `BuildRace()`에서 말과 레인이 만들어지는 과정을 확인합니다.
4. `StartButton_Click()`에서 말마다 Task가 시작되는 과정을 확인합니다.
5. `RunHorseAsync()`에서 `deltaTime`, 속도, `await Task.Delay(16)`으로 말이 부드럽게 이동하는 과정을 확인합니다.
6. `HorseLaneControl.cs`에서 말과 결승선을 화면에 그리는 과정을 확인합니다.

## 실행 방법

1. Windows에서 Visual Studio를 실행합니다.
2. `HorseGameWinForms.sln` 파일을 엽니다.
3. .NET 10 SDK가 없다면 Visual Studio Installer에서 .NET 10 개발 도구를 설치합니다.
4. `F5`를 누르거나 상단의 시작 버튼을 누릅니다.

명령 프롬프트를 사용할 경우 프로젝트 폴더에서 다음 명령을 실행할 수 있습니다.

```powershell
dotnet restore
dotnet run
```

## 기존 Thread 버전과의 차이

| Thread 콘솔 버전 | Windows Forms Task 버전 |
|---|---|
| `Thread`를 직접 생성 | 말마다 비동기 `Task` 실행 |
| `Thread.Sleep()` | `await Task.Delay()` |
| `Thread.Join()` | `await Task.WhenAll()` |
| `Console.WriteLine()` | 트랙과 결과 표를 실시간 갱신 |
| `lock`으로 콘솔 보호 | UI 동기화 컨텍스트에서 안전하게 순차 갱신 |

WinForms의 UI Thread에서 `Thread.Sleep()`을 실행하면 창이 멈춘 것처럼 보입니다. 이 프로젝트는 대기할 때 Thread를 막지 않는 `Task.Delay()`를 사용하므로 경주 중에도 버튼과 화면이 계속 반응합니다.
