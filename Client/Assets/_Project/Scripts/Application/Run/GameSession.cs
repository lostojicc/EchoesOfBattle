using EchoesOfBattle.Client.Domain.Run;

namespace EchoesOfBattle.Client.Application.Run
{
    public sealed class GameSession
    {
        public RunState CurrentRun { get; private set; }

        public bool HasActiveRun
        {
            get { return CurrentRun != null; }
        }

        public void SetCurrentRun(RunState runState)
        {
            CurrentRun = runState;
        }

        public void ClearCurrentRun()
        {
            CurrentRun = null;
        }
    }
}
