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
    internal class BuffSeidMetaData
    {
        public static BuffSeidMetaData Inst
        {
            get { return _inst ?? (_inst = new BuffSeidMetaData()); }
        }

        private static BuffSeidMetaData _inst;
        private bool _isInit;
        private readonly Dictionary<int, ModSeidMeta> _modSeidMetas = new Dictionary<int, ModSeidMeta>();

        private BuffSeidMetaData()
        {
            LoadFromJson();
        }

        public void Load()
        {
            if (_isInit) return;

            foreach (var meta in _modSeidMetas)
            {
                if (!ModEditorManager.I.BuffSeidMetas.TryAdd(meta.Key, meta.Value))
                {
                    IsToolsMain.Warning($"BuffSeid [{meta.Key}] 发生冲突，请检查 Mod 列表");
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
                    "Meta", "BuffSeidMeta.json");

                if (!File.Exists(jsonPath))
                {
                    IsToolsMain.Error($"BuffSeidMeta.json 文件未找到: {jsonPath}");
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
                IsToolsMain.Error($"加载 BuffSeidMeta.json 失败: {ex.Message}");
            }
        }

        public void AddSeidMeta(ModSeidMeta meta)
        {
            if (_modSeidMetas.ContainsKey(meta.Id))
            {
                IsToolsMain.Warning($"BuffSeid [{meta.Id}] 已存在，将被覆盖");
            }
            _modSeidMetas[meta.Id] = meta;
        }
    }
}