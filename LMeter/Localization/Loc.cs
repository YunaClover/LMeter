using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;

namespace LMeter.Localization
{
    /// <summary>
    /// 汉化入口。
    ///
    /// 所有中文文案集中在 <c>Localization/zh-CN.json</c> 这一个文件里（英文原文 -> 中文）。
    /// 源码中保持与上游一致的英文原文，调用 <see cref="Tr(string)"/> 取值；
    /// 这样上游更新时，代码结构可以和上游保持一致，汉化只需维护 JSON 词典。
    ///
    /// 词典 key 一般就是英文原文（如 <c>"Lock"</c>）。
    /// 仅当同一个英文原文在不同界面需要不同译法时，才使用带作用域的 key
    /// （如 <c>"General.Size"</c> 与 <c>"Fonts.Size"</c>）。
    /// 未命中词典时原样返回英文原文。
    /// </summary>
    public static class Loc
    {
        private const string FallbackResourceSuffix = "zh-CN.json";

        private static readonly Dictionary<string, string> Translations = LoadTranslations();

        /// <summary>取翻译。key 未命中时返回 key 本身。</summary>
        public static string Tr(string key)
        {
            return Translations.TryGetValue(key, out string? value) ? value : key;
        }

        /// <summary>取翻译并格式化（用于含占位符的文案，如 <c>Tr("Edit {0}", name)</c>）。</summary>
        public static string Tr(string key, params object?[] args)
        {
            string text = Translations.TryGetValue(key, out string? value) ? value : key;
            return args.Length == 0 ? text : string.Format(CultureInfo.InvariantCulture, text, args);
        }

        private static Dictionary<string, string> LoadTranslations()
        {
            Assembly assembly = typeof(Loc).Assembly;

            string? resourceName = assembly
                .GetManifestResourceNames()
                .FirstOrDefault(x => x.EndsWith(FallbackResourceSuffix, StringComparison.OrdinalIgnoreCase));

            if (resourceName is null)
            {
                return new Dictionary<string, string>();
            }

            using Stream? stream = assembly.GetManifestResourceStream(resourceName);
            if (stream is null)
            {
                return new Dictionary<string, string>();
            }

            using StreamReader reader = new(stream);
            return JsonConvert.DeserializeObject<Dictionary<string, string>>(reader.ReadToEnd())
                ?? new Dictionary<string, string>();
        }
    }
}
