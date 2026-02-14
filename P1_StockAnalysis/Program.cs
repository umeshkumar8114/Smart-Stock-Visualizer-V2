using System;              // Provides [STAThread] attribute and base system types
using System.Collections.Generic; // (Not directly used, but often included for general app support)
using System.Linq;         // LINQ namespace (can be removed if unused)
using System.Threading.Tasks; // Task-based async (can be removed if unused)
using System.Windows.Forms; // WinForms components, needed to run the UI

namespace P2_StockAnalysis // Namespace for the Project 2 Stock Analysis application
{
    /// <summary>
    /// Entry point class for the Stock Analysis Windows Forms application.
    /// </summary>
    internal static class Program // Static class containing the Main method
    {
        /// <summary>
        /// The main entry point for the application.
        /// Sets up visual styles and starts the main form.
        /// </summary>
        [STAThread] // Required attribute for Windows Forms single-threaded apartment model
        static void Main() // Application entry method
        {
            Application.EnableVisualStyles(); // Enable visual styles for controls (modern look)
            Application.SetCompatibleTextRenderingDefault(false); // Use GDI+ text rendering for compatibility
            Application.Run(new Form1()); // Create and run the main form of the application
        }
    }
}