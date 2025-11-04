
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.StatePattern
{
    public interface IState
    {
        void Enter();
        void Update();
        void Exit();
    }
}
