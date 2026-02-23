using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CommonUtilLib.ThreadSafe;


namespace VisualWaveCoreLib
{
    /// <summary>
    /// *.vwsmr에 존재하지는 않지만, 시스템에서 사용하는 리소스에 대한 ID(Identifier에 대한 Hash Code)
    /// </summary>
    using SystemResourceID = UInt64;


    internal sealed class SystemResourceBuffer : SingleTon<SystemResourceBuffer>
    {
        private Dictionary<SystemResourceID, GlobalVariableDesc> m_globalVariableTable = new Dictionary<SystemResourceID, GlobalVariableDesc>();
        private Dictionary<SystemResourceID, ReservedIdentifierDesc> m_reservedIdentifierTable = new Dictionary<SystemResourceID, ReservedIdentifierDesc>();


        public SystemResourceBuffer()
        {

        }

        public GlobalVariableDesc GetGlobalVariableDesc(in string identifier)
        {
            SystemResourceID id = (SystemResourceID)identifier.GetHashCode();
            if (m_globalVariableTable.TryGetValue(id, out var desc))
            {
                return desc;
            }
            throw new KeyNotFoundException($"Global Variable with identifier '{identifier}' not found.");
        }
        public ReservedIdentifierDesc GetReservedIdentifierDesc(in string identifier)
        {
            SystemResourceID id = (SystemResourceID)identifier.GetHashCode();
            if (m_reservedIdentifierTable.TryGetValue(id, out var desc))
            {
                return desc;
            }
            throw new KeyNotFoundException($"Reserved Identifier with identifier '{identifier}' not found.");
        }

        internal void AddGlobalVariable(GlobalVariableDesc desc)
        {
            var id = (SystemResourceID)desc.Identifier.GetHashCode();
            m_globalVariableTable.Add(id, desc);
        }
        internal void AddReservedIdentifier(ReservedIdentifierDesc desc)
        {
            var id = (SystemResourceID)desc.Identifier.GetHashCode();
            m_reservedIdentifierTable.Add(id, desc);
        }

        protected override void Dispose(bool bisDisposing)
        {
            if(bisDisposing)
            {

            }
        }
    }
}