using CefSharp;
using CefSharp.Wpf;
using Playnite.Common;
using Playnite.SDK;
using Playnite.Settings;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Playnite
{
    public class CefTools
    {
        private static ILogger logger = LogManager.GetLogger();
        private static bool traceLogsEnabled;
        private static bool initializationAttempted;
        public static bool IsInitialized { get; private set; }

        private const uint SEM_FAILCRITICALERRORS = 0x0001;
        private const uint SEM_NOGPFAULTERRORBOX = 0x0002;

        [DllImport("kernel32.dll")]
        private static extern uint SetErrorMode(uint uMode);

        public static void SetTraceLogsEnabled(bool enabled)
        {
            traceLogsEnabled = enabled;
        }

        /// <summary>
        /// Starts CEF on first use, so the browser processes only exist when a web view is actually needed.
        /// Initialization and shutdown both happen on the main thread.
        /// </summary>
        public static void EnsureInitialized()
        {
            if (IsInitialized)
            {
                return;
            }

            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher != null && !dispatcher.CheckAccess())
            {
                dispatcher.Invoke(EnsureInitialized);
                return;
            }

            if (!initializationAttempted)
            {
                initializationAttempted = true;
                ConfigureCef();
            }

            if (!IsInitialized)
            {
                throw new InvalidOperationException(ResourceProvider.GetString("LOCCefSharpInitError"));
            }
        }

        private static void ConfigureCef()
        {
            // Native faults in CEF processes (e.g. "Breakpoint" assertions) otherwise show a modal
            // Windows error box that must be dismissed with OK. CEF child processes inherit this mode.
            SetErrorMode(SetErrorMode(0) | SEM_FAILCRITICALERRORS | SEM_NOGPFAULTERRORBOX);

            FileSystem.CreateDirectory(PlaynitePaths.BrowserCachePath);
            var settings = new CefSettings();
            settings.WindowlessRenderingEnabled = true;

            if (settings.CefCommandLineArgs.ContainsKey("disable-gpu"))
            {
                settings.CefCommandLineArgs.Remove("disable-gpu");
            }

            if (settings.CefCommandLineArgs.ContainsKey("disable-gpu-compositing"))
            {
                settings.CefCommandLineArgs.Remove("disable-gpu-compositing");
            }

            settings.CefCommandLineArgs.Add("disable-gpu", "1");
            settings.CefCommandLineArgs.Add("disable-gpu-compositing", "1");

            // This is needed since Chromium 138 and up automatically de-elevates elevated instances.
            // This however breaks webviews in case Playnite is started as admin.
            // This in unsafe, but we already warn users to not run Playnite as admin with explicit dialog on startup...
            settings.CefCommandLineArgs.Add("do-not-de-elevate");

            settings.CachePath = PlaynitePaths.BrowserCachePath;
            settings.PersistSessionCookies = true;
            settings.LogFile = Path.Combine(PlaynitePaths.ConfigRootPath, "cef.log");
            settings.LogSeverity =  traceLogsEnabled ? LogSeverity.Verbose : LogSeverity.Info;
            settings.BrowserSubprocessPath = PlaynitePaths.BrowserProcessExecutablePath;

            IsInitialized = Cef.Initialize(settings, performDependencyCheck: false);
            if (!IsInitialized)
                logger.Error($"CEF failed to initialize: {Cef.GetExitCode()}");
        }

        public static void Shutdown()
        {
            Cef.Shutdown();
            IsInitialized = false;
        }
    }
}
