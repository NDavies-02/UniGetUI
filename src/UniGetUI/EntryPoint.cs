using System.ComponentModel;
using System.Diagnostics;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.Windows.AppLifecycle;
using UniGetUI.Core.Data;
using UniGetUI.Core.Logging;

namespace UniGetUI
{
    public static class EntryPoint
    {
        private const string RestartParentProcessArgument = "--unigetui-restart-parent";

        [STAThread]
        private static void Main(string[] args)
        {
            // Having an async main method breaks WebView2
            try
            {
                if (args.Contains(CLIHandler.HELP))
                {
                    CLIHandler.Help();
                    Environment.Exit(0);
                }
                else if (args.Contains(CLIHandler.MIGRATE_WINGETUI_TO_UNIGETUI))
                {
                    int ret = CLIHandler.WingetUIToUniGetUIMigrator();
                    Environment.Exit(ret);
                }
                else if (
                    args.Contains(CLIHandler.UNINSTALL_UNIGETUI)
                    || args.Contains(CLIHandler.UNINSTALL_WINGETUI)
                )
                {
                    int ret = CLIHandler.UninstallUniGetUI();
                    Environment.Exit(ret);
                }
                else if (args.Contains(CLIHandler.IMPORT_SETTINGS))
                {
                    int ret = CLIHandler.ImportSettings();
                    Environment.Exit(ret);
                }
                else if (args.Contains(CLIHandler.EXPORT_SETTINGS))
                {
                    int ret = CLIHandler.ExportSettings();
                    Environment.Exit(ret);
                }
                else if (args.Contains(CLIHandler.ENABLE_SETTING))
                {
                    int ret = CLIHandler.EnableSetting();
                    Environment.Exit(ret);
                }
                else if (args.Contains(CLIHandler.DISABLE_SETTING))
                {
                    int ret = CLIHandler.DisableSetting();
                    Environment.Exit(ret);
                }
                else if (args.Contains(CLIHandler.SET_SETTING_VAL))
                {
                    int ret = CLIHandler.SetSettingsValue();
                    Environment.Exit(ret);
                }
                else if (args.Contains(CLIHandler.ENABLE_SECURE_SETTING))
                {
                    int ret = CLIHandler.EnableSecureSetting();
                    Environment.Exit(ret);
                }
                else if (args.Contains(CLIHandler.DISABLE_SECURE_SETTING))
                {
                    int ret = CLIHandler.DisableSecureSetting();
                    Environment.Exit(ret);
                }
                else if (args.Contains(CLIHandler.ENABLE_SECURE_SETTING_FOR_USER))
                {
                    int ret = CLIHandler.EnableSecureSettingForUser();
                    Environment.Exit(ret);
                }
                else if (args.Contains(CLIHandler.DISABLE_SECURE_SETTING_FOR_USER))
                {
                    int ret = CLIHandler.DisableSecureSettingForUser();
                    Environment.Exit(ret);
                }
                else
                {
                    string[] applicationArguments = RemoveRestartParentProcessArgument(
                        args,
                        out (int ProcessId, long StartTimeTicks)? parentProcess
                    );
                    if (parentProcess is { } parent)
                    {
                        WaitForRestartParentExit(parent);
                    }

                    CoreData.WasDaemon = CoreData.IsDaemon = applicationArguments.Contains(
                        CLIHandler.DAEMON
                    );
                    _ = AsyncMain();
                }
            }
            catch (Exception e)
            {
                CrashHandler.ReportFatalException(e);
            }
        }

        private static string[] RemoveRestartParentProcessArgument(
            string[] arguments,
            out (int ProcessId, long StartTimeTicks)? parentProcess
        )
        {
            List<string> applicationArguments = [];
            parentProcess = null;

            for (int i = 0; i < arguments.Length; i++)
            {
                if (arguments[i] != RestartParentProcessArgument)
                {
                    applicationArguments.Add(arguments[i]);
                    continue;
                }

                if (
                    parentProcess is not null
                    || i + 2 >= arguments.Length
                    || !int.TryParse(
                        arguments[i + 1],
                        System.Globalization.CultureInfo.InvariantCulture,
                        out int processId
                    )
                    || processId <= 0
                    || !long.TryParse(
                        arguments[i + 2],
                        System.Globalization.CultureInfo.InvariantCulture,
                        out long startTimeTicks
                    )
                    || startTimeTicks <= 0
                )
                {
                    throw new ArgumentException("Invalid elevated-restart handoff arguments.");
                }

                parentProcess = (processId, startTimeTicks);
                i += 2;
            }

            return applicationArguments.ToArray();
        }

