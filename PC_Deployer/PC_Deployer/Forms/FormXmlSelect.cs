using PC_Deployer.Models; // 제공해주신 모델 네임스페이스
using System;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace PC_Deployer.Forms
{
    public partial class FormXmlSelect : Form
    {
        public FormXmlSelect()
        {
            InitializeComponent();
        }

        private void btnSelectXml_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                ofd.Title = "프로젝트 설정 XML 파일 선택";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadProjectXml(ofd.FileName);
                }
            }
        }

        private void LoadProjectXml(string filePath)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(ProjectConfig));
                using (StreamReader reader = new StreamReader(filePath))
                {
                    ProjectConfig config = (ProjectConfig)serializer.Deserialize(reader);

                    if (config != null)
                    {
                        MessageBox.Show($"[{config.Metadata.ProjectName}] 프로젝트를 성공적으로 불러왔습니다.", "로드 성공", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 메인 폼으로 데이터 전달 및 화면 전환
                        FormMain mainForm = new FormMain(config);
                        this.Hide();
                        mainForm.ShowDialog();
                        this.Close(); // 메인 폼이 닫히면 프로그램 완전 종료
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"XML 파일을 읽는 중 오류가 발생했습니다.\n\n{ex.Message}", "로드 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}