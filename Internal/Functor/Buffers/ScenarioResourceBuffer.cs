using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CommonUtilLib.ThreadSafe;


namespace VisualWaveCoreLib
{
    /// <summary>
    /// *.vwsor에서 지정하는 NN에 해당하는 ID
    /// </summary>
    using ScenarioResourceID = UInt64;


    internal sealed class ScenarioResourceBuffer : SingleTon<ScenarioResourceBuffer>
    {
        private Dictionary<ScenarioResourceID, BackgroundResourceDesc> m_backgroundRescTable = new Dictionary<ScenarioResourceID, BackgroundResourceDesc>();

        private Dictionary<ScenarioResourceID, CharacterResourceDesc> m_characterRescTable = new Dictionary<ScenarioResourceID, CharacterResourceDesc>();

        private Dictionary<ScenarioResourceID, LineBackgroundResourceDesc> m_lineBackgroundRescTable = new Dictionary<ScenarioResourceID, LineBackgroundResourceDesc>();
        private Dictionary<ScenarioResourceID, BranchBackgroundResourceDesc> m_branchBackgroundRescTable = new Dictionary<ScenarioResourceID, BranchBackgroundResourceDesc>();

        private Dictionary<ScenarioResourceID, BGMResourceDesc> m_bgmRescTable = new Dictionary<ScenarioResourceID, BGMResourceDesc>();

        private Dictionary<ScenarioResourceID, SFXResourceDesc> m_sfxRescTable = new Dictionary<ScenarioResourceID, SFXResourceDesc>();

        private Dictionary<ScenarioResourceID, PropBackgroundEffectResourceDesc> m_propBackgroundEffectRescTable = new Dictionary<ScenarioResourceID, PropBackgroundEffectResourceDesc>();
        private Dictionary<ScenarioResourceID, PropItemEffectResourceDesc> m_propItemEffectRescTable = new Dictionary<ScenarioResourceID, PropItemEffectResourceDesc>();
        private Dictionary<ScenarioResourceID, CGEffectResourceDesc> m_cgEffectRescTable = new Dictionary<ScenarioResourceID, CGEffectResourceDesc>();
        private Dictionary<ScenarioResourceID, CameraEffectResourceDesc> m_cameraEffectRescTable = new Dictionary<ScenarioResourceID, CameraEffectResourceDesc>();
        private Dictionary<ScenarioResourceID, CustomEffectResourceDesc> m_customEffectRescTable = new Dictionary<ScenarioResourceID, CustomEffectResourceDesc>();

        private Dictionary<ScenarioResourceID, PresetPointResourceDesc> m_presetPointRescTable = new Dictionary<ScenarioResourceID, PresetPointResourceDesc>();


        public ScenarioResourceBuffer()
        {

        }

        internal void AddBackgroundResource(BackgroundResourceDesc desc)
        {
            m_backgroundRescTable.Add(desc.ID, desc);
        }
        internal void AddCharacterResource(CharacterResourceDesc desc)
        {
            m_characterRescTable.Add(desc.ID, desc);
        }
        internal void AddLineBackgroundResource(LineBackgroundResourceDesc desc)
        {
            m_lineBackgroundRescTable.Add(desc.ID, desc);
        }
        internal void AddBranchBackgroundResource(BranchBackgroundResourceDesc desc)
        {
            m_branchBackgroundRescTable.Add(desc.ID, desc);
        }
        internal void AddBGMResource(BGMResourceDesc desc)
        {
            m_bgmRescTable.Add(desc.ID, desc);
        }
        internal void AddSFXResource(SFXResourceDesc desc)
        {
            m_sfxRescTable.Add(desc.ID, desc);
        }
        internal void AddPropBackgroundEffectResource(PropBackgroundEffectResourceDesc desc)
        {
            m_propBackgroundEffectRescTable.Add(desc.ID, desc);
        }
        internal void AddPropItemEffectResource(PropItemEffectResourceDesc desc)
        {
            m_propItemEffectRescTable.Add(desc.ID, desc);
        }
        internal void AddCGEffectResource(CGEffectResourceDesc desc)
        {
            m_cgEffectRescTable.Add(desc.ID, desc);
        }
        internal void AddCameraEffectResource(CameraEffectResourceDesc desc)
        {
            m_cameraEffectRescTable.Add(desc.ID, desc);
        }
        internal void AddCustomEffectResource(CustomEffectResourceDesc desc)
        {
            m_customEffectRescTable.Add(desc.ID, desc);
        }
        internal void AddPresetPointResource(PresetPointResourceDesc desc)
        {
            m_presetPointRescTable.Add(desc.ID, desc);
        }

        protected override void Dispose(bool bisDisposing)
        {
            if(bisDisposing)
            {

            }
        }
    }
}