using Soenneker.Telnyx.Messaging.Abstract;
using Microsoft.Extensions.Logging;
using Soenneker.Extensions.Task;
using Soenneker.Extensions.ValueTask;
using Soenneker.Telnyx.ClientUtil.Abstract;
using Soenneker.Telnyx.OpenApiClient;
using Soenneker.Telnyx.OpenApiClient.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Telnyx.Messaging;

/// <inheritdoc cref="ITelnyxMessagingUtil" />
public sealed class TelnyxMessagingUtil : ITelnyxMessagingUtil
{



    private static readonly Action<ILogger, string?, string?, Exception?> _logSend =
        LoggerMessage.Define<string?, string?>(LogLevel.Information, default, "Sending message from {From} to {To}");
    private static readonly Action<ILogger, string?, string?, Exception?> _logSent =
        LoggerMessage.Define<string?, string?>(LogLevel.Information, default, "Successfully sent message from {From} to {To}");
    private static readonly Action<ILogger, string?, string?, Exception?> _logSendFailed =
        LoggerMessage.Define<string?, string?>(LogLevel.Error, default, "Error sending message from {From} to {To}");
    private static readonly Action<ILogger, string?, string?, Exception?> _logSendMms =
        LoggerMessage.Define<string?, string?>(LogLevel.Information, default, "Sending MMS message from {From} to {To}");
    private static readonly Action<ILogger, string?, string?, Exception?> _logSentMms =
        LoggerMessage.Define<string?, string?>(LogLevel.Information, default, "Successfully sent MMS message from {From} to {To}");
    private static readonly Action<ILogger, string?, string?, Exception?> _logMmsFailed =
        LoggerMessage.Define<string?, string?>(LogLevel.Error, default, "Error sending MMS message from {From} to {To}");
    private static readonly Action<ILogger, string?, Exception?> _logGet =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Getting message {MessageId}");
    private static readonly Action<ILogger, string?, Exception?> _logReceived =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Successfully retrieved message {MessageId}");
    private static readonly Action<ILogger, string?, Exception?> _logGetFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error getting message {MessageId}");

    private readonly ITelnyxClientUtil _telnyxClientUtil;
    private readonly ILogger<TelnyxMessagingUtil> _logger;

    public TelnyxMessagingUtil(ITelnyxClientUtil telnyxClientUtil, ILogger<TelnyxMessagingUtil> logger)
    {
        _telnyxClientUtil = telnyxClientUtil;
        _logger = logger;
    }

    public async ValueTask<MessagingOutboundMessagePayload?> Send(string from, string to, string text, string messagingProfileId, string? webhookUrl = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logSend(_logger, from, to, null);

            TelnyxOpenApiClient client = await _telnyxClientUtil.Get(cancellationToken).NoSync();

            var request = new CreateMessageRequest
            {
                From = from,
                To = to,
                Text = text,
                MessagingProfileId = messagingProfileId,
                WebhookUrl = webhookUrl
            };

            SendMessage200Response? response = await client.Messages.PostAsync(request, cancellationToken: cancellationToken).NoSync();

            _logSent(_logger, from, to, null);
            return response?.Data;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logSendFailed(_logger, from, to, exception);
            return null;
        }
    }

    public async ValueTask<MessagingOutboundMessagePayload?> SendMms(string from, string to, string text, List<string> mediaUrls, string messagingProfileId,
        string? webhookUrl = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logSendMms(_logger, from, to, null);

            TelnyxOpenApiClient client = await _telnyxClientUtil.Get(cancellationToken).NoSync();

            var request = new CreateMessageRequest
            {
                From = from,
                To = to,
                Text = text,
                MediaUrls = mediaUrls,
                MessagingProfileId = messagingProfileId,
                WebhookUrl = webhookUrl
            };

            SendMessage200Response? response = await client.Messages.PostAsync(request, cancellationToken: cancellationToken).NoSync();

            _logSentMms(_logger, from, to, null);
            return response?.Data;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logMmsFailed(_logger, from, to, exception);
            return null;
        }
    }

    public async ValueTask<GetMessage200Response?> Get(string messageId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logGet(_logger, messageId, null);

            TelnyxOpenApiClient client = await _telnyxClientUtil.Get(cancellationToken).NoSync();

            GetMessage200Response? response = await client.Messages[Guid.Parse(messageId)].GetAsync(cancellationToken: cancellationToken).NoSync();

            _logReceived(_logger, messageId, null);
            return response;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logGetFailed(_logger, messageId, exception);
            return null;
        }
    }
}
