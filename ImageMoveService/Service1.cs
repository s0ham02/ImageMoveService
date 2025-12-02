using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Configuration;

namespace ImageMoveService
{
    public partial class Service1 : ServiceBase
    {
        private Timer _timer;

        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            int intervalMinutes = int.Parse(ConfigurationManager.AppSettings["RunIntervalMinutes"]);
            _timer = new Timer(intervalMinutes * 60 * 1000);
            _timer.Elapsed += ProcessImages;
            _timer.Start();

            ProcessImages(null, null);
        }

        protected override void OnStop()
        {
            _timer?.Stop();
        }

        private void ProcessImages(object sender, ElapsedEventArgs e)
        {
            string sourceRoot = ConfigurationManager.AppSettings["SourceRoot"];
            string destRoot = ConfigurationManager.AppSettings["DestinationRoot"];
            string[] lanes = ConfigurationManager.AppSettings["LaneNumbers"].Split(',');

            foreach (var lane in lanes)
            {
                string sourcePath = Path.Combine(sourceRoot, $"{lane}_LaneCamera");
                // string destPath = Path.Combine(destRoot, lane);  //s0ham_

                if (!Directory.Exists(sourcePath)) continue;

                string folderName = new DirectoryInfo(sourcePath).Name; // preserves 107_LaneCamera
                string destPath = Path.Combine(destRoot, folderName);



                Directory.CreateDirectory(destPath);

                foreach (var file in Directory.GetFiles(sourcePath))
                {
                    string destFile = Path.Combine(destPath, Path.GetFileName(file));
                    // File.Move(file, destFile);  //s0ham_

                    if (File.Exists(destFile))
                        File.Delete(destFile); // avoid overwrite crash

                    File.Move(file, destFile);


                }
            }
        }
        internal void RunOnceForTest()
        {
            ProcessImages(null, null);
        }


    }
}