using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;

namespace Hidano.ImportSettings.Editor.Audio
{
    /// <summary>
    /// AudioImporter に「Preload Audio Data」を有効化する設定を適用する。
    /// </summary>
    /// <remarks>
    /// Preload Audio Data が有効な AudioClip は、初回再生時ではなく
    /// シーン読み込み時（Play モード開始時・ビルドしたアプリの起動時）にまとめて読み込まれる。
    /// Unity 2022.2 以降、この設定はプラットフォームごとの <see cref="AudioImporterSampleSettings"/> に移動したため、
    /// 既定設定に加えて、プラットフォーム別の上書き設定（Override for ...）にも適用する。
    /// </remarks>
    internal static class AudioPreloadSettings
    {
        /// <summary>
        /// サンプル設定の上書きを持ち得るプラットフォームの一覧。
        /// Unknown と Obsolete な列挙値（別名を含む）は除外する。
        /// </summary>
        static readonly BuildTargetGroup[] PlatformGroups = typeof(BuildTargetGroup)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => !field.IsDefined(typeof(ObsoleteAttribute), false))
            .Select(field => (BuildTargetGroup)field.GetValue(null))
            .Where(group => group != BuildTargetGroup.Unknown)
            .Distinct()
            .ToArray();

        /// <summary>
        /// 既定設定と、存在するすべてのプラットフォーム別上書き設定で Preload Audio Data を有効にする。
        /// </summary>
        /// <param name="importer">対象の AudioImporter。</param>
        /// <returns>設定を変更した場合は true。すでに有効だった場合は false。</returns>
        public static bool Apply(AudioImporter importer)
        {
            if (importer == null) throw new ArgumentNullException(nameof(importer));

            var changed = false;

            var defaultSettings = importer.defaultSampleSettings;
            if (!defaultSettings.preloadAudioData)
            {
                defaultSettings.preloadAudioData = true;
                importer.defaultSampleSettings = defaultSettings;
                changed = true;
            }

            foreach (var group in GetOverriddenPlatforms(importer))
            {
                var overrideSettings = importer.GetOverrideSampleSettings(group);
                if (overrideSettings.preloadAudioData) continue;

                overrideSettings.preloadAudioData = true;
                importer.SetOverrideSampleSettings(group, overrideSettings);
                changed = true;
            }

            return changed;
        }

        /// <summary>
        /// 指定の AudioImporter でサンプル設定が上書きされているプラットフォームを列挙する。
        /// </summary>
        static IEnumerable<BuildTargetGroup> GetOverriddenPlatforms(AudioImporter importer)
        {
            return PlatformGroups.Where(importer.ContainsSampleSettingsOverride);
        }
    }
}
