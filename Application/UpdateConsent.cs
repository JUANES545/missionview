namespace WindowScatter;

internal static class UpdateConsent
{
    internal static bool Confirm(string version, CancellationToken cancellation,
        Func<bool> resolveUnsavedChanges, Func<string, bool> askConfirmation, bool restart = false)
    {
        if (cancellation.IsCancellationRequested || !resolveUnsavedChanges() || cancellation.IsCancellationRequested)
            return false;
        string message = $"Install Amon View {version}?\n\n" +
            "The download's integrity and release origin were verified. Its publisher signature (Authenticode) was not verified. " +
            "Review any Windows publisher, SmartScreen or UAC warnings before continuing.\n\n" +
            "The release manifest does not specify a minimum Windows version. This app's build target does not guarantee update compatibility.\n\n" +
            "Amon View will close after Setup starts. Setup will guide you through installation.";
        if (restart)
            message += "\n\nIf Setup offers to reopen Amon View, it can do so after a successful install. " +
                "If it does not, reopen Amon View from Start after Setup finishes.";
        return askConfirmation(message) && !cancellation.IsCancellationRequested;
    }
}
