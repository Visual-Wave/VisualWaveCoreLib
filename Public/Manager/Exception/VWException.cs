using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public class VWParseException : Exception
    {
        public VWParseException()
        {
        }
        public VWParseException(string message) : base(message)
        {
        }
        public VWParseException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }

    public static class VWParseExceptionHelper
    {
        public static VWParseException PostFileSearchError(in string searchBasePath, in string fileExtention)
        {
            return new VWParseException($"Error : No {fileExtention} file found in {searchBasePath}");
        }
        public static VWParseException PostLineParseError(in string errorLineContent, in string filePath, in int lineNumber)
        {
            return new VWParseException($"Error : {errorLineContent}\n(File: {filePath}, Line: {lineNumber})");
        }
    }
}