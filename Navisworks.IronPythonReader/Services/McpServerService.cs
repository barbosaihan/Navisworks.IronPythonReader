using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Navisworks.IronPythonReader.Services
{
    public class McpServerService
    {
        private HttpListener _listener;
        private readonly IPythonService _pythonService;
        private bool _isRunning = false;
        private const string BaseUrl = "http://localhost:5000/";

        public McpServerService(IPythonService pythonService)
        {
            _pythonService = pythonService;
        }

        public void Start()
        {
            if (_isRunning) return;

            _listener = new HttpListener();
            _listener.Prefixes.Add(BaseUrl);
            _listener.Start();
            _isRunning = true;

            Task.Run(() => ListenLoop());
        }

        public void Stop()
        {
            _isRunning = false;
            _listener?.Stop();
        }

        private async Task ListenLoop()
        {
            while (_isRunning)
            {
                try
                {
                    var context = await _listener.GetContextAsync();
                    ProcessRequest(context);
                }
                catch (HttpListenerException)
                {
                    // Listener stopped
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Server error: {ex.Message}");
                }
            }
        }

        private async void ProcessRequest(HttpListenerContext context)
        {
            try
            {
                var request = context.Request;
                var response = context.Response;

                // CORS
                response.AddHeader("Access-Control-Allow-Origin", "*");
                response.AddHeader("Access-Control-Allow-Methods", "POST, GET, OPTIONS");
                response.AddHeader("Access-Control-Allow-Headers", "Content-Type");

                if (request.HttpMethod == "OPTIONS")
                {
                    response.Close();
                    return;
                }

                if (request.Url.AbsolutePath == "/mcp" && request.HttpMethod == "POST")
                {
                    using (var reader = new StreamReader(request.InputStream, request.ContentEncoding))
                    {
                        string body = await reader.ReadToEndAsync();
                        var jsonRpc = JsonConvert.DeserializeObject<JObject>(body);
                        var result = HandleJsonRpc(jsonRpc);
                        
                        byte[] buffer = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(result));
                        response.ContentLength64 = buffer.Length;
                        response.OutputStream.Write(buffer, 0, buffer.Length);
                    }
                }
                else
                {
                    response.StatusCode = 404;
                }

                response.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Request error: {ex.Message}");
            }
        }

        private object HandleJsonRpc(JObject request)
        {
            string method = request["method"]?.ToString();
            var id = request["id"];

            if (method == "tools/list")
            {
                return new
                {
                    jsonrpc = "2.0",
                    id = id,
                    result = new
                    {
                        tools = new[]
                        {
                            new
                            {
                                name = "execute_script",
                                description = "Executes an IronPython script in Navisworks. The script has access to the global variable '__navisworks__' which is the ActiveDocument.",
                                inputSchema = new
                                {
                                    type = "object",
                                    properties = new
                                    {
                                        script = new
                                        {
                                            type = "string",
                                            description = "The Python script code to execute."
                                        }
                                    },
                                    required = new[] { "script" }
                                }
                            }
                        }
                    }
                };
            }
            else if (method == "tools/call")
            {
                var paramsObj = request["params"] as JObject;
                string toolName = paramsObj?["name"]?.ToString();
                var args = paramsObj?["arguments"] as JObject;

                if (toolName == "execute_script")
                {
                    string script = args?["script"]?.ToString();
                    string output = _pythonService.ExecuteScript(script);

                    return new
                    {
                        jsonrpc = "2.0",
                        id = id,
                        result = new
                        {
                            content = new[]
                            {
                                new
                                {
                                    type = "text",
                                    text = output
                                }
                            }
                        }
                    };
                }
            }

            return new { jsonrpc = "2.0", id = id, error = new { code = -32601, message = "Method not found" } };
        }
    }
}
