using System;
using System.Data.Entity;
using System.Windows.Forms;

namespace Project_Hospital
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Set EF initializer - this will create DB if it doesn't exist
            Database.SetInitializer(new CreateDatabaseIfNotExists<HospitalContext>());

            // Trigger the DB initialization
            using (var context = new HospitalContext())
            {
                context.Database.Initialize(force: false); // force: true forces re-initialization
            }

            // Then run your form
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
