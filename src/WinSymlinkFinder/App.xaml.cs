using System;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;

namespace WinSymlinkFinder;

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
public partial class App : Application
{
    [ModuleInitializer]
    internal static void InitializeWindowsAppRuntime()
    {
        string baseDir = AppContext.BaseDirectory;
        Environment.SetEnvironmentVariable("MICROSOFT_WINDOWSAPPRUNTIME_BASE_DIRECTORY", baseDir);

        // Si l'exécutable a été renommé (ex: WinSymlinkFinder_1.4.2.exe), MRT cherche <NomExe>.pri.
        try
        {
            string? processPath = Environment.ProcessPath;
            if (!string.IsNullOrEmpty(processPath))
            {
                string exeName = Path.GetFileNameWithoutExtension(processPath);
                if (!string.IsNullOrEmpty(exeName) &&
                    !exeName.Equals("WinSymlinkFinder", StringComparison.OrdinalIgnoreCase))
                {
                    string sourcePri = Path.Combine(baseDir, "WinSymlinkFinder.pri");
                    string targetPri = Path.Combine(baseDir, $"{exeName}.pri");
                    if (File.Exists(sourcePri) && !File.Exists(targetPri))
                    {
                        File.Copy(sourcePri, targetPri, overwrite: false);
                    }
                }
            }
        }
        catch
        {
            // Ignorer si le dossier n'est pas accessible en écriture
        }
    }
    private Window? _window;

    public static Window? MainWindowInstance { get; private set; }

    public static IntPtr MainWindowHandle => MainWindowInstance != null
        ? WinRT.Interop.WindowNative.GetWindowHandle(MainWindowInstance)
        : IntPtr.Zero;

    /// <summary>
    /// Initializes the singleton application object.
    /// </summary>
    public App()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Invoked when the application is launched.
    /// </summary>
    /// <param name="args">Details about the launch request and process.</param>
    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        var window = new MainWindow();
        _window = window;
        MainWindowInstance = window;
        window.Activate();
    }
}
