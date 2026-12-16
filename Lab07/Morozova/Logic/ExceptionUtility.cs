using System;
using System.Diagnostics;
using System.IO;
using System.Web;
using System.Web.Hosting;
namespace Morozova.Logic
{
    public static class ExceptionUtility
    {
        private static readonly object Sync = new object();
        public static void LogException(Exception error, string source)
        {
            if (error == null) return;
            try
            {
                string path=HostingEnvironment.MapPath("~/App_Data/ErrorLog.txt");
                lock (Sync)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.AppendAllText(path, DateTime.UtcNow.ToString("o")+" UTC | "+source+Environment.NewLine+error+Environment.NewLine+Environment.NewLine);
                }
            }
            catch (IOException ex) { Trace.TraceError(ex.Message); }
            catch (UnauthorizedAccessException ex) { Trace.TraceError(ex.Message); }
        }
    }
}