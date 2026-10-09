namespace SourceGit.Commands
{
    public class Add : Command
    {
        public Add(string repo, string pathspecFromFile)
        {
            WorkingDirectory = repo;
            Context = repo;
            Args = $"add --force --pathspec-from-file={pathspecFromFile.Quoted()}";
        }
    }
}
