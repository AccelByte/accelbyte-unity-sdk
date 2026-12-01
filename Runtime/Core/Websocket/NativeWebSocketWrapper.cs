// Copyright (c) 2024 AccelByte Inc. All Rights Reserved.
// This is licensed software from AccelByte Inc, for limitations
// and restrictions contact your company contract manager.

using AccelByte.Core;
using AccelByte.Models;
using System.Collections.Generic;
using System;

namespace Core.Websocket
{
    internal class NativeWebSocketWrapper : IWebSocket
    {
        private NativeWebSocket.WebSocket webSocket;
        internal NativeWebSocket.WebSocket WebSocketOverride;

        public event OnOpenHandler OnOpen;
        public event OnMessageHandler OnMessage;
        public event OnErrorHandler OnError;
        public event OnCloseHandler OnClose;

        private ApiSharedMemory sharedMemory;

        ~NativeWebSocketWrapper()
        {
            OnOpen = null;
            OnMessage = null;
            OnError = null;
            OnClose = null;
        }

        public WsState ReadyState
        {
            get
            {
                if (webSocket == null)
                {
                    return WsState.Closed;
                }

                switch (webSocket.State)
                {
                    case NativeWebSocket.WebSocketState.Open: return WsState.Open;
                    case NativeWebSocket.WebSocketState.Closed: return WsState.Closed;
                    case NativeWebSocket.WebSocketState.Closing: return WsState.Closing;
                    case NativeWebSocket.WebSocketState.Connecting: return WsState.Connecting;
                    default: throw new WebSocketInvalidStateException("Unrecognized websocket ready state.");
                }
            }
        }

        public void SetProxy(string url, string username, string password)
        {
            throw new NotSupportedException("Proxy is not supported");
        }

        public void Connect(string url, string protocols, string sessionId, string entitlementToken = null, ResultCallback callback = null)
        {
            Dictionary<string, string> customHeader = new Dictionary<string, string>()
            {
                { "X-Ab-LobbySessionID", sessionId }
            };

            if (entitlementToken != null)
            {
                customHeader.Add("Entitlement", entitlementToken);
            }

            Connect(url, protocols, customHeader, entitlementToken, callback);
        }

        public void Connect(string url, string protocols, Dictionary<string, string> customHeaders, string entitlementToken = null, ResultCallback callback = null)
        {
            Connect(
                url
                , protocols
                , customHeaders
                , new WebsocketConnectOptionalParameters()
                {
                    Logger = sharedMemory?.Logger
                }
                , entitlementToken
                , callback);
        }

        public void Connect(string url, string protocols, Dictionary<string, string> customHeaders,
            WebsocketConnectOptionalParameters optionalParameters, string entitlementToken = null,
            ResultCallback callback = null)
        {
            var targetLogger = optionalParameters != null && optionalParameters.Logger != null ? optionalParameters.Logger : sharedMemory?.Logger;
            
            try
            {
                webSocket = string.IsNullOrEmpty(protocols) ? new NativeWebSocket.WebSocket(url, customHeaders) : new NativeWebSocket.WebSocket(url, protocols, customHeaders);

                if (WebSocketOverride != null)
                {
                    webSocket = WebSocketOverride;
                }

                webSocket.OnOpen += () =>
                {
                    OnOpen?.Invoke();
                };

                webSocket.OnMessage += data =>
                {
                    string dataStr = System.Text.Encoding.UTF8.GetString(data);
                    
                    sharedMemory?.ServiceTracker?.OnReceivingWebsocketNotification(dataStr, targetLogger);
                    OnMessage?.Invoke(dataStr);
                };

                webSocket.OnError += errorMessage =>
                {
                    OnError?.Invoke(errorMessage);
                };

                webSocket.OnClose += code =>
                {
                    OnClose?.Invoke((ushort)code);
                };

                AccelByteSDKMain.AddGameUpdateListener(dt =>
                {
#if !UNITY_WEBGL || UNITY_EDITOR
                    webSocket.DispatchMessageQueue();
#endif
                });
            }
            catch (Exception e)
            {
                const string errorMessage = "Websocket cannot be created";
                callback?.TryError(new Error(ErrorCode.InvalidResponse, $"{errorMessage} : {e.Message}"));
                throw new WebSocketUnexpectedException("Websocket cannot be created.", e);
            }

            switch (webSocket.State)
            {
                case NativeWebSocket.WebSocketState.Open:
                        targetLogger?.Log($"Websocket connection to {url} already opened");
                        callback?.TryOk();
                        return;
                case NativeWebSocket.WebSocketState.Connecting:
                        targetLogger?.LogVerbose($"Websocket connection to {url} is connecting");
                        callback?.TryOk();
                        break;
                case NativeWebSocket.WebSocketState.Closing:
                    {
                        const string errorMessage = "WebSocket is closing";
                        callback?.TryError(new Error(ErrorCode.InvalidResponse, $"{errorMessage}."));
                        throw new WebSocketInvalidStateException($"{errorMessage}.");
                    }
                case NativeWebSocket.WebSocketState.Closed:
                default:
                    {
                        const string errorMessage = "Websocket failed to connect";
                        NativeWebSocket.WebSocketOpenEventHandler onConnectSuccess = () =>
                        {
                            callback?.TryOk();
                        };

                        NativeWebSocket.WebSocketCloseEventHandler onConnectClosed = result =>
                        {
                            callback?.TryError(new Error(ErrorCode.InvalidResponse, $"{errorMessage}. close code: {result}"));
                        };

                        NativeWebSocket.WebSocketErrorEventHandler onConnectError = result =>
                        {
                            callback?.TryError(new Error(ErrorCode.InvalidResponse, $"{errorMessage}. error message: {result}"));
                        };

                        try
                        {
                            webSocket.OnOpen += onConnectSuccess;
                            webSocket.OnClose += onConnectClosed;
                            webSocket.OnError += onConnectError;

                            webSocket.Connect();
                        }
                        catch (Exception e)
                        {
                            webSocket.OnOpen -= onConnectSuccess;
                            webSocket.OnClose -= onConnectClosed;
                            webSocket.OnError -= onConnectError;

                            callback?.TryError(new Error(ErrorCode.InvalidResponse, $"{errorMessage} : {e.Message}"));
                            throw new WebSocketUnexpectedException($"{errorMessage}.", e);
                        }
                        webSocket.OnOpen -= onConnectSuccess;
                        webSocket.OnClose -= onConnectClosed;
                        webSocket.OnError -= onConnectError;
                        break;
                    }
            }
        }

        public void Send(string message)
        {
            // Check state
            if (webSocket.State != NativeWebSocket.WebSocketState.Open)
            {
                throw new WebSocketInvalidStateException("Websocket is not open.");
            }

            try
            {
                sharedMemory?.ServiceTracker?.OnSendingWebsocketRequest(message, sharedMemory?.Logger);
                webSocket.SendText(message).ContinueWith(LogSendFailure
                    , System.Threading.CancellationToken.None
                    , System.Threading.Tasks.TaskContinuationOptions.OnlyOnFaulted
                    , CallerContextScheduler());
            }
            catch (Exception e)
            {
                throw new WebSocketUnexpectedException("Unexpected websocket exception.", e);
            }
        }

        // The send runs in the background now, so a failure only shows up on the returned task. A send cut off by the
        // connection closing is expected and logged quietly; the close itself is reported through OnClose.
        private void LogSendFailure(System.Threading.Tasks.Task sendTask)
        {
            Exception cause = sendTask.Exception?.GetBaseException();
            if (IsCausedByClosing(cause))
            {
                sharedMemory?.Logger?.LogVerbose($"Websocket send dropped as the connection closed: {cause.Message}");
                return;
            }
            sharedMemory?.Logger?.LogWarning($"Websocket send failed: {cause?.Message}");
        }

        private static bool IsCausedByClosing(Exception cause)
        {
            return cause is OperationCanceledException
                || cause is ObjectDisposedException
                || (cause is System.Net.WebSockets.WebSocketException webSocketException
                    && webSocketException.WebSocketErrorCode == System.Net.WebSockets.WebSocketError.InvalidState);
        }

        private void LogCloseFailure(System.Threading.Tasks.Task closeTask)
        {
            sharedMemory?.Logger?.LogWarning($"Websocket close failed: {closeTask.Exception?.GetBaseException().Message}");
        }

        // Custom loggers may touch Unity APIs, so log on the caller's context when there is one.
        private static System.Threading.Tasks.TaskScheduler CallerContextScheduler()
        {
            return System.Threading.SynchronizationContext.Current != null
                ? System.Threading.Tasks.TaskScheduler.FromCurrentSynchronizationContext()
                : System.Threading.Tasks.TaskScheduler.Default;
        }

        public void Ping()
        {
            webSocket.SendText("");
        }

        public void Close(WsCloseCode code = WsCloseCode.Normal, string reason = null)
        {
            if (webSocket.State == NativeWebSocket.WebSocketState.Closing ||
                webSocket.State == NativeWebSocket.WebSocketState.Closed)
            {
                return;
            }

            try
            {
                // Close is async, so an exception from the socket's close only shows up on its task.
                webSocket.Close().ContinueWith(LogCloseFailure
                    , System.Threading.CancellationToken.None
                    , System.Threading.Tasks.TaskContinuationOptions.OnlyOnFaulted
                    , CallerContextScheduler());
            }
            catch (Exception e)
            {
                throw new WebSocketUnexpectedException("Failed to close the connection.", e);
            }
        }

        void IWebSocket.SetSharedMemory(ApiSharedMemory sharedMemory)
        {
            this.sharedMemory = sharedMemory;
        }
    }
}