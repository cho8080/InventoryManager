namespace InventoryManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // WinForms 기본 설정(글꼴, 고해상도 화면 대응)을 켠다.
            ApplicationConfiguration.Initialize();

            // 메인 화면(Form1)을 만들어서 띄운다. 이 창을 닫으면 프로그램이 끝난다.
            // 로그인 창은 나중에 다시 붙일 거라 지금은 건너뛴다.
            Application.Run(new Form1());
        }
    }
}