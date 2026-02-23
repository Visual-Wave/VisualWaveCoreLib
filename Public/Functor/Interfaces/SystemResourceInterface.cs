using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public static class SystemResourceInterface
    {
        #region ExtractSystemresourceFiles
        private enum SystemResourceFileType
        {
            None,

            GlobalVariable,
            ReservedIdentifier,
        }


        private static string SystemResourceFilePath = string.Empty;
        private static int ProcessingLineIndex = 0;


        public static void ExtractSystemresourceFiles(in string searchBasePath)
        {
            List<string> systemResourceFiles = FileExtractor.FindFileList(searchBasePath, ".vwsmr");
            if(systemResourceFiles.Count != 1)
            {
                throw VWParseExceptionHelper.PostFileSearchError(searchBasePath, ".vwsmr");
            }

            SystemResourceFilePath = systemResourceFiles[0];

            SystemResourceFileType curResourceType = SystemResourceFileType.None;
            string[] fileContent = File.ReadAllText(SystemResourceFilePath).Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int index = 0; index < fileContent.Length; index++)
            {
                ProcessingLineIndex = index + 1;

                string trimedLine = fileContent[index].Trim();
                if (string.IsNullOrEmpty(trimedLine) || (trimedLine.Length >= 2 && trimedLine.Substring(0, 2) == "//"))
                {
                    continue;
                }

                switch (trimedLine)
                {
                    case "#GlobalVariable":
                        curResourceType = SystemResourceFileType.GlobalVariable;
                        break;

                    case "#Language":
                    case "#ReservedIdentifier":
                        curResourceType = SystemResourceFileType.ReservedIdentifier;
                        break;

                    default:
                        switch (curResourceType)
                        {
                            case SystemResourceFileType.GlobalVariable:
                                var globalVariableDesc = HandleGlobalVariableDesc(trimedLine);
                                if (globalVariableDesc.HasValue)
                                {
                                    SystemResourceBuffer.Instance.AddGlobalVariable(globalVariableDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, SystemResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case SystemResourceFileType.ReservedIdentifier:
                                var reservedIdentifierDesc = HandleReservedIdentifierDesc(trimedLine);
                                if (reservedIdentifierDesc.HasValue)
                                {
                                    SystemResourceBuffer.Instance.AddReservedIdentifier(reservedIdentifierDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, SystemResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            default:
                                throw VWParseExceptionHelper.PostLineParseError(trimedLine, SystemResourceFilePath, ProcessingLineIndex);
                        }
                        break;
                }
            }

            SystemResourceFilePath = string.Empty;
            ProcessingLineIndex = 0;
        }

        private static GlobalVariableDesc? HandleGlobalVariableDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(' ');

            string identifier = parts[0];

            GlobalVariableDesc.GlobalVariableType type = GlobalVariableDesc.GlobalVariableType.Integer;
            object initialValue = null;
            switch (parts[1])
            {
                case "!Type_Int":
                    type = GlobalVariableDesc.GlobalVariableType.Integer;
                    initialValue = int.Parse(parts[2].Replace("\"", ""));
                    break;

                case "!Type_RealNumber":
                    type = GlobalVariableDesc.GlobalVariableType.RealNumber;
                    initialValue = double.Parse(parts[2].Replace("\"", ""));
                    break;

                case "!Type_String":
                    type = GlobalVariableDesc.GlobalVariableType.String;
                    initialValue = parts[2].Replace("\"", "");
                    break;

                case "!Type_Bool":
                    type = GlobalVariableDesc.GlobalVariableType.Boolean;
                    initialValue = bool.Parse(parts[2].Replace("\"", ""));
                    break;

                default:
                    throw VWParseExceptionHelper.PostLineParseError(handleTarget, SystemResourceFilePath, ProcessingLineIndex);
            }

            return new GlobalVariableDesc()
            {
                Type = type,
                Identifier = identifier,
                InitialValue = initialValue,
            };
        }
        private static ReservedIdentifierDesc? HandleReservedIdentifierDesc(in string handleTarget)
        {
            ReservedIdentifierDesc.ReservedIdentifierType type = ReservedIdentifierDesc.ReservedIdentifierType.CustomReservedIdentifier;
            if(handleTarget.Length >= 2 && handleTarget.Substring(0, 2) == "LA")
            {
                type = ReservedIdentifierDesc.ReservedIdentifierType.Language;
            }

            return new ReservedIdentifierDesc()
            {
                Type = ReservedIdentifierDesc.ReservedIdentifierType.Language,
                Identifier = handleTarget
            };
        }
        #endregion
    }
}