        private static void WaitForRestartParentExit((int ProcessId, long StartTimeTicks) parent)
        {
            Process parentProcess;
            try
            {
                parentProcess = Process.GetProcessById(parent.ProcessId);
            }
            catch (ArgumentException)
            {
                return;
            }

            using (parentProcess)
            {
                if (parentProcess.StartTime.ToUniversalTime().Ticks != parent.StartTimeTicks)
                {
                    Logger.Warn(
                        "The process ID for the elevated-restart handoff has been reused; continuing without waiting."
                    );
                    return;
                }

                Logger.Info("Waiting for the unelevated instance to exit before starting elevated.");
                parentProcess.WaitForExit();
            }
        }

        public static IEnumerable<string> GetCommandLineArguments()
        {
            string[] arguments = Environment.GetCommandLineArgs();
            for (int i = 0; i < arguments.Length; i++)
            {
                if (arguments[i] == RestartParentProcessArgument)
                {
                    i += 2;
                    continue;
                }

                yield return arguments[i];
            }
        }

        public static bool RestartAsAdministrator()
        {
            try
            {
                string? executablePath = Environment.ProcessPath;
                if (string.IsNullOrWhiteSpace(executablePath))
                {
                    return false;
                }

                ProcessStartInfo startInfo = new() //Launch elevated process
                {
                    FileName = executablePath,
                    Verb = "runas",
                    UseShellExecute = true,
                    WorkingDirectory = AppContext.BaseDirectory,
                };

                foreach (string argument in Environment.GetCommandLineArgs().Skip(1))
                {
                    startInfo.ArgumentList.Add(argument);
                }

                using Process currentProcess = Process.GetCurrentProcess();
                startInfo.ArgumentList.Add(RestartParentProcessArgument);
                startInfo.ArgumentList.Add(
                    currentProcess.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)
                );
                startInfo.ArgumentList.Add(
                    currentProcess.StartTime.ToUniversalTime().Ticks.ToString(
                        System.Globalization.CultureInfo.InvariantCulture
                    )
                );

                Process.Start(startInfo);
                return true;
            }
            catch (Win32Exception)
            {
                // The user cancelled the UAC prompt.
                return false;
            }
            catch (Exception ex)
            {
                Logger.Error("Could not restart UniGetUI as administrator.");
                Logger.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// UniGetUI app main entry point
        /// </summary>
        private static async Task AsyncMain()
        {
            try
            {
                string textart = $"""
                     _____ _                  _   _   _           _       _
                    |  ___| |_   _  ___ _ __ | |_| | | |_ __   __| | __ _| |_ ___ _ __
                    | |_  | | | | |/ _ \ '_ \| __| | | | '_ \ / _` |/ _` | __/ _ \ '__|
                    |  _| | | |_| |  __/ | | | |_| |_| | |_) | (_| | (_| | ||  __/ |
                    |_|   |_|\__,_|\___|_| |_|\__|\___/| .__/ \__,_|\__,_|\__\___|_|
                                                       |_|

                    Welcome to FluentUpdater v{CoreData.VersionName}
                    """;

                Logger.ImportantInfo(textart);
                Logger.ImportantInfo("  ");
                Logger.ImportantInfo($"Build {CoreData.BuildNumber}");
                Logger.ImportantInfo($"Data directory {CoreData.UniGetUIDataDirectory}");
                Logger.ImportantInfo($"Encoding Code Page set to {CoreData.CODE_PAGE}");

                // WinRT single-instance fancy stuff
                WinRT.ComWrappersSupport.InitializeComWrappers();
                bool isRedirect = await DecideRedirection();

                // If this is the main instance, start the app
                if (!isRedirect)
                {
                    Application.Start(
                        (_) =>
                        {
                            DispatcherQueueSynchronizationContext context = new(
                                DispatcherQueue.GetForCurrentThread()
                            );
                            SynchronizationContext.SetSynchronizationContext(context);
                            var app = new MainApp();
                        }
                    );
                }
            }
            catch (Exception e)
            {
                CrashHandler.ReportFatalException(e);
            }
        }

        /// <summary>
        /// Default WinUI Redirector
        /// </summary>
        private static async Task<bool> DecideRedirection()
        {
            try
            {
                bool isRedirect = false;

                var keyInstance = AppInstance.FindOrRegisterForKey(CoreData.MainWindowIdentifier);
                if (keyInstance.IsCurrent)
                {
                    keyInstance.Activated += async (_, e) =>
                    {
                        if (Application.Current is MainApp baseInstance)
                        {
                            await baseInstance.ShowMainWindowFromRedirectAsync(e);
                        }
                    };
                }
                else
                {
                    isRedirect = true;
                    AppActivationArguments args = AppInstance.GetCurrent().GetActivatedEventArgs();
                    await keyInstance.RedirectActivationToAsync(args);
                }
                return isRedirect;
            }
            catch (Exception e)
            {
                Logger.Warn(e);
                return false;
            }
        }
    }
}
