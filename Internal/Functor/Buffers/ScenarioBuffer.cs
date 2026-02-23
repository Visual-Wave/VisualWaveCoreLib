using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CommonUtilLib.ThreadSafe;


namespace VisualWaveCoreLib
{
    public struct SceneID
    {
        public string RouteName { get; private set; }
        public int ID { get; private set; }
    }

    internal sealed class ScenarioBuffer : SingleTon<ScenarioBuffer>
    {


        private Dictionary<SceneID, ScenarioScene> m_sceneTable = new Dictionary<SceneID, ScenarioScene>();


        public ScenarioBuffer()
        {

        }

        protected override void Dispose(bool bisDisposing)
        {
            if(bisDisposing)
            {

            }
        }
    }
}