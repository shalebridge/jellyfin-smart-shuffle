using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Session;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Jellyfin.Plugin.SmartShuffle.Services;

public sealed class SmartShufflePlaybackTrackingService(
    ISessionManager sessionManager,
    SmartShuffleService smartShuffleService,
    ILogger<SmartShufflePlaybackTrackingService> logger) : IHostedService
{
    private readonly ISessionManager _sessionManager = sessionManager;
    private readonly SmartShuffleService _smartShuffleService = smartShuffleService;
    private readonly ILogger<SmartShufflePlaybackTrackingService> _logger = logger;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _sessionManager.PlaybackStart += OnPlaybackStart;
        _logger.LogInformation("SmartShuffle playback tracking started.");
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _sessionManager.PlaybackStart -= OnPlaybackStart;
        _logger.LogInformation("SmartShuffle playback tracking stopped.");
        return Task.CompletedTask;
    }

    private void OnPlaybackStart(object? sender, PlaybackProgressEventArgs e)
    {
        try
        {
            if (e.Item is null || e.Session is null)
                                                  
             
                return;
             

            var itemId = e.Item.Id.ToString("N");
            var userId = e.Session.UserId.ToString("N");
                                                  
             
                       
             

            var rows = _smartShuffleService.MarkPlaybackStarted(userId, itemId);
            if (rows > 0)
            {
                _logger.LogDebug(
                    "SmartShuffle marked item {ItemId} as played for user {UserId}. Rows updated: {Rows}",
                    itemId,
                    userId,
                    rows);
            }
            else
            {
                _logger.LogTrace(
                    "SmartShuffle PlaybackStart for item {ItemId} did not match an active queued item.",
                    itemId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SmartShuffle failed while handling PlaybackStart.");
        }
    }
}