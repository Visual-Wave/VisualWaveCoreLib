using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    #region Background Resource
    public struct BackgroundResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion

    #region Character Resource
    public struct CharacterResourceDesc
    {
        // TODO - Need to implement
        public UInt64 ID { get; internal set; }
    }
    #endregion

    #region Line Background Resource
    public struct LineBackgroundResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion

    #region Branch Background Resource
    public struct BranchBackgroundResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion

    #region BGM Resource
    public struct BGMResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion

    #region SFX Resource
    public struct SFXResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion

    #region Effect Resource
    public struct PropBackgroundEffectResourceDesc
    {
        // TODO - Need to implement
        public UInt64 ID { get; internal set; }
    }
    public struct PropItemEffectResourceDesc
    {
        // TODO - Need to implement
        public UInt64 ID { get; internal set; }
    }

    public struct CGEffectResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    public struct CameraEffectResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    public struct CustomEffectResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion

    #region Preset Point Resource
    public struct PresetPointResourceDesc
    {
        // TODO - Need to implement
        public UInt64 ID { get; internal set; }
    }
    #endregion
}