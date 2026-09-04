using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HorseGameUseTaskFile
{
    // 파일 저장 / 불러오기를 담당하는 클래스
    class FileManager
    {
        // 실행 파일이 있는 위치
        // 예:
        // bin\Debug\net8.0\
        private static readonly string basePath =
            AppContext.BaseDirectory;


        // save 폴더 경로
        private static readonly string saveFolder =
            Path.Combine(
                basePath,
                "save");


        // 최종 저장 파일 경로
        //
        // save\Hisotry.txt
        private static readonly string historyFile =
            Path.Combine(
                saveFolder,
                "Hisotry.txt");


        // ==========================================
        // 경기 결과 저장
        // ==========================================
        public static async Task SaveRaceResultAsync(
            List<HorseClass> horses)
        {
            try
            {
                // save 폴더가 존재하지 않으면 생성합니다.
                Directory.CreateDirectory(saveFolder);


                // Rank 순서대로 정렬
                var result = horses
                    .OrderBy(h => h.Rank)
                    .ToList();


                // 문자열을 효율적으로 만들기 위한 객체
                StringBuilder sb = new StringBuilder();


                // 경기 구분선
                sb.AppendLine(
                    "========================================");


                // 저장 시간
                sb.AppendLine(
                    $"경기 날짜 : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");


                sb.AppendLine(
                    "========================================");


                // 말들의 경기 결과 저장
                foreach (var horse in result)
                {
                    sb.AppendLine(
                        $"{horse.Rank}등 : {horse.Name} | " +
                        $"거리 : {horse.Position} | " +
                        $"출발 : {horse.GetStartTime()} | " +
                        $"도착 : {horse.GetEndTime()} | " +
                        $"기록 : {horse.GetRaceTime()}");
                }


                sb.AppendLine();


                /*
                 * 기존 파일 뒤에 내용을 추가합니다.
                 *
                 * WriteAllTextAsync()
                 * → 기존 내용을 삭제하고 새로 저장
                 *
                 * AppendAllTextAsync()
                 * → 기존 내용을 유지하고 뒤에 추가
                 *
                 * 경기 기록은 계속 쌓여야 하므로
                 * AppendAllTextAsync()를 사용합니다.
                 */
                await File.AppendAllTextAsync(
                    historyFile,
                    sb.ToString(),
                    Encoding.UTF8);


                Console.WriteLine();

                Console.WriteLine(
                    "경기 결과가 저장되었습니다.");

                Console.WriteLine(
                    $"저장 위치 : {historyFile}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine(
                    "파일을 저장할 권한이 없습니다.");

                Console.WriteLine(
                    $"오류 : {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine(
                    "파일 저장 중 문제가 발생했습니다.");

                Console.WriteLine(
                    $"오류 : {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "알 수 없는 오류가 발생했습니다.");

                Console.WriteLine(
                    $"오류 종류 : {ex.GetType().Name}");

                Console.WriteLine(
                    $"오류 내용 : {ex.Message}");
            }
        }


        // ==========================================
        // 경기 기록 불러오기
        // ==========================================
        public static async Task LoadHistoryAsync()
        {
            try
            {
                // 저장 파일이 존재하는지 검사
                if (!File.Exists(historyFile))
                {
                    Console.WriteLine();

                    Console.WriteLine(
                        "저장된 경기 기록이 없습니다.");

                    return;
                }


                // 파일 전체 내용 읽기
                string text =
                    await File.ReadAllTextAsync(
                        historyFile,
                        Encoding.UTF8);


                Console.WriteLine();

                Console.WriteLine(
                    "========== 경기 기록 ==========");

                Console.WriteLine();

                Console.WriteLine(text);

                Console.WriteLine(
                    "==============================");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine(
                    "파일을 읽을 권한이 없습니다.");

                Console.WriteLine(
                    $"오류 : {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine(
                    "파일을 읽는 중 문제가 발생했습니다.");

                Console.WriteLine(
                    $"오류 : {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "알 수 없는 오류가 발생했습니다.");

                Console.WriteLine(
                    $"오류 종류 : {ex.GetType().Name}");

                Console.WriteLine(
                    $"오류 내용 : {ex.Message}");
            }
        }


        // ==========================================
        // 저장 파일이 존재하는지 확인
        // ==========================================
        public static bool HasHistory()
        {
            return File.Exists(historyFile);
        }


        // ==========================================
        // 저장 파일 경로 반환
        // ==========================================
        public static string GetHistoryFilePath()
        {
            return historyFile;
        }
    }
}