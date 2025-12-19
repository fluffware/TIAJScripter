using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace TIAJScripter
{
    static class Program
    {

        static Program()
        {
            AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
        }
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ScriptSelect());
        }

        private const string OpennessFolder = @"C:\Program Files\Siemens\Automation\Portal V21\PublicAPI\V21\net48";

        private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
        {
            Console.WriteLine("Resolving: " + args.Name);
            AssemblyName requestedAssemblyName = new AssemblyName(args.Name);

            string filePath = Path.Combine(OpennessFolder, string.Concat(requestedAssemblyName.Name, ".dll"));

            // Only respond to requests for TIA Portal Openness; must ignore missing files
            if (!requestedAssemblyName.Name.StartsWith("Siemens.Engineering.") || !File.Exists(filePath))
                return null;

            Assembly loadedAssembly = Assembly.LoadFrom(filePath);

            // Check if details like version match the requested assembly
            if (requestedAssemblyName.FullName != loadedAssembly.GetName().FullName)
                throw new FileNotFoundException("TIA Portal Openness version does not match", filePath);

            return loadedAssembly;
        }
    }
}
