namespace SourceGit.Commands
{
    public class Archive : Command
    {
        public Archive(string repo, string revision, string saveTo)
        {
            WorkingDirectory = repo;
            Context = repo;
            Args = $"archive --format=zip --output={saveTo.Quoted()} {revision}";
        }
    }
}
