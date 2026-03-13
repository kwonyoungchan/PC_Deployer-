using System;
using System.Windows.Forms;
using PC_Deployer.Forms;

namespace PC_Deployer
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 시작 화면을 XML 선택 창으로 지정
            Application.Run(new FormXmlSelect());
        }
    }
}