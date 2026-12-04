using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace WindowScatter
{
    public partial class App : Application
    {
        internal ApplicationServices Services { get; private set; } = null!;
        private Mutex? instanceMutex;
        private CancellationTokenSource? activationStop;
        private Task? activationListener;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            bool openSettings = SettingsActivation.IsRequested(e.Args);
            string endpoint;
            try
            {
                endpoint = SettingsActivation.EndpointName();
                if (!ClaimInstance(endpoint, openSettings))
                {
                    Shutdown();
                    return;
                }
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or OperationCanceledException)
            {
                Trace.TraceError($"Could not start or activate Amon View: {error}");
                if (openSettings)
                    MessageBox.Show("Amon View could not open Settings. If Amon View is running, try its notification area icon.",
                        "Amon View", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
                return;
            }

            try { Services = new ApplicationServices(JsonSettingsStore.ForCurrentUser()); }
            catch (Exception ex) when (JsonSettingsStore.IsPersistenceError(ex))
            {
                System.Diagnostics.Trace.TraceError($"Could not load or migrate settings: {ex}");
                MessageBox.Show($"Amon View could not load or migrate your settings. No existing settings were replaced.\n\n{ex.Message}",
                    "Amon View", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
                return;
            }
            var window = new MainWindow();
            MainWindow = window;
            window.Show();
            activationStop = new CancellationTokenSource();
            activationListener = SettingsActivation.ListenAsync(endpoint,
                token => Dispatcher.InvokeAsync(window.OpenSettings, DispatcherPriority.Background, token).Task,
                activationStop.Token);
            if (openSettings)
                Dispatcher.InvokeAsync(window.OpenSettings, DispatcherPriority.Background);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                activationStop?.Cancel();
                activationListener?.GetAwaiter().GetResult();
            }
            finally
            {
                activationStop?.Dispose();
                instanceMutex?.ReleaseMutex();
                instanceMutex?.Dispose();
                base.OnExit(e);
            }
        }

        private bool ClaimInstance(string endpoint, bool openSettings)
        {
            var mutex = new Mutex(false, endpoint, new NamedWaitHandleOptions());
            try
            {
                if (!TryAcquire(mutex))
                {
                    if (!openSettings) return false;
                    try
                    {
                        SettingsActivation.RequestAsync(endpoint).GetAwaiter().GetResult();
                        return false;
                    }
                    catch (Exception error) when (error is IOException or OperationCanceledException)
                    {
                        if (!TryAcquire(mutex)) throw;
                        Trace.TraceInformation($"Taking over Amon View startup after the previous instance exited: {error.Message}");
                    }
                }
                instanceMutex = mutex;
                return true;
            }
            finally
            {
                if (instanceMutex != mutex) mutex.Dispose();
            }
        }

        private static bool TryAcquire(Mutex mutex)
        {
            try { return mutex.WaitOne(0); }
            catch (AbandonedMutexException) { return true; }
        }
    }
}
