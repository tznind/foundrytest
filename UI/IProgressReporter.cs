namespace FoundryTui
{
    public interface IProgressReporter
    {

        /// <summary>
        /// Report progress towards a goal as a percentage 0 to 1
        /// </summary>
        /// <param name="action"></param>
        /// <param name="progress"></param>
        public void ReportProgress(string action, double progress);
        void ReportStarted(string v);
        void ReportFinished();

        void Output(string text);
    }
}