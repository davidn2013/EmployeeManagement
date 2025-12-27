using Neurotec.Licensing;
using System;
using System.Threading;
using System.Windows.Forms;

namespace EmployeeManagement
{
    static class Program
    {
        public const int Port = 5000;
        public const string Address = "/local";

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {            
            NLicenseManager.TrialMode = Utils.GetTrialModeFlag();

            Console.WriteLine("Trial mode: " + NLicenseManager.TrialMode);

            const string Components = "Biometrics.FaceExtraction,Biometrics.FaceMatching,Biometrics.FaceDetection,Biometrics.FaceSegmentsDetection";
            try
            {
                foreach (string component in Components.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    NLicense.ObtainComponents(Address, Port, component);
                }

                Application.ThreadException += HandleApplicationThreadException;

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new EmployeeManagement());
            }
            catch (Exception ex)
            {
                Utils.ShowException(ex);
            }
        }

        static void HandleApplicationThreadException(object sender, ThreadExceptionEventArgs e)
        {
            string message = e.Exception.Message;
            if (e.Exception.InnerException != null)
            {
                message += Environment.NewLine + string.Format("[{0}]", e.Exception.InnerException.Message);
            }

            MessageBox.Show(message, "Exception!", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
