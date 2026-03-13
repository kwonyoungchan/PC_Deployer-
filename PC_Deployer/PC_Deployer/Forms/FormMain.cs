using PC_Deployer.Models;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PC_Deployer.Forms
{
    public partial class FormMain : Form
    {
        private ProjectConfig _config;

        public FormMain(ProjectConfig config)
        {
            InitializeComponent();
            _config = config;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            this.Text = $"자동 배포 시스템 - [{_config.Metadata.ProjectName}]";
            LoadGroupsToGrid();
            LogMsg("프로젝트 설정이 성공적으로 로드되었습니다.", Color.Cyan);
            LogMsg("배포 전 반드시 관리자 ID와 PW를 확인해 주세요.", Color.Yellow);
        }

        // XML에서 읽은 그룹 정보를 DataGridView에 표시
        private void LoadGroupsToGrid()
        {
            dgvGroups.Rows.Clear();
            foreach (var group in _config.Groups)
            {
                dgvGroups.Rows.Add(group.Name, group.Pcs.Count, "");
            }
        }

        // DataGridView 내 '찾기(...)' 버튼 클릭 이벤트
        private void dgvGroups_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colBtnBrowse.Index && e.RowIndex >= 0)
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "MSI Installer (*.msi)|*.msi|All Files (*.*)|*.*";
                    ofd.Title = "설치할 MSI 파일 선택";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        dgvGroups.Rows[e.RowIndex].Cells[colMsiPath.Index].Value = ofd.FileName;
                        LogMsg($"[{dgvGroups.Rows[e.RowIndex].Cells[colGroupName.Index].Value}] 그룹에 MSI 파일이 할당되었습니다.", Color.White);
                    }
                }
            }
        }

        // [요구사항 2] 사전 설정 배치 파일 생성 버튼
        private void btnGenerateBatch_Click(object sender, EventArgs e)
        {
            if (!ValidateAdminInfo()) return;

            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "배치 파일(.bat)을 저장할 폴더를 선택하세요.";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    LogMsg("========================================", Color.Cyan);
                    LogMsg("사전 설정 배치 파일 생성을 시작합니다...", Color.Cyan);

                    try
                    {
                        // BatchGenerator 클래스 호출 (경로와 관리자 계정 정보 전달)
                        PC_Deployer.Services.BatchGenerator.GenerateAllBatches(
                            _config,
                            fbd.SelectedPath,
                            txtAdminId.Text,
                            txtAdminPw.Text
                        );

                        LogMsg($"> 저장 경로: {fbd.SelectedPath}", Color.White);
                        LogMsg("모든 배치 파일 생성 완료!", Color.Lime);
                    }
                    catch (Exception ex)
                    {
                        LogMsg($"[오류] 배치 파일 생성 중 문제가 발생했습니다: {ex.Message}", Color.Red);
                    }
                }
            }
        }

        // [요구사항 3] 프로그램 일괄 배포 진행 버튼
        private async void btnDeploy_Click(object sender, EventArgs e)
        {
            if (!ValidateAdminInfo()) return;

            // 1. 스레드 안전성을 위해 Task.Run 진입 전 UI(그리드)에서 MSI 경로 정보 추출
            var groupMsiMap = new System.Collections.Generic.Dictionary<string, string>();
            foreach (DataGridViewRow row in dgvGroups.Rows)
            {
                string groupName = row.Cells[colGroupName.Index].Value?.ToString();
                string msiPath = row.Cells[colMsiPath.Index].Value?.ToString();

                if (string.IsNullOrWhiteSpace(msiPath) || !File.Exists(msiPath))
                {
                    MessageBox.Show($"[{groupName}] 그룹에 유효한 MSI 파일 경로가 지정되지 않았습니다.", "배포 오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!string.IsNullOrEmpty(groupName))
                {
                    groupMsiMap[groupName] = msiPath;
                }
            }

            // 배포 중 버튼 비활성화 (중복 클릭 방지)
            btnGenerateBatch.Enabled = false;
            btnDeploy.Enabled = false;

            LogMsg("========================================", Color.Cyan);
            LogMsg("프로그램 일괄 배포 작업을 시작합니다.", Color.Lime);
            LogMsg("========================================", Color.Cyan);

            string adminId = txtAdminId.Text;
            string adminPw = txtAdminPw.Text;
            string deployDir = txtDeployDir.Text;

            // 2. 비동기로 배포 프로세스 실행 (UI 멈춤 방지)
            await Task.Run(async () =>
            {
                try
                {
                    // DeploymentManager 인스턴스화 및 로그 이벤트 연결
                    var deployer = new PC_Deployer.Services.DeploymentManager();
                    deployer.OnLog += (msg, color) => LogMsg(msg, color); // UI 로그창으로 전달

                    // 설정된 그룹 및 PC 순회 배포
                    foreach (var group in _config.Groups)
                    {
                        if (groupMsiMap.TryGetValue(group.Name, out string currentMsiPath))
                        {
                            LogMsg($"\n>> [{group.Name}] 그룹 배포를 준비합니다. (PC {group.Pcs.Count}대)", Color.Yellow);

                            foreach (var pc in group.Pcs)
                            {
                                // 해당 PC로 비동기 배포 수행 (순차 진행)
                                // 필요에 따라 이 부분을 Task.WhenAll 로 묶으면 병렬 배포도 가능합니다.
                                await deployer.DeployToPcAsync(pc, adminId, adminPw, deployDir, currentMsiPath);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogMsg($"[치명적 오류] 배포 시스템 실행 중 에러가 발생했습니다: {ex.Message}", Color.Red);
                }
            });

            LogMsg("========================================", Color.Cyan);
            LogMsg("모든 배포 작업이 종료되었습니다.", Color.Lime);

            // 배포 종료 후 버튼 활성화
            btnGenerateBatch.Enabled = true;
            btnDeploy.Enabled = true;
        }
        // 관리자 ID/PW 입력 검증 (방어 로직)
        private bool ValidateAdminInfo()
        {
            if (string.IsNullOrWhiteSpace(txtAdminId.Text) || string.IsNullOrWhiteSpace(txtAdminPw.Text))
            {
                MessageBox.Show("배포를 위한 관리자 ID와 비밀번호를 입력해야 합니다.", "설정 누락", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDeployDir.Text))
            {
                MessageBox.Show("배포 디렉토리를 지정해야 합니다. (예: C$\\SW_Update)", "설정 누락", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        // 스레드 안전(Thread-Safe)한 로그 출력 도우미 함수
        public void LogMsg(string message, Color color)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke(new Action(() => LogMsg(message, color)));
                return;
            }

            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = color;
            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            rtbLog.ScrollToCaret();
        }
    }
}