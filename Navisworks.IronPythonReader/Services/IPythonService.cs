namespace Navisworks.IronPythonReader.Services
{
    public interface IPythonService
    {
        void ExecuteCode();
        string ExecuteScript(string script);
    }
}
