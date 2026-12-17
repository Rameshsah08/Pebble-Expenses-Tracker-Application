// ============================================================================
// Program.cs
// iOS: program entry point.
// ============================================================================

using UIKit;

namespace expenses_tracker;

public class Program
{
    // Entry point of the iPhone app.
    static void Main(string[] args)
    {
        UIApplication.Main(args, null, typeof(AppDelegate));
    }
}
