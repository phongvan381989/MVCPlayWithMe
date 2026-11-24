using Lazop.Api;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace MVCPlayWithMe.General
{
    public class MyLogger
    {
        private static readonly log4net.ILog Logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Get logger.
        /// </summary>
        /// <returns>The instance.</returns>
        public static log4net.ILog GetInstance()
        {
            return Logger;
        }

        /// <summary>
        /// Ghi log request HTTP với phân tách rõ ràng Headers, Query Parameters, Body
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <param name="level"></param>
        public static void RestLog(RestClient client, RestRequest request, IRestResponse response, log4net.Core.Level level)
        {
            string mess = string.Empty;
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("========== HTTP REQUEST ==========");

            // URL
            if (client != null && request != null)
            {
                sb.Append("URL: ");
                sb.AppendLine(client.BuildUri(request).ToString());
            }

            if (request != null)
            {
                // Method
                sb.Append("Method: ");
                sb.AppendLine(request.Method.ToString());
                sb.AppendLine();

                // Group parameters by type
                var headers = request.Parameters.Where(p => p.Type == ParameterType.HttpHeader).ToList();
                var queryParams = request.Parameters.Where(p => p.Type == ParameterType.QueryString).ToList();
                var urlSegments = request.Parameters.Where(p => p.Type == ParameterType.UrlSegment).ToList();
                var bodyParams = request.Parameters.Where(p => p.Type == ParameterType.RequestBody).ToList();
                var getOrPostParams = request.Parameters.Where(p => p.Type == ParameterType.GetOrPost).ToList();
                var cookieParams = request.Parameters.Where(p => p.Type == ParameterType.Cookie).ToList();

                // Headers
                if (headers.Any())
                {
                    sb.AppendLine("=== Headers ===");
                    foreach (var param in headers)
                    {
                        sb.Append("  ");
                        sb.Append(param.Name);
                        sb.Append(": ");
                        sb.AppendLine(param.Value?.ToString() ?? "null");
                    }
                    sb.AppendLine();
                }

                // Query Parameters (from URL)
                if (queryParams.Any())
                {
                    sb.AppendLine("=== Query Parameters ===");
                    foreach (var param in queryParams)
                    {
                        sb.Append("  ");
                        sb.Append(param.Name);
                        sb.Append(": ");
                        sb.AppendLine(param.Value?.ToString() ?? "null");
                    }
                    sb.AppendLine();
                }

                // URL Segments
                if (urlSegments.Any())
                {
                    sb.AppendLine("=== URL Segments ===");
                    foreach (var param in urlSegments)
                    {
                        sb.Append("  {");
                        sb.Append(param.Name);
                        sb.Append("}: ");
                        sb.AppendLine(param.Value?.ToString() ?? "null");
                    }
                    sb.AppendLine();
                }

                // Request Body
                if (bodyParams.Any())
                {
                    sb.AppendLine("=== Request Body ===");
                    foreach (var param in bodyParams)
                    {
                        sb.AppendLine(param.Value?.ToString() ?? "null");
                    }
                    sb.AppendLine();
                }

                // Form Data (GetOrPost)
                if (getOrPostParams.Any())
                {
                    sb.AppendLine("=== Form Data ===");
                    foreach (var param in getOrPostParams)
                    {
                        sb.Append("  ");
                        sb.Append(param.Name);
                        sb.Append(": ");
                        sb.AppendLine(param.Value?.ToString() ?? "null");
                    }
                    sb.AppendLine();
                }

                // Cookies
                if (cookieParams.Any())
                {
                    sb.AppendLine("=== Cookies ===");
                    foreach (var param in cookieParams)
                    {
                        sb.Append("  ");
                        sb.Append(param.Name);
                        sb.Append(": ");
                        sb.AppendLine(param.Value?.ToString() ?? "null");
                    }
                    sb.AppendLine();
                }
            }

            // Response
            if (response != null)
            {
                sb.AppendLine("========== HTTP RESPONSE ==========");
                sb.Append("Status: ");
                sb.Append((int)response.StatusCode);
                sb.Append(" ");
                sb.AppendLine(response.StatusCode.ToString());
                sb.AppendLine();

                // Response Headers
                if (response.Headers != null && response.Headers.Any())
                {
                    sb.AppendLine("=== Response Headers ===");
                    foreach (var header in response.Headers)
                    {
                        sb.Append("  ");
                        sb.Append(header.Name);
                        sb.Append(": ");
                        sb.AppendLine(header.Value?.ToString() ?? "null");
                    }
                    sb.AppendLine();
                }

                // Response Body
                if (!string.IsNullOrEmpty(response.Content))
                {
                    sb.AppendLine("=== Response Body ===");
                    sb.AppendLine(response.Content);
                    sb.AppendLine();
                }

                // Errors
                if (response.ErrorException != null || !string.IsNullOrEmpty(response.ErrorMessage))
                {
                    sb.AppendLine("=== Errors ===");
                    if (response.ErrorException != null)
                    {
                        sb.Append("  ErrorException: ");
                        sb.AppendLine(response.ErrorException.ToString());
                    }
                    if (!string.IsNullOrEmpty(response.ErrorMessage))
                    {
                        sb.Append("  ErrorMessage: ");
                        sb.AppendLine(response.ErrorMessage);
                    }
                    sb.AppendLine();
                }
            }

            sb.AppendLine("========================================");

            mess = sb.ToString();

            if (level == log4net.Core.Level.Info)
                Logger.Info(mess);
            else if (level == log4net.Core.Level.Debug)
                Logger.Debug(mess);
            else if (level == log4net.Core.Level.Warn)
                Logger.Warn(mess);
            else if (level == log4net.Core.Level.Error)
                Logger.Error(mess);
            else if (level == log4net.Core.Level.Fatal)
                Logger.Fatal(mess);
        }

        public static void InfoRestLog(RestClient client, RestRequest request, IRestResponse response)
        {
            RestLog(client, request, response, log4net.Core.Level.Info);
        }

        public static void DebugRestLog(RestClient client, RestRequest request, IRestResponse response)
        {
            RestLog(client, request, response, log4net.Core.Level.Debug);
        }

        public static void WarnRestLog(RestClient client, RestRequest request, IRestResponse response)
        {
            RestLog(client, request, response, log4net.Core.Level.Warn);
        }

        public static void ErrorRestLog(RestClient client, RestRequest request, IRestResponse response)
        {
            RestLog(client, request, response, log4net.Core.Level.Error);
        }

        public static void FatalRestLog(RestClient client, RestRequest request, IRestResponse response)
        {
            RestLog(client, request, response, log4net.Core.Level.Fatal);
        }

        public static void LazadaRestLog(LazopRequest request, LazopResponse response)
        {
            Logger.Info(request.GetHttpMethod());
            Logger.Info(request.reqUrl);
            Logger.Info(request.GetApiParamsString());
            Logger.Info(response.IsError());
            Logger.Info(response.Body);
        }
    }
}