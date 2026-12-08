using Jellyfin.Plugin.SmartShuffle.Helpers;
using Jellyfin.Plugin.SmartShuffle.Model;

namespace Jellyfin.Plugin.SmartShuffle.Services;

public static class SmartShuffleWebTransformCallbacks
{
    public static string IndexHtml(PatchRequestPayload payload)
    {
        var contents = payload.Contents ?? string.Empty;

        if (string.IsNullOrEmpty(contents))
        {
            return contents;
        }

        if (contents.Contains(SmartShuffleJavaScriptHelper.StartComment, System.StringComparison.Ordinal)
            || !contents.Contains("</body>", System.StringComparison.Ordinal))
        {
            return contents;
        }

        var injectionBlock = SmartShuffleJavaScriptHelper.BuildInjectionBlock();
        return contents.Replace("</body>", $"{injectionBlock}</body>", System.StringComparison.Ordinal);
    }

    public static string MainBundle(PatchRequestPayload payload)
    {
        var contents = payload.Contents ?? string.Empty;

        if (string.IsNullOrEmpty(contents))
        {
            return contents;
        }

        const string marker = "window.PlaybackManager=this.playbackManager";

        if (contents.Contains(marker))
        {
            return contents;
        }

        const string searchText = "this.playbackManager=e,";
        const string replacementText =
            "this.playbackManager=e,window.PlaybackManager=this.playbackManager,";

        if (!contents.Contains(searchText))
        {
            return contents;
        }

        return contents.Replace(searchText, replacementText);
    }
}