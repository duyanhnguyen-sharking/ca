using System.Collections.Generic;
using LoginRegisterWinform;
using OfficeOpenXml;



namespace LoginRegisterWinform
{
    internal static class Program
    {
        
        [STAThread]
        static void Main()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmChaoMung());

        }
        public static List<TaiKhoan> DanhSachTaiKhoan = new List<TaiKhoan>();

    }
}