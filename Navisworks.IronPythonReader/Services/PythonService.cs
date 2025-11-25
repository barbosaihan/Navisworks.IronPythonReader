using Autodesk.Navisworks.Api;
using IronPython.Hosting;
using Microsoft.Scripting.Hosting;
using Navisworks.IronPythonReader.Services;
using System;

namespace RNM.Navisworks.Balio.Services
{
    internal class PythonService : IPythonService
    {
        private readonly IDialogService dialogService;

        public PythonService()
        {
            dialogService = new DialogService();
        }

        public void ExecuteCode()
        {
            string path = dialogService.SelectPythonFile();

            if (path == null)
            {
                throw new ArgumentNullException("path");
            }

            ScriptEngine engine = Python.CreateEngine();
            ScriptIO output = engine.Runtime.IO;
            ScriptSource source = engine.CreateScriptSourceFromFile(path);


            ScriptScope scope = engine.CreateScope();
            scope.SetVariable("__navisworks__", Application.ActiveDocument);
            try
            {
                source.Execute(scope);
            }
            catch (Exception ex)
            {
                ExceptionOperations exceptionOperation = engine.GetService<ExceptionOperations>();
                dialogService.ShowErrorDialog("Reader", exceptionOperation.FormatException(ex));
            }
        }

        public string ExecuteScript(string script)
        {
            try
            {
                ScriptEngine engine = Python.CreateEngine();
                
                // Create a memory stream to capture output
                using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(ms))
                {
                    engine.Runtime.IO.SetOutput(ms, writer);

                    ScriptSource source = engine.CreateScriptSourceFromString(script);
                    ScriptScope scope = engine.CreateScope();
                    scope.SetVariable("__navisworks__", Application.ActiveDocument);

                    source.Execute(scope);

                    writer.Flush();
                    ms.Position = 0;
                    using (System.IO.StreamReader reader = new System.IO.StreamReader(ms))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }
            catch (Exception ex)
            {
                // Return the error as the output so the MCP knows it failed
                return $"Error: {ex.Message}";
            }
        }
    }
}
