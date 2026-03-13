using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using PC_Deployer.Models;
using System.Net.NetworkInformation; // Ping 사용을 위해 추가

namespace PC_Deployer.Services
{
    public class DeploymentManager
    {
        // UI의 RichTextBox에 색상과 함께 로그를 띄우기 위한 델리게이트 이벤트
        public event Action<string, Color> OnLog;


        public async Task DeployToPcAsync(PcNode pc, string adminId, string adminPw, string deployDir, string msiSourcePath)
        {
            string targetIp = pc.IpAddress;
            // 예: C$\SW_Update 형태의 입력을 UNC 경로로 변환 (\\192.168.0.10\C$\SW_Update)
            string remoteUncPath = $@"\\{targetIp}\{deployDir}";

            // WMIC 명령어를 위한 타겟 PC 로컬 경로 (예: C:\SW_Update)
            string localDeployPath = deployDir.Replace("$", ":");
            string msiFileName = Path.GetFileName(msiSourcePath);

            try
            {
                Log($"[{targetIp}] [{pc.Name}] 배포 작업을 시작합니다.", Color.Cyan);

                // [방어 1] Ping 테스트 (빠른 오프라인 체크)
                using (Ping pingSender = new Ping())
                {
                    var reply = pingSender.Send(targetIp, 1500); // 1.5초 타임아웃
                    if (reply.Status != IPStatus.Success)
                    {
                        Log($"[{targetIp}] Ping 응답 없음. PC 전원이나 네트워크 연결을 확인하세요.", Color.Red);
                        return; // 타임아웃 방지를 위해 즉시 종료
                    }
                }

                // 1. 네트워크 인증
                RunCommand("net", $@"use \\{targetIp}\IPC$ /delete /y");
                if (!RunCommand("net", $@"use \\{targetIp}\IPC$ {adminPw} /user:{adminId}"))
                {
                    Log($"[{targetIp}] 인증 실패! 사전 세팅(.bat) 실행 여부를 확인하세요.", Color.Red);
                    return;
                }

                // [방어 2] 프로세스 종료 (실패해도 무시)
                Log($"[{targetIp}] 방해 프로세스 정리 중...", Color.White);
                RunCommand("taskkill", $"/S {targetIp} /U {adminId} /P {adminPw} /IM CBRN-BTD.exe /F");
                RunCommand("taskkill", $"/S {targetIp} /U {adminId} /P {adminPw} /IM msiexec.exe /F"); // 좀비 설치기 제거
                await Task.Delay(1000);


                // [방어 3] C$ 접근 권한 및 파일 복사 예외 처리
                Log($"[{targetIp}] 파일 전송 중...", Color.White);
                try
                {
                    if (!Directory.Exists(remoteUncPath)) Directory.CreateDirectory(remoteUncPath);
                    File.Copy(msiSourcePath, Path.Combine(remoteUncPath, Path.GetFileName(msiSourcePath)), true);
                }
                catch (UnauthorizedAccessException)
                {
                    Log($"[{targetIp}] 액세스 거부됨! 대상 PC의 UAC 리모트 보안이 해제되지 않았습니다.", Color.Red);
                    return;
                }

                // MSI 복사 (덮어쓰기)
                string destMsiPath = Path.Combine(remoteUncPath, msiFileName);
                File.Copy(msiSourcePath, destMsiPath, true);

                // 4. [요구사항 4.1] app.config 실시간 생성 및 복사
                string configContent = ConfigGenerator.GenerateAppConfig(pc);
                File.WriteAllText(Path.Combine(remoteUncPath, "app.config"), configContent, System.Text.Encoding.UTF8);
                Log($"[{targetIp}] app.config (엔드포인트 설정) 파일 생성 및 전송 완료.", Color.Lime);

                // 5. 백그라운드 원격 무인 설치 (WMIC)
                Log($"[{targetIp}] 백그라운드 자동 설치 명령을 전송합니다...", Color.White);
                string remoteMsiLocalPath = $@"{localDeployPath}\{msiFileName}";
                string wmicArgs = $@"/node:{targetIp} /user:""{adminId}"" /password:""{adminPw}"" process call create ""cmd.exe /c msiexec.exe /i {remoteMsiLocalPath} /qn /norestart ALLUSERS=1""";

                RunCommand("wmic", wmicArgs);

                Log($"[{targetIp}] 배포 명령 전송 및 처리 완료!", Color.Lime);
            }
            catch (Exception ex)
            {
                Log($"[{targetIp}] 작업 중 에러 발생: {ex.Message}", Color.Red);
            }
            finally
            {
                // 6. 보안을 위한 연결 해제
                RunCommand("net", $@"use \\{targetIp}\IPC$ /delete /y");
                Log($"[{targetIp}] 세션 연결 해제 완료.", Color.Gray);
            }
        }

        // 명령 프롬프트(cmd) 명령어 실행을 위한 헬퍼 메서드
        private bool RunCommand(string command, string arguments)
        {
            var psi = new ProcessStartInfo
            {
                FileName = command,
                Arguments = arguments,
                CreateNoWindow = true,
                UseShellExecute = false,
                StandardOutputEncoding = System.Text.Encoding.GetEncoding(949) // 한글 깨짐 방지
            };

            using (var process = Process.Start(psi))
            {
                process.WaitForExit();
                return process.ExitCode == 0;
            }
        }

        private void Log(string message, Color color)
        {
            OnLog?.Invoke(message, color);
        }
    }
}