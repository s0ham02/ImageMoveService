using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace ImageMoveService
{
    internal static class Program
    {
        
        static void Main()
        {
            // ServiceBase[] ServicesToRun;
            // ServicesToRun = new ServiceBase[]
            //{
            //     new Service1()
            // };
            // ServiceBase.Run(ServicesToRun);


           #if DEBUG
            Service1 s = new Service1();
            s.RunOnceForTest();
           #endif








        }
    }
}
