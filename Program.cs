using System;
using RepairEstimate.Views;

namespace RepairEstimate;

internal static class Program
{
    [STAThread]
    public static void Main()
    {
        var app = new App();
        app.InitializeComponent();
        app.Run();
    }
}
