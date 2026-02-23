using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public struct GlobalVariableDesc
    {
        public enum GlobalVariableType
        {
            Integer,
            RealNumber,
            String,
            Boolean
        }


        public GlobalVariableType Type { get; internal set; }
        public string Identifier { get; internal set; }
        public object InitialValue { get; internal set; }
    }

    public struct ReservedIdentifierDesc
    {
        public enum ReservedIdentifierType
        {
            CustomReservedIdentifier,
            Language
        }


        public ReservedIdentifierType Type { get; internal set; }
        public string Identifier { get; internal set; }
    }
}