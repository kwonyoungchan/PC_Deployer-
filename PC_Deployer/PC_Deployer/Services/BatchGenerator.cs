using PC_Deployer.Models;
using System;
using System.IO;
using System.Text;

namespace PC_Deployer.Services
{
    public static class BatchGenerator
    {
        public static void GenerateAllBatches(ProjectConfig config, string outputDir, string adminId, string adminPw)
        {
            // 배치 파일 공통 템플릿
            string template = @"@echo off
setlocal enabledelayedexpansion

:: [변수 주입]
set PC_ID={PC_ID}
set TARGET_IP={TARGET_IP}
set NEW_COMPUTER_NAME={PC_NAME}
set COMMON_ADMIN_ID={COMMON_ADMIN_ID}
set COMMON_ADMIN_PW={COMMON_ADMIN_PW}

title PC 사전 환경 세팅 - %PC_ID%

:: 1. 관리자 권한 확인
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [ERROR] 반드시 '관리자 권한으로 실행' 하십시오.
    pause & exit /b
)

echo ==================================================
echo  시뮬레이션 PC 사전 환경 구성 [%PC_ID%]
echo ==================================================

:: 2. 컴퓨터 이름 변경
wmic computersystem where name=""%computername%"" call rename name=""%NEW_COMPUTER_NAME%"" >nul 2>&1

:: 3. 공통 관리자 계정 생성 및 권한 부여
echo [+] 배포용 공통 관리자 계정 생성 중...
net user %COMMON_ADMIN_ID% %COMMON_ADMIN_PW% /add /y >nul 2>&1
net localgroup Administrators %COMMON_ADMIN_ID% /add >nul 2>&1
net localgroup ""관리자"" %COMMON_ADMIN_ID% /add >nul 2>&1
wmic useraccount where name='%COMMON_ADMIN_ID%' set passwordexpires=false >nul 2>&1

:: 4. 네트워크 어댑터 탐색 및 IP 설정
for /f ""tokens=3*"" %%i in ('netsh interface show interface ^| findstr ""Connected""') do (set NIC_NAME=%%j)
netsh interface ipv4 set address name=""%NIC_NAME%"" static %TARGET_IP% 255.255.255.0 192.168.0.1 1

:: 5. 보안 해제 및 통신 최적화
reg add HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System /v LocalAccountTokenFilterPolicy /t REG_DWORD /d 1 /f >nul 2>&1
netsh advfirewall set allprofiles state off >nul 2>&1
netsh int tcp set global autotuninglevel=disabled >nul 2>&1

:: 6. 불필요 서비스 비활성화 (업데이트, Copilot, 절전)
sc config wuauserv start= disabled >nul 2>&1
sc stop wuauserv >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot"" /v TurnOffWindowsCopilot /t REG_DWORD /d 1 /f >nul 2>&1
powercfg /x -monitor-timeout-ac 0
powercfg /x -standby-timeout-ac 0

echo ==================================================
echo  모든 사전 세팅이 완료되었습니다. (재부팅 필수)
echo ==================================================
pause";

            // [추가된 요구사항] 최상위 프로젝트 디렉토리 생성
            // 윈도우 폴더명에 사용할 수 없는 특수문자 제거 (안전성 확보)
            string safeProjectName = string.Join("_", config.Metadata.ProjectName.Split(Path.GetInvalidFileNameChars()));
            string projectDirPath = Path.Combine(outputDir, safeProjectName);

            if (!Directory.Exists(projectDirPath))
            {
                Directory.CreateDirectory(projectDirPath);
            }

            foreach (var group in config.Groups)
            {
                // [수정됨] outputDir 대신 새로 만든 projectDirPath 하위에 그룹 폴더 생성
                string safeGroupName = string.Join("_", group.Name.Split(Path.GetInvalidFileNameChars()));
                string groupDirPath = Path.Combine(projectDirPath, safeGroupName);

                if (!Directory.Exists(groupDirPath))
                {
                    Directory.CreateDirectory(groupDirPath);
                }

                foreach (var pc in group.Pcs)
                {
                    string content = template
                        .Replace("{PC_ID}", pc.Name)
                        .Replace("{TARGET_IP}", pc.IpAddress)
                        .Replace("{PC_NAME}", pc.Name)
                        .Replace("{COMMON_ADMIN_ID}", adminId)
                        .Replace("{COMMON_ADMIN_PW}", adminPw);

                    // 그룹 폴더(groupDirPath) 안에 파일 저장
                    string fileName = Path.Combine(groupDirPath, $"Setup_{pc.Name}.bat");

                    // 한글 인코딩(CP949) 유지 필수
                    File.WriteAllText(fileName, content, Encoding.GetEncoding(949));
                }
            }
        }
    }
}