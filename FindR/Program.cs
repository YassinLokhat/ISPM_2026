using System;
using System.Windows.Forms;
using Upsilon.Common.Forms;

namespace Upsilon.Apps.Tools.FindR
{
   internal static class Program
   {
      /// <summary>
      ///  The main entry point for the application.
      /// </summary>
      [STAThread]
      private static void Main(string[] args)
      {
         // To customize application configuration such as set high DPI settings or default font,
         // see https://aka.ms/applicationconfiguration.
         ApplicationConfiguration.Initialize();

         YWindow mainForm = YWindow.FromControl(new MainControl(args));

         Application.Run(mainForm);
      }
   }
}