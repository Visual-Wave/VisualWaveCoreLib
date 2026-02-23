using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public static class ScenarioResourceInterface
    {
        #region ExtractScenatioResourceFiles
        private enum ScenarioResourceFileType
        {
            None,

            BG,
            CH,
            LineBG,
            BranchBG,

            BGM,
            SFX,

            PPEFBG,
            PPEFITEM,

            CGEF,
            CAMERAEF,
            CUSTOMEF,

            PRESET
        }


        private static string ScenarioResourceFilePath = string.Empty;
        private static int ProcessingLineIndex = 0;

        #region Support Extiontions
        private static string[] SupportImageFileExtentions = new string[] { ".astc", ".dds", ".ktx", ".pvr", ".bmp", ".exr", ".gif", ".hdr", ".iff", ".jpeg", ".jpg", ".pct", ".pic", ".pict", ".png", ".psd", ".tga", ".tif", ".tiff", ".svg" };
        private static string[] SupportAudioFileExtentions = new string[] { ".aif", ".aiff", ".flac", ".it", ".mod", ".mp3", ".ogg", ".s3m", ".wav", ".xm", ".asf", ".avi", ".dv", ".m4v", ".mov", ".mp4", ".mpg", ".mpeg", ".ogv", ".vp8", ".webm", ".wmv" };
        private static string[] SupportPrefabFileExtentions = new string[] { ".prefab" };
        #endregion


        public static void ExtractScenatioResourceFiles(in string searchBasePath)
        {
            List<string> systemResourceFiles = FileExtractor.FindFileList(searchBasePath, ".vwsor");
            if (systemResourceFiles.Count != 1)
            {
                throw VWParseExceptionHelper.PostFileSearchError(searchBasePath, ".vwsor");
            }

            ScenarioResourceFilePath = systemResourceFiles[0];

            ScenarioResourceFileType curResourceType = ScenarioResourceFileType.None;
            string[] fileContent = File.ReadAllText(ScenarioResourceFilePath).Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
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
                    case "#BG":
                        curResourceType = ScenarioResourceFileType.BG;
                        break;

                    case "#CH":
                        curResourceType = ScenarioResourceFileType.CH;
                        break;

                    case "#LineBG":
                        curResourceType = ScenarioResourceFileType.LineBG;
                        break;

                    case "#BranchBG":
                        curResourceType = ScenarioResourceFileType.BranchBG;
                        break;

                    case "#BGM":
                        curResourceType = ScenarioResourceFileType.BGM;
                        break;

                    case "#SFX":
                        curResourceType = ScenarioResourceFileType.SFX;
                        break;

                    case "#PPEFBG":
                        curResourceType = ScenarioResourceFileType.PPEFBG;
                        break;

                    case "#PPEFITEM":
                        curResourceType = ScenarioResourceFileType.PPEFITEM;
                        break;

                    case "#CGEF":
                        curResourceType = ScenarioResourceFileType.CGEF;
                        break;

                    case "#CAMERAEF":
                        curResourceType = ScenarioResourceFileType.CAMERAEF;
                        break;

                    case "#CUSTOMEF":
                        curResourceType = ScenarioResourceFileType.CUSTOMEF;
                        break;

                    case "#PRESET":
                        curResourceType = ScenarioResourceFileType.PRESET;
                        break;

                    default:
                        switch (curResourceType)
                        {
                            case ScenarioResourceFileType.BG:
                                var backgroundResourceDesc = HandleBackgroundResourceDesc(trimedLine);
                                if (backgroundResourceDesc.HasValue)
                                {
                                    ScenarioResourceBuffer.Instance.AddBackgroundResource(backgroundResourceDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.CH:
                                var characterResourceDesc = HandleCharacterResourceDesc(trimedLine);
                                if (characterResourceDesc.HasValue)
                                {
                                    ScenarioResourceBuffer.Instance.AddCharacterResource(characterResourceDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.LineBG:
                                var lineBackgroundResourceDesc = HandleLineBackgroundResourceDesc(trimedLine);
                                if (lineBackgroundResourceDesc.HasValue)
                                {
                                    ScenarioResourceBuffer.Instance.AddLineBackgroundResource(lineBackgroundResourceDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.BranchBG:
                                var branchBackgroundResourceDesc = HandleBranchBackgroundResourceDesc(trimedLine);
                                if (branchBackgroundResourceDesc.HasValue)
                                {
                                    ScenarioResourceBuffer.Instance.AddBranchBackgroundResource(branchBackgroundResourceDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.BGM:
                                var bgmResourceDesc = HandleBGMResourceDesc(trimedLine);
                                if (bgmResourceDesc.HasValue)
                                {
                                    ScenarioResourceBuffer.Instance.AddBGMResource(bgmResourceDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.SFX:
                                var sFXResourceDesc = HandleSFXResourceDesc(trimedLine);
                                if (sFXResourceDesc.HasValue)
                                {
                                    ScenarioResourceBuffer.Instance.AddSFXResource(sFXResourceDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.PPEFBG:
                                var propBackgroundEffectResourceDesc = HandlePropBackgroundEffectResourceDesc(trimedLine);
                                if (propBackgroundEffectResourceDesc.HasValue)
                                {
                                    ScenarioResourceBuffer.Instance.AddPropBackgroundEffectResource(propBackgroundEffectResourceDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.PPEFITEM:
                                var propItemEffectResourceDesc = HandlePropItemEffectResourceDesc(trimedLine);
                                if (propItemEffectResourceDesc.HasValue)
                                {
                                    ScenarioResourceBuffer.Instance.AddPropItemEffectResource(propItemEffectResourceDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.CGEF:
                                var cgEffectResourceDesc = HandleCGEffectResourceDesc(trimedLine);
                                if (cgEffectResourceDesc.HasValue)
                                {
                                    ScenarioResourceBuffer.Instance.AddCGEffectResource(cgEffectResourceDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.CAMERAEF:
                                var cameraEffectResourceDesc = HandleCameraEffectResourceDesc(trimedLine);
                                if (cameraEffectResourceDesc.HasValue)
                                {
                                    ScenarioResourceBuffer.Instance.AddCameraEffectResource(cameraEffectResourceDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.CUSTOMEF:
                                var customEffectResourceDesc = HandleCustomEffectResourceDesc(trimedLine);
                                if (customEffectResourceDesc.HasValue)
                                {
                                    ScenarioResourceBuffer.Instance.AddCustomEffectResource(customEffectResourceDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.PRESET:
                                var presetPointResourceDesc = HandlePresetPointResourceDesc(trimedLine);
                                if (presetPointResourceDesc.HasValue)
                                {
                                    ScenarioResourceBuffer.Instance.AddPresetPointResource(presetPointResourceDesc.Value);
                                }
                                else
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            default:
                                throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                        }
                        break;
                }
            }

            ScenarioResourceFilePath = string.Empty;
            ProcessingLineIndex = 0;
        }

        private static BackgroundResourceDesc? HandleBackgroundResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(' ');

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportImageFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new BackgroundResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }
        private static CharacterResourceDesc? HandleCharacterResourceDesc(in string handleTarget)
        {
            // TODO - Need to implement
            throw new System.NotImplementedException();
        }
        private static LineBackgroundResourceDesc? HandleLineBackgroundResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(' ');

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportPrefabFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new LineBackgroundResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }
        private static BranchBackgroundResourceDesc? HandleBranchBackgroundResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(' ');

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportPrefabFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new BranchBackgroundResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }

        private static BGMResourceDesc? HandleBGMResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(' ');

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportAudioFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new BGMResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }
        private static SFXResourceDesc? HandleSFXResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(' ');

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportAudioFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new SFXResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }

        private static PropBackgroundEffectResourceDesc? HandlePropBackgroundEffectResourceDesc(in string handleTarget)
        {
            // TODO - Need to implement
            throw new System.NotImplementedException();
        }
        private static PropItemEffectResourceDesc? HandlePropItemEffectResourceDesc(in string handleTarget)
        {
            // TODO - Need to implement
            throw new System.NotImplementedException();
        }

        private static CGEffectResourceDesc? HandleCGEffectResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(' ');

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportPrefabFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new CGEffectResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }
        private static CameraEffectResourceDesc? HandleCameraEffectResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(' ');

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportPrefabFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new CameraEffectResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }
        private static CustomEffectResourceDesc? HandleCustomEffectResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(' ');

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportPrefabFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new CustomEffectResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }

        private static PresetPointResourceDesc? HandlePresetPointResourceDesc(in string handleTarget)
        {
            // TODO - Need to implement
            throw new System.NotImplementedException();
        }
        #endregion
    }
}