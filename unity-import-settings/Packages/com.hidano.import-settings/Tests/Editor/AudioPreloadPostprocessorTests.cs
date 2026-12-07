using System.IO;
using System.Text;
using NUnit.Framework;
using UnityEditor;

namespace Hidano.ImportSettings.Editor.Tests
{
    /// <summary>
    /// AudioClip インポート時に Preload Audio Data が強制的に有効化されることを検証する。
    /// </summary>
    public class AudioPreloadPostprocessorTests
    {
        const string TempFolder = "Assets/__ImportSettingsTests__";
        const string ClipPath = TempFolder + "/silence.wav";

        [SetUp]
        public void SetUp()
        {
            Directory.CreateDirectory(TempFolder);
            WriteSilentWav(ClipPath);
            AssetDatabase.ImportAsset(ClipPath, ImportAssetOptions.ForceSynchronousImport);
        }

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(TempFolder);
        }

        [Test]
        public void 新規インポート時にPreloadAudioDataが有効になる()
        {
            var importer = GetImporter();

            Assert.That(importer.defaultSampleSettings.preloadAudioData, Is.True);
        }

        [Test]
        public void 無効にして再インポートしても有効に戻る()
        {
            var importer = GetImporter();
            var settings = importer.defaultSampleSettings;
            settings.preloadAudioData = false;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();

            Assert.That(GetImporter().defaultSampleSettings.preloadAudioData, Is.True);
        }

        [Test]
        public void プラットフォーム別の上書き設定でも有効になる()
        {
            var importer = GetImporter();
            var settings = importer.defaultSampleSettings;
            settings.preloadAudioData = false;
            importer.SetOverrideSampleSettings(BuildTargetGroup.Standalone, settings);
            importer.SetOverrideSampleSettings(BuildTargetGroup.Android, settings);
            importer.SaveAndReimport();

            var reloaded = GetImporter();
            Assert.That(reloaded.GetOverrideSampleSettings(BuildTargetGroup.Standalone).preloadAudioData, Is.True);
            Assert.That(reloaded.GetOverrideSampleSettings(BuildTargetGroup.Android).preloadAudioData, Is.True);
        }

        static AudioImporter GetImporter()
        {
            var importer = AssetImporter.GetAtPath(ClipPath) as AudioImporter;
            Assert.That(importer, Is.Not.Null, $"{ClipPath} が AudioClip としてインポートされていません。");
            return importer;
        }

        /// <summary>
        /// 0.1 秒の無音（16bit / モノラル / 44.1kHz）の WAV ファイルを書き出す。
        /// </summary>
        static void WriteSilentWav(string path)
        {
            const int sampleRate = 44100;
            const short channels = 1;
            const short bitsPerSample = 16;
            const int sampleCount = sampleRate / 10;
            const int blockAlign = channels * bitsPerSample / 8;
            const int dataSize = sampleCount * blockAlign;

            using var writer = new BinaryWriter(File.Create(path));
            writer.Write(Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + dataSize);
            writer.Write(Encoding.ASCII.GetBytes("WAVE"));
            writer.Write(Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write(channels);
            writer.Write(sampleRate);
            writer.Write(sampleRate * blockAlign);
            writer.Write((short)blockAlign);
            writer.Write(bitsPerSample);
            writer.Write(Encoding.ASCII.GetBytes("data"));
            writer.Write(dataSize);
            writer.Write(new byte[dataSize]);
        }
    }
}
