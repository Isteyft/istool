using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json.Linq;
using SkySwordKill.NextModEditor.Mod;
using SkySwordKill.NextModEditor.Mod.Data;
using top.Isteyft.MCS.IsTools;

namespace top.Isteyft.MCS.IsTools.Data
{
    internal class StaticSkillSeidMetaData
    {
        public static StaticSkillSeidMetaData Inst
        {
            get { return _inst ?? (_inst = new StaticSkillSeidMetaData()); }
        }

        private static StaticSkillSeidMetaData _inst;
        private bool _isInit;
        private readonly Dictionary<int, ModSeidMeta> _modSeidMetas = new Dictionary<int, ModSeidMeta>();

        private StaticSkillSeidMetaData()
        {
            LoadFromJson();
        }

        public void Load()
        {
            if (_isInit) return;

            foreach (var meta in _modSeidMetas)
            {
                if (!ModEditorManager.I.StaticSkillSeidMetas.TryAdd(meta.Key, meta.Value))
                {
                    IsToolsMain.Warning($"StaticSkillSeid [{meta.Key}] 发生冲突，请检查 Mod 列表");
                }
            }

            _isInit = true;
        }

        private void LoadFromJson()
        {
            try
            {
                string jsonPath = Path.Combine(
                    Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
                    "Meta", "StaticSkillSeidMeta.json");

                if (!File.Exists(jsonPath))
                {
                    IsToolsMain.Error($"StaticSkillSeidMeta.json 文件未找到: {jsonPath}");
                    return;
                }

                var json = JObject.Parse(File.ReadAllText(jsonPath));

                foreach (var item in json)
                {
                    if (int.TryParse(item.Key, out int id))
                    {
                        var meta = item.Value.ToObject<ModSeidMeta>();
                        meta.Id = id;
                        _modSeidMetas[id] = meta;
                    }
                }
            }
            catch (Exception ex)
            {
                IsToolsMain.Error($"加载 StaticSkillSeidMeta.json 失败: {ex.Message}");
            }
        }

        public void AddSeidMeta(ModSeidMeta meta)
        {
            if (_modSeidMetas.ContainsKey(meta.Id))
            {
                IsToolsMain.Warning($"StaticSkillSeid [{meta.Id}] 已存在，将被覆盖");
            }
            _modSeidMetas[meta.Id] = meta;
        }
    }
}