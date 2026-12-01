// Copyright (c) 2024 - 2025 AccelByte Inc. All Rights Reserved.
// This is licensed software from AccelByte Inc, for limitations
// and restrictions contact your company contract manager.

using AccelByte.Core;
using AccelByte.Models;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Threading.Tasks;
using UnityEngine.Networking;

namespace AccelByte.Utils
{
    public static class Networking
    {
        public abstract class PingOptionalParameters : OptionalParametersBase
        {
            public uint InTimeOutInMs = 10 * 1000;
            public uint MaxRetry = 6;
        }

        public class UdpPingOptionalParameters : PingOptionalParameters
        {
            
        }

        public class HttpPingOptionalParameters : PingOptionalParameters
        {
            
        }
        
        /// <summary>
        /// Generate test server address by region name
        /// </summary>
        /// <param name="region"></param>
        public static string GetTestServerUrlByRegion(string region)
        {
            string retval = $"https://ec2.{region}.amazonaws.com/ping";
            return retval;
        }
        
        /// <summary>
        /// Ping a specific url with UDP client. This feature isn't supported on Web Platform.
        /// </summary>
        /// <param name="url">Url to ping</param>
        /// <param name="port">Assign the port number to ping</param>
        /// <param name="optionalParameters">Ping optional parameters</param>
        public static AccelByteResult<int, Error> UdpPing(string url, uint port, UdpPingOptionalParameters optionalParameters = null)
        {
            AccelByteResult<int, Error> pingResult = new AccelByteResult<int, Error>();
#if !UNITY_WEBGL || UNITY_EDITOR
            if (optionalParameters == null)
            {
                optionalParameters = new UdpPingOptionalParameters();
            }
            UdpPingImp(url, (int) port, pingResult, optionalParameters.InTimeOutInMs, optionalParameters.MaxRetry, optionalParameters.Logger);
#else
            pingResult.Reject(new Error(ErrorCode.ErrorFromException, message: "UDP ping isn't supported on Web Platform"));
#endif
            return pingResult;
        }
        
        /// <summary>
        /// Ping a specific url with Http Webrequest.
        /// </summary>
        /// <param name="url">Url to ping</param>
        /// <param name="optionalParameters">Ping optional parameters</param>
        public static AccelByteResult<int, Error> HttpPing(string url, HttpPingOptionalParameters optionalParameters = null)
        {
            AccelByteResult<int, Error> pingResult = new AccelByteResult<int, Error>();
            if (optionalParameters == null)
            {
                optionalParameters = new HttpPingOptionalParameters();
            }
            HttpPingImp(url, pingResult, optionalParameters.InTimeOutInMs, optionalParameters.MaxRetry, optionalParameters.Logger);
            return pingResult;
        }

        private static async System.Threading.Tasks.Task HttpPingImp(string url, AccelByteResult<int, Error> pingResult, uint timeOutInMs, uint maxRetry, IDebugger debugger)
        {
            string completeUrl = url;
            
            double? latencyResult = null;
            int tryCount = 0;
            var stopwatch = new Stopwatch();
            string lastErrorMessage = null;

            do
            {
                tryCount++;
                stopwatch.Reset();
                using (UnityWebRequest webRequest = UnityWebRequest.Get(completeUrl))
                {
                    try
                    {
                        debugger?.LogVerbose($"Ping {tryCount} to {completeUrl}");
                        
                        webRequest.timeout = (int)(timeOutInMs / 1000);
                        var asyncOp = webRequest.SendWebRequest();

                        stopwatch.Start();
                        while (!asyncOp.isDone)
                        {
                            await Task.Yield();
                        }

                        stopwatch.Stop();

                        if (asyncOp.webRequest.result != UnityWebRequest.Result.ConnectionError)
                        {
                            latencyResult = stopwatch.Elapsed.TotalMilliseconds;
                            debugger?.LogVerbose($"Ping {tryCount} Success, took {stopwatch.ElapsedMilliseconds} ms");
                        }
                        else
                        {
                            debugger?.LogVerbose($"Ping {tryCount} Failed. Reason: {asyncOp.webRequest.error}");
                            lastErrorMessage = asyncOp.webRequest.error;
                        }
                    }
                    catch (System.Exception ex)
                    {
                        lastErrorMessage = ex.Message;
                        debugger?.LogVerbose($"Ping {tryCount} error: {lastErrorMessage}");
                    }
                }
            } while (latencyResult == null && tryCount < maxRetry);

            if (latencyResult != null)
            {
                pingResult.Resolve((int) System.Math.Round(latencyResult.Value));
            }
            else
            {
                string errorMessage =
                    $"Encountered issue on calculating latency to \"{url}\". {lastErrorMessage}";
                pingResult.Reject(new Error(ErrorCode.InternalServerError, errorMessage));
            }
        }
        
        private struct UdpPingOutcome
        {
            public int? LatencyMs;
            public string ErrorMessage;
        }

        private static async Task UdpPingImp(string url, int targetPort, AccelByteResult<int, Error> pingResult, uint timeOutInMs, uint maxRetry, IDebugger debugger)
        {
            // Socket setup, the DNS lookup inside Connect and the wait for the reply run on a thread-pool thread,
            // so they cost the game no frame time and a slow frame cannot inflate the latency. Awaiting returns to
            // the caller's context, so logs and result callbacks still run on the main thread.
            var logMessages = new List<string>();
            UdpPingOutcome outcome;
            try
            {
                outcome = await Task.Run(() => UdpPingOffMainThread(url, targetPort, timeOutInMs, maxRetry, logMessages));
            }
            catch (System.Exception ex)
            {
                outcome = new UdpPingOutcome() { ErrorMessage = ex.Message };
            }

            foreach (string message in logMessages)
            {
                debugger?.LogVerbose(message);
            }

            if (outcome.LatencyMs != null)
            {
                pingResult.Resolve(outcome.LatencyMs.Value);
            }
            else
            {
                string errorMessage =
                    $"Encountered issue on calculating latency to \"{url}:{targetPort}\". {outcome.ErrorMessage}";
                pingResult.Reject(new Error(ErrorCode.InternalServerError, errorMessage));
            }
        }

        private static async Task<UdpPingOutcome> UdpPingOffMainThread(string url, int targetPort, uint timeOutInMs, uint maxRetry, List<string> logMessages)
        {
            const int minPort = 0, maxPort = 10000;
            var outcome = new UdpPingOutcome();
            int tryCount = 0;
            var randomizer = new System.Random();
            int selectedPort = targetPort;
            byte[] sendBytes = System.Text.Encoding.ASCII.GetBytes("PING");

            do
            {
                tryCount++;
                try
                {
                    using (var udpClient = new UdpClient(selectedPort))
                    {
                        try
                        {
                            logMessages.Add($"Ping {tryCount} from port {selectedPort} to {url}:{targetPort}");

                            udpClient.Connect(url, targetPort);

                            var stopwatch = Stopwatch.StartNew();
                            Task<byte[]> exchangeTask = SendPingAndReceiveReply(udpClient, sendBytes);
                            using (var timeoutCts = new System.Threading.CancellationTokenSource())
                            {
                                Task firstDone = await Task.WhenAny(exchangeTask, Task.Delay((int) timeOutInMs, timeoutCts.Token)).ConfigureAwait(false);
                                stopwatch.Stop();
                                timeoutCts.Cancel();

                                byte[] receivedPacket = null;
                                if (firstDone == exchangeTask)
                                {
                                    receivedPacket = await exchangeTask.ConfigureAwait(false);
                                }
                                else
                                {
                                    // Timed out: leaving the using block closes the client and ends the exchange.
                                    // Observe a late send failure so it is not left unobserved.
                                    _ = exchangeTask.ContinueWith(task => task.Exception, TaskContinuationOptions.OnlyOnFaulted);
                                }
                                if (receivedPacket != null)
                                {
                                    outcome.LatencyMs = ToLatencyMs(stopwatch.Elapsed);
                                    logMessages.Add($"Ping {tryCount} receiving response {System.Text.Encoding.ASCII.GetString(receivedPacket)}");
                                }
                                else
                                {
                                    logMessages.Add($"Ping {tryCount} receiving no response");
                                    outcome.ErrorMessage = "Receiving no response";
                                }
                            }
                        }
                        catch (System.Exception udpException)
                        {
                            outcome.ErrorMessage = udpException.Message;
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    outcome.ErrorMessage = $"Unable to utilize port {selectedPort}\nError Message: {ex.Message}";
                    selectedPort = randomizer.Next(minPort, maxPort);
                }
            } while (outcome.LatencyMs == null && tryCount < maxRetry);

            return outcome;
        }

        private static async Task<byte[]> SendPingAndReceiveReply(UdpClient udpClient, byte[] payload)
        {
            await udpClient.SendAsync(payload, payload.Length).ConfigureAwait(false);
            try
            {
                UdpReceiveResult reply = await udpClient.ReceiveAsync().ConfigureAwait(false);
                return reply.Buffer;
            }
            catch (System.Exception)
            {
                // The timeout closed the client, or the host answered ICMP port unreachable: no reply either way.
                return null;
            }
        }

        // TotalMilliseconds, not Milliseconds: the latter is only the 0-999 component and wraps after one second.
        internal static int ToLatencyMs(System.TimeSpan elapsed)
        {
            return (int) System.Math.Round(elapsed.TotalMilliseconds);
        }
    }
}