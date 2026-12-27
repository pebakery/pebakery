using Microsoft.VisualStudio.TestTools.UnitTesting;
using PEBakery.Helper;
using PEBakery.Ini;
using System;
using System.IO;
using System.Windows.Media;

namespace PEBakery.Core.Tests
{
    [TestClass]
    public class SettingTests
    {
        [TestMethod]
        [TestCategory("Setting")]
        public void ReadFromFile()
        {
            string testBench = EngineTests.TestBench;
            string srcDir = Path.Combine(testBench, "Setting");

            string settingFile = Path.Combine(srcDir, "SubSetting1.ini");
            Setting setting = new Setting(settingFile);

            // TODO: Add more setting properties

            Assert.IsTrue(setting.Project.DefaultProject.Length == 0);

            Assert.IsTrue(setting.General.UseCustomUserAgent);
            Assert.IsTrue(setting.General.CustomUserAgent.Equals("Wget/1.20.3 (linux-gnu)", StringComparison.Ordinal));

            Assert.IsTrue(setting.Interface.UseCustomTitle);
            Assert.IsTrue(setting.Interface.CustomTitle.Equals("PEBakery.Core.Tests", StringComparison.Ordinal));
            Assert.AreEqual(150, setting.Interface.ScaleFactor);
            Assert.IsTrue(setting.Interface.DisplayShellExecuteConOut);
            Assert.AreEqual(Setting.InterfaceSize.Adaptive, setting.Interface.InterfaceSize);

            Assert.IsTrue(setting.Script.EnableCache);
            Assert.IsFalse(setting.Script.AutoSyntaxCheck);

            Assert.AreEqual(LogDebugLevel.Production, setting.Log.DebugLevel);
            Assert.IsFalse(setting.Log.DeferredLogging);
            Assert.IsFalse(setting.Log.MinifyHtmlExport);

            Assert.AreEqual(Setting.ThemeType.Custom, setting.Theme.ThemeType);
            Assert.AreEqual(Color.FromRgb(255, 255, 255), setting.Theme.CustomTopPanelBackground);
            Assert.AreEqual(Color.FromRgb(0, 0, 0), setting.Theme.CustomTopPanelForeground);
        }

        [TestMethod]
        [TestCategory("Setting")]
        public void ReadFromFileFontFallback()
        {
            string settingFile = Path.GetTempFileName();
            try
            {
                // Usable font: used as is, nothing to report
                File.WriteAllText(settingFile, "[Interface]\r\nMonospacedFontFamily=Consolas\r\n");
                Setting setting = new Setting(settingFile);
                Assert.AreEqual("Consolas", setting.Interface.MonospacedFontFamily.Source);
                Assert.AreEqual(0, setting.ReadLogs.Count);

                // Unusable font: fallback, and report both the font and the fallback
                string badFont = "NeverExistFont" + Guid.NewGuid().ToString("N");
                File.WriteAllText(settingFile, $"[Interface]\r\nMonospacedFontFamily={badFont}\r\n");
                setting = new Setting(settingFile);
                string fallback = setting.Interface.MonospacedFontFamily.Source;
                Assert.AreNotEqual(badFont, fallback);

                LogInfo log = setting.ReadLogs[0];
                Console.WriteLine(log.Message);
                Assert.AreEqual(LogState.Warning, log.State);
                Assert.IsTrue(log.Message.Contains(badFont, StringComparison.Ordinal));
                Assert.IsTrue(log.Message.Contains($"[{fallback}]", StringComparison.Ordinal));

                // Saving other settings must not overwrite the font set by the user
                string? ReadSavedFont() => IniReadWriter.ReadKey(settingFile, "Interface", "MonospacedFontFamily");
                setting.Interface.ScaleFactor = 120;
                setting.WriteToFile();
                Assert.AreEqual(badFont, ReadSavedFont());

                // ... even after another launch
                setting = new Setting(settingFile);
                Assert.AreEqual(120, setting.Interface.ScaleFactor);
                Assert.AreEqual(fallback, setting.Interface.MonospacedFontFamily.Source);
                setting.WriteToFile();
                Assert.AreEqual(badFont, ReadSavedFont());

                // Explicitly choosing a font must be saved, even if it is the same as the fallback
                FontHelper.FontInfo current = setting.Interface.MonospacedFont;
                setting.Interface.MonospacedFont = new FontHelper.FontInfo(new FontFamily(fallback), current.FontWeight, current.PointSize);
                setting.WriteToFile();
                Assert.AreEqual(fallback, ReadSavedFont());
            }
            finally
            {
                File.Delete(settingFile);
            }
        }
    }
}
