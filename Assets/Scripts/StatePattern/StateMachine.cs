using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.StatePattern
{
    public class StateMachine
    {
        public IState CurrentState;
        public StateMachine(IState startState)
        {
            if (startState == null) throw new InvalidOperationException("Startstate cannot be null");
            CurrentState = startState;
            CurrentState.Enter();
        }
        public void Update()
        {
            CurrentState.Update();
        }
        public void MoveToState(IState nextState)
        {
            if (nextState == null) return;
            CurrentState.Exit();
            CurrentState = nextState;
            CurrentState.Enter();
        }

    }
}
