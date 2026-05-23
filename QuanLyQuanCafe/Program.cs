using System;
using System.Windows.Forms;
using QuanLyQuanCafe.GUI; 

namespace QuanLyQuanCafe
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
           
          // https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new frmLogin());
        }
    }
}