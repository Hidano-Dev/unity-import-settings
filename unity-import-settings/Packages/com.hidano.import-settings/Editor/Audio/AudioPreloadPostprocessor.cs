using UnityEditor;

namespace Hidano.ImportSettings.Editor.Audio
{
    /// <summary>
    /// AudioClip のインポート時に「Preload Audio Data」を強制的に有効化する。
    /// </summary>
    /// <remarks>
    /// インポート前（OnPreprocessAudio）に設定を書き換えるため、
    /// Inspector で無効にしても再インポート時に有効へ戻る。
    /// 対象は Assets/ 以下のアセットのみ（読み取り専用のパッケージ内アセットは対象外）。
    /// </remarks>
    internal sealed class AudioPreloadPostprocessor : AssetPostprocessor
    {
        /// <summary>
        /// 処理内容を変更したら値を上げる。上げると対象の AudioClip が自動で再インポートされる。
        /// </summary>
        const uint Version = 1;

        const string TargetRootPath = "Assets/";

        public override uint GetVersion() => Version;

        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(TargetRootPath, System.StringComparison.Ordinal)) return;
            if (assetImporter is not AudioImporter audioImporter) return;

            AudioPreloadSettings.Apply(audioImporter);
        }
    }
}
