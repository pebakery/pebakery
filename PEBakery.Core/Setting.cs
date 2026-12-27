/*
    Copyright (C) 2018-present Hajin Jang
    Licensed under GPL 3.0
 
    PEBakery is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program.  If not, see <http://www.gnu.org/licenses/>.

    Additional permission under GNU GPL version 3 section 7

    If you modify this program, or any covered work, by linking
    or combining it with external libraries, containing parts
    covered by the terms of various license, the licensors of
    this program grant you additional permission to convey the
    resulting work. An external library is a library which is
    not derived from or based on this program. 
*/

using PEBakery.Core.ViewModels;
using PEBakery.Helper;
using PEBakery.Ini;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace PEBakery.Core
{
    #region Setting
    public class Setting
    {
        #region Subclasses
        public class ProjectSetting
        {
            public const string SectionName = "Project";

            public string DefaultProject { get; set; } = string.Empty;

            public ProjectSetting()
            {
                Default();
            }

            public void Default()
            {
                DefaultProject = string.Empty;
            }
        }

        public class GeneralSetting
        {
            public const string SectionName = "General";

            /// <summary>
            /// Default custom User-Agent is set to wget (1.20.3 is version of Ubuntu 20.04 wget package)
            /// </summary>
            public const string DefaultCustomUserAgent = @"Wget/1.20.3";

            public bool OptimizeCode { get; set; }
            public bool ShowLogAfterBuild { get; set; }
            public bool StopBuildOnError { get; set; }
            public bool EnableSystemLogAlarmBadge { get; set; }
            public bool EnableLongFilePath { get; set; }
            public bool EnableUpdateServerManagement { get; set; }
            public bool UseCustomUserAgent { get; set; }
            public string CustomUserAgent { get; set; } = DefaultCustomUserAgent;

            public GeneralSetting()
            {
                Default();
            }

            public void Default()
            {
                OptimizeCode = true;
                ShowLogAfterBuild = true;
                StopBuildOnError = true;
                EnableSystemLogAlarmBadge = true;
                EnableLongFilePath = false;
                EnableUpdateServerManagement = false;
                UseCustomUserAgent = false;
                CustomUserAgent = DefaultCustomUserAgent;
            }
        }

        public enum InterfaceSize
        {
            Adaptive = 0,
            Standard = 1,
            Small = 2,
        }

        public class InterfaceSetting
        {
            public const string SectionName = "Interface";

            public bool UseCustomTitle { get; set; }
            public string CustomTitle { get; set; } = string.Empty;
            public bool UseCustomEditor { get; set; }
            public string CustomEditorPath { get; set; } = string.Empty;
            public FontHelper.FontInfo MonospacedFont { get; set; } = FontHelper.DefaultMonospacedFontInfo();
            public int ScaleFactor { get; set; }
            public bool DisplayShellExecuteConOut { get; set; }
            public InterfaceSize InterfaceSize { get; set; }

            public FontFamily MonospacedFontFamily => MonospacedFont.FontFamily;
            public FontWeight MonospacedFontWeight => MonospacedFont.FontWeight;
            public int MonospacedFontSize => MonospacedFont.PointSize;

            // Window Layout/Position (not shown in SettingsWindow)
            public int MainWindowTop { get; set; }
            public int MainWindowLeft { get; set; }
            public int MainWindowWidth { get; set; }
            public int MainWindowHeight { get; set; }
            public int MainTreeViewWidth { get; set; }

            // Main tree view state (not shown in SettingsWindow)
            /// <summary>RealPath of the script that was selected when the program last closed.</summary>
            public string MainTreeSelectedScript { get; set; } = string.Empty;
            /// <summary>Pipe '|' separated list of RealPaths for expanded tree nodes.</summary>
            public string MainTreeExpandedNodes { get; set; } = string.Empty;

            public InterfaceSetting()
            {
                Default();
            }

            public void Default()
            {
                UseCustomTitle = false;
                CustomTitle = string.Empty;
                // Every Windows PC has notepad pre-installed.
                UseCustomEditor = false;
                CustomEditorPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "notepad.exe");
                MonospacedFont = FontHelper.DefaultMonospacedFontInfo();
                ScaleFactor = 100;
                DisplayShellExecuteConOut = true;
                InterfaceSize = InterfaceSize.Adaptive;
                MainWindowTop = 25;
                MainWindowLeft = 25;
                MainWindowWidth = 900;
                MainWindowHeight = 720;
                MainTreeViewWidth = 200;
                MainTreeSelectedScript = string.Empty;
                MainTreeExpandedNodes = string.Empty;
            }
        }

        public enum ThemeType
        {
            Dark = 0,
            Darker = 4,
            Red = 1,
            Green = 2,
            Ocean = 3,
            Marine = 5,
            Custom = 255,
        }

        public class ThemeSetting
        {
            public const string SectionName = "Theme";

            // Preset
            public ThemeType ThemeType { get; set; }
            // Custom
            public Color CustomTopPanelBackground { get; set; }
            public Color CustomTopPanelForeground { get; set; }
            public Color CustomTopPanelIssueAlarmButton { get; set; }
            public Color CustomTopPanelIssueAlarmBadge { get; set; }
            public Color CustomTreePanelBackground { get; set; }
            public Color CustomTreePanelForeground { get; set; }
            public Color CustomTreePanelHighlight { get; set; }
            public Color CustomScriptPanelBackground { get; set; }
            public Color CustomScriptPanelForeground { get; set; }
            public Color CustomStatusBarBackground { get; set; }
            public Color CustomStatusBarForeground { get; set; }

            public ThemeSetting()
            {
                Default();
            }

            public void Default()
            {
                ThemeType = ThemeType.Dark;
                // Apply Classic Theme to Custom Properties
                CustomTopPanelBackground = Colors.LightBlue;
                CustomTopPanelForeground = Colors.Black;
                CustomTopPanelIssueAlarmButton = Color.FromRgb(255, 132, 0); 
                CustomTopPanelIssueAlarmBadge = Colors.Red;
                CustomTreePanelBackground = Colors.LightGreen;
                CustomTreePanelForeground = Colors.Black;
                CustomTreePanelHighlight = Colors.Red;
                CustomScriptPanelBackground = Colors.LightYellow;
                CustomScriptPanelForeground = Colors.Black;
                CustomStatusBarBackground = Colors.LightGray;
                CustomStatusBarForeground = Colors.Black;
            }

            #region Properties
            public Color TopPanelBackground
            {
                get
                {
                    switch (ThemeType)
                    {
                        case ThemeType.Dark:
                        case ThemeType.Darker:
                            return Color.FromRgb(44, 44, 44);
                        case ThemeType.Red:
                            return Color.FromRgb(164, 55, 58);
                        case ThemeType.Green:
                            return Color.FromRgb(42, 110, 82);
                        case ThemeType.Ocean:
                            return Color.FromRgb(47, 82, 108);
                        case ThemeType.Marine:
                            return Color.FromRgb(44, 110, 151);
                        case ThemeType.Custom:
                            return CustomTopPanelBackground;
                        default:
                            throw new InvalidOperationException($"Undefined theme preset [{nameof(TopPanelBackground)}]");
                    }
                }
            }
            public Color TopPanelForeground
            {
                get
                {
                    switch (ThemeType)
                    {
                        case ThemeType.Dark:
                        case ThemeType.Darker:
                        case ThemeType.Red:
                        case ThemeType.Green:
                        case ThemeType.Ocean:
                        case ThemeType.Marine:
                            return Colors.White;
                        case ThemeType.Custom:
                            return CustomTopPanelForeground;
                        default:
                            throw new InvalidOperationException($"Undefined theme preset [{nameof(TopPanelForeground)}]");
                    }
                }
            }
            public Color TopPanelIssueAlarmButton
            {
                get
                {
                    switch (ThemeType)
                    {
                        case ThemeType.Dark:
                        case ThemeType.Darker:
                            return Colors.Orange;
                        case ThemeType.Red:
                        case ThemeType.Green:
                        case ThemeType.Ocean:
                        case ThemeType.Marine:
                            return Colors.Yellow;
                        case ThemeType.Custom:
                            return CustomTopPanelIssueAlarmButton;
                        default:
                            throw new InvalidOperationException($"Undefined theme preset [{nameof(TopPanelIssueAlarmButton)}]");
                    }
                }
            }
            public Color TopPanelIssueAlarmBadge
            {
                get
                {
                    switch (ThemeType)
                    {
                        case ThemeType.Dark:
                        case ThemeType.Darker:
                            return Color.FromRgb(255, 110, 0);
                        case ThemeType.Red:
                            return Color.FromRgb(255, 145, 0);
                        case ThemeType.Green:
                            return Color.FromRgb(255, 170, 0);
                        case ThemeType.Ocean:
                        case ThemeType.Marine:
                            return Color.FromRgb(255, 145, 0);
                        case ThemeType.Custom:
                            return CustomTopPanelIssueAlarmBadge;
                        default:
                            throw new InvalidOperationException($"Undefined theme preset [{nameof(TopPanelIssueAlarmBadge)}]");
                    }
                }
            }
            public Color TreePanelBackground
            {
                get
                {
                    switch (ThemeType)
                    {
                        case ThemeType.Dark:
                            return Color.FromRgb(215, 215, 215);
                        case ThemeType.Darker:
                            return Color.FromRgb(66, 66, 66);
                        case ThemeType.Red:
                        case ThemeType.Green:
                        case ThemeType.Ocean:
                        case ThemeType.Marine:
                            return Color.FromRgb(228, 228, 228);
                        case ThemeType.Custom:
                            return CustomTreePanelBackground;
                        default:
                            throw new InvalidOperationException($"Undefined theme preset [{nameof(TreePanelBackground)}]");
                    }
                }
            }
            public Color TreePanelForeground
            {
                get
                {
                    switch (ThemeType)
                    {
                        case ThemeType.Dark:
                            return Colors.Black;
                        case ThemeType.Darker:
                            return Color.FromRgb(215, 215, 215);
                        case ThemeType.Red:
                        case ThemeType.Green:
                        case ThemeType.Ocean:
                        case ThemeType.Marine:
                            return Colors.Black;
                        case ThemeType.Custom:
                            return CustomTreePanelForeground;
                        default:
                            throw new InvalidOperationException($"Undefined theme preset [{nameof(TreePanelForeground)}]");
                    }
                }
            }
            public Color TreePanelHighlight
            {
                get
                {
                    switch (ThemeType)
                    {
                        case ThemeType.Dark:
                        case ThemeType.Darker:
                            return Color.FromRgb(230, 0, 0);
                        case ThemeType.Red:
                            return Color.FromRgb(164, 55, 58);
                        case ThemeType.Green:
                            return Color.FromRgb(42, 110, 82);
                        case ThemeType.Ocean:
                        case ThemeType.Marine:
                            return Color.FromRgb(47, 82, 108);
                        case ThemeType.Custom:
                            return CustomTreePanelHighlight;
                        default:
                            throw new InvalidOperationException($"Undefined theme preset [{nameof(TreePanelHighlight)}]");
                    }
                }
            }
            public Color ScriptPanelBackground
            {
                get
                {
                    switch (ThemeType)
                    {
                        case ThemeType.Dark:
                            return Color.FromRgb(241, 241, 241);
                        case ThemeType.Darker:
                            return Color.FromRgb(83, 83, 83);
                        case ThemeType.Red:
                        case ThemeType.Green:
                        case ThemeType.Ocean:
                        case ThemeType.Marine:
                            return Color.FromRgb(241, 241, 241);
                        case ThemeType.Custom:
                            return CustomScriptPanelBackground;
                        default:
                            throw new InvalidOperationException($"Undefined theme preset [{nameof(ScriptPanelBackground)}]");
                    }
                }
            }
            public Color ScriptPanelForeground
            {
                get
                {
                    switch (ThemeType)
                    {
                        case ThemeType.Dark:
                            return Colors.Black;
                        case ThemeType.Darker:
                            return Colors.White;
                        case ThemeType.Red:
                        case ThemeType.Green:
                        case ThemeType.Ocean:
                        case ThemeType.Marine:
                            return Colors.Black;
                        case ThemeType.Custom:
                            return CustomScriptPanelForeground;
                        default:
                            throw new InvalidOperationException($"Undefined theme preset [{nameof(ScriptPanelForeground)}]");
                    }
                }
            }
            public Color StatusBarBackground
            {
                get
                {
                    switch (ThemeType)
                    {
                        case ThemeType.Dark:
                        case ThemeType.Darker:
                            return Color.FromRgb(44, 44, 44);
                        case ThemeType.Red:
                            return Color.FromRgb(164, 55, 58);
                        case ThemeType.Green:
                            return Color.FromRgb(42, 110, 82);
                        case ThemeType.Ocean:
                            return Color.FromRgb(47, 82, 108);
                        case ThemeType.Marine:
                            return Color.FromRgb(44, 110, 151);
                        case ThemeType.Custom:
                            return CustomStatusBarBackground;
                        default:
                            throw new InvalidOperationException($"Undefined theme preset [{nameof(StatusBarBackground)}]");
                    }
                }
            }
            public Color StatusBarForeground
            {
                get
                {
                    switch (ThemeType)
                    {
                        case ThemeType.Dark:
                        case ThemeType.Darker:
                            return Color.FromRgb(240, 240, 240);
                        case ThemeType.Red:
                        case ThemeType.Green:
                        case ThemeType.Ocean:
                        case ThemeType.Marine:
                            return Colors.White;
                        case ThemeType.Custom:
                            return CustomStatusBarForeground;
                        default:
                            throw new InvalidOperationException($"Undefined theme preset [{nameof(StatusBarForeground)}]");
                    }
                }
            }
            #endregion

            #region MainColorDict
            public static readonly Dictionary<ThemeType, Color> MainColorDict = new Dictionary<ThemeType, Color>()
            {
                [ThemeType.Dark] = Color.FromRgb(66, 66, 66),
                [ThemeType.Darker] = Color.FromRgb(44, 44, 44),
                [ThemeType.Red] = Color.FromRgb(164, 55, 58),
                [ThemeType.Green] = Color.FromRgb(42, 110, 82),
                [ThemeType.Ocean] = Color.FromRgb(47, 82, 108),
                [ThemeType.Marine] = Color.FromRgb(44, 110, 151),
            };

            public static Color QueryThemeMainColor(ThemeType typeVal)
            {
                if (MainColorDict.TryGetValue(typeVal, out Color valColor))
                    return valColor;
                else
                    return Colors.Black;
            }
            #endregion
        }

        public class ScriptSetting
        {
            public const string SectionName = "Script";

            public bool EnableCache { get; set; }
            public bool AutoSyntaxCheck { get; set; }

            public ScriptSetting()
            {
                Default();
            }

            public void Default()
            {
                // Script
                EnableCache = true;
                AutoSyntaxCheck = true;
            }
        }

        public class LogSetting
        {
            public const string SectionName = "Log";

            public LogDebugLevel DebugLevel { get; set; }
            public bool DeferredLogging { get; set; }
            public bool MinifyHtmlExport { get; set; }

            public LogSetting()
            {
                Default();
            }

            public void Default()
            {
#if DEBUG
                DebugLevel = LogDebugLevel.PrintExceptionStackTrace;
#else
                DebugLevel = LogDebugLevel.Production;
#endif
                DeferredLogging = true;
                MinifyHtmlExport = true;
            }
        }

        // For LogWindow, this is not shown to SettingWindow. 
        public class LogViewerSetting
        {
            public const string SectionName = "LogViewer";

            public int LogWindowWidth { get; set; }
            public int LogWindowHeight { get; set; }
            public bool BuildFullLogTimeVisible { get; set; }
            public int BuildFullLogTimeWidth { get; set; }
            public bool BuildFullLogScriptOriginVisible { get; set; }
            public int BuildFullLogScriptOriginWidth { get; set; }
            public bool BuildFullLogDepthVisible { get; set; }
            public int BuildFullLogDepthWidth { get; set; }
            public bool BuildFullLogStateVisible { get; set; }
            public int BuildFullLogStateWidth { get; set; }
            public bool BuildFullLogFlagsVisible { get; set; }
            public int BuildFullLogFlagsWidth { get; set; }
            public bool BuildFullLogMessageVisible { get; set; }
            public int BuildFullLogMessageWidth { get; set; }
            public bool BuildFullLogRawCodeVisible { get; set; }
            public int BuildFullLogRawCodeWidth { get; set; }
            public bool BuildFullLogLineNumberVisible { get; set; }
            public int BuildFullLogLineNumberWidth { get; set; }
            // LogExportWindow
            public LogExportFormat LogExportFileFormat { get; set; }
            public bool LogExportBuildIncludeComments { get; set; }
            public bool LogExportBuildIncludeMacros { get; set; }
            public bool LogExportBuildShowLogFlags { get; set; }

            public const int MinColumnWidth = 35;

            public LogViewerSetting()
            {
                Default();
            }

            public void Default()
            {
                LogWindowWidth = 900;
                LogWindowHeight = 640;
                BuildFullLogTimeVisible = true;
                BuildFullLogTimeWidth = 135;
                BuildFullLogScriptOriginVisible = false;
                BuildFullLogScriptOriginWidth = 135;
                BuildFullLogDepthVisible = true;
                BuildFullLogDepthWidth = 35;
                BuildFullLogStateVisible = true;
                BuildFullLogStateWidth = 55;
                BuildFullLogFlagsVisible = true;
                BuildFullLogFlagsWidth = 35;
                BuildFullLogMessageVisible = true;
                BuildFullLogMessageWidth = 340;
                BuildFullLogRawCodeVisible = true;
                BuildFullLogRawCodeWidth = 175;
                BuildFullLogLineNumberVisible = true;
                BuildFullLogLineNumberWidth = 40;
                LogExportFileFormat = LogExportFormat.Text;
                LogExportBuildIncludeComments = true;
                LogExportBuildIncludeMacros = true;
                LogExportBuildShowLogFlags = true;
            }
        }
        #endregion

        #region Fields and Properties
        private readonly string _settingFile;

        /// <summary>
        /// Font name from the setting file which is not usable right now. Null if no fallback is in use.
        /// </summary>
        private string? _unusableMonospacedFontName;
        /// <summary>
        /// Font used in place of <see cref="_unusableMonospacedFontName"/>.
        /// </summary>
        private FontHelper.FontInfo? _fallbackMonospacedFont;

        public ProjectSetting Project { get; }
        public GeneralSetting General { get; }
        public InterfaceSetting Interface { get; }
        public ThemeSetting Theme { get; }
        public ScriptSetting Script { get; }
        public LogSetting Log { get; }
        public LogViewerSetting LogViewer { get; }

        /// <summary>
        /// Problems found while reading the setting file, to be written to the system log.
        /// </summary>
        public List<LogInfo> ReadLogs { get; } = [];
        #endregion

        #region Constructor
        public Setting(string settingFile)
        {
            _settingFile = settingFile;

            Project = new ProjectSetting();
            General = new GeneralSetting();
            Interface = new InterfaceSetting();
            Theme = new ThemeSetting();
            Script = new ScriptSetting();
            Log = new LogSetting();
            LogViewer = new LogViewerSetting();

            ReadFromFile();
        }
        #endregion

        #region ApplySetting
        public void ApplySetting()
        {
            // AppContext
            // Enabled  = Path Length Limit = 32767
            // Disabled = Path Length Limit = 260
            AppContext.SetSwitch("Switch.System.IO.UseLegacyPathHandling", !General.EnableLongFilePath);

            // Static
            Logger.DebugLevel = Log.DebugLevel;
            Logger.MinifyHtmlExport = Log.MinifyHtmlExport;

            // Check nullability
            if (Global.MainViewModel == null)
                return;

            // MainViewModel (Without Theme)
            Global.MainViewModel.TitleBar = Interface.UseCustomTitle ? Interface.CustomTitle : MainViewModel.DefaultTitleBar;
            Global.MainViewModel.MonospacedFont = Interface.MonospacedFont;
            Global.MainViewModel.DisplayShellExecuteConOut = Interface.DisplayShellExecuteConOut;
            Global.MainViewModel.InterfaceSize = Interface.InterfaceSize;
            Global.MainViewModel.EnableSystemIssueAlarmBadge = General.EnableSystemLogAlarmBadge;
            Global.MainViewModel.EnableUpdateServerManagement = General.EnableUpdateServerManagement;

            // MainViewModel (Theme)
            Global.MainViewModel.TopPanelBackground = Theme.TopPanelBackground;
            Global.MainViewModel.TopPanelForeground = Theme.TopPanelForeground;
            Global.MainViewModel.TopPanelIssueAlarmButtonColor = Theme.TopPanelIssueAlarmButton;
            Global.MainViewModel.TopPanelIssueAlarmBadgeColor = Theme.TopPanelIssueAlarmBadge;
            Global.MainViewModel.TreePanelBackground = Theme.TreePanelBackground;
            Global.MainViewModel.TreePanelForeground = Theme.TreePanelForeground;
            Global.MainViewModel.TreePanelHighlight = Theme.TreePanelHighlight;
            Global.MainViewModel.ScriptPanelBackground = Theme.ScriptPanelBackground;
            Global.MainViewModel.ScriptPanelForeground = Theme.ScriptPanelForeground;
            Global.MainViewModel.StatusBarBackground = Theme.StatusBarBackground;
            Global.MainViewModel.StatusBarForeground = Theme.StatusBarForeground;
        }
        #endregion

        #region SetToDefault
        public void SetToDefault()
        {
            Project.Default();
            General.Default();
            Interface.Default();
            Script.Default();
            Log.Default();
            LogViewer.Default();
        }
        #endregion

        #region ReadFromFile, WriteToFile
        public void ReadFromFile()
        {
            // Use default value if key/value does not exist or malformed.
            SetToDefault();
            ReadLogs.Clear();
            _unusableMonospacedFontName = null;
            _fallbackMonospacedFont = null;

            if (!File.Exists(_settingFile))
            {
                ResolveMonospacedFontFamily(null, Interface.MonospacedFontWeight);
                return;
            }

            IniKey[] keys =
            [
                // Project
                new IniKey(ProjectSetting.SectionName, nameof(Project.DefaultProject)), // String
                // General
                new IniKey(GeneralSetting.SectionName, nameof(General.OptimizeCode)), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.ShowLogAfterBuild)), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.StopBuildOnError)), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.EnableSystemLogAlarmBadge)), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.EnableLongFilePath)), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.EnableUpdateServerManagement)), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.UseCustomUserAgent)), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.CustomUserAgent)), // String
                // Interface
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.UseCustomTitle)), // Boolean
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.CustomTitle)), // String
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.UseCustomEditor)), // Boolean
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.CustomEditorPath)), // String
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MonospacedFontFamily)), // FontFamily
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MonospacedFontWeight)), // FontWeight
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MonospacedFontSize)), // FontSize
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.ScaleFactor)), // Integer (70 - 200)
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.DisplayShellExecuteConOut)), // Boolean
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.InterfaceSize)), // Enum (InterfaceSize)
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainWindowTop)), // Integer (0 -)
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainWindowLeft)), // Integer (0 -)
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainWindowWidth)), // Integer (600 -)
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainWindowHeight)), // Integer (480 -)
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainTreeViewWidth)), // Integer (100 - 300)
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainTreeSelectedScript)), // String
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainTreeExpandedNodes)),  // String
                // Theme
                new IniKey(ThemeSetting.SectionName, nameof(Theme.ThemeType)), // Enum (ThemeType)
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTopPanelBackground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTopPanelForeground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTopPanelIssueAlarmButton)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTopPanelIssueAlarmBadge)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTreePanelBackground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTreePanelForeground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTreePanelHighlight)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomScriptPanelBackground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomScriptPanelForeground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomStatusBarBackground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomStatusBarForeground)), // Color
                // Script
                new IniKey(ScriptSetting.SectionName, nameof(Script.EnableCache)), // Boolean
                new IniKey(ScriptSetting.SectionName, nameof(Script.AutoSyntaxCheck)), // Boolean
                // Log
                new IniKey(LogSetting.SectionName, nameof(Log.DebugLevel)), // String (Enum)
                new IniKey(LogSetting.SectionName, nameof(Log.DeferredLogging)), // Boolean
                new IniKey(LogSetting.SectionName, nameof(Log.MinifyHtmlExport)), // Boolean
                // LogViewer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.LogWindowWidth)), // Integer (600 -)
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.LogWindowHeight)), // Integer (480 -)
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogTimeVisible)), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogTimeWidth)), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogScriptOriginVisible)), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogScriptOriginWidth)), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogDepthVisible)), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogDepthWidth)), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogStateVisible)), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogStateWidth)), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogFlagsVisible)), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogFlagsWidth)), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogMessageVisible)), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogMessageWidth)), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogRawCodeVisible)), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogRawCodeWidth)), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogLineNumberVisible)), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogLineNumberWidth)), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.LogExportFileFormat)), // Enum
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.LogExportBuildIncludeComments)), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.LogExportBuildIncludeMacros)), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.LogExportBuildShowLogFlags)), // Boolean
            ];

            keys = IniReadWriter.ReadKeys(_settingFile, keys);

            Dictionary<string, Dictionary<string, string?>> keyDict = new Dictionary<string, Dictionary<string, string?>>(StringComparer.OrdinalIgnoreCase);
            foreach (IGrouping<string, IniKey> kvGroup in keys.GroupBy(x => x.Section))
            {
                Dictionary<string, string?> valueDict = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
                foreach (IniKey iniKey in kvGroup)
                {
                    if (iniKey.Key == null)
                        continue;
                    valueDict[iniKey.Key] = iniKey.Value;
                }
                keyDict[kvGroup.Key] = valueDict;
            }

            // Project
            if (keyDict.TryGetValue(ProjectSetting.SectionName, out Dictionary<string, string?>? projectDict) && projectDict is not null)
            {
                Project.DefaultProject = SettingDictParser.ParseString(projectDict, nameof(Project.DefaultProject), string.Empty);
            }

            // General
            if (keyDict.TryGetValue(GeneralSetting.SectionName, out Dictionary<string, string?>? generalDict) && generalDict is not null)
            {
                General.OptimizeCode = SettingDictParser.ParseBoolean(generalDict, GeneralSetting.SectionName, nameof(General.OptimizeCode), General.OptimizeCode);
                General.ShowLogAfterBuild = SettingDictParser.ParseBoolean(generalDict, GeneralSetting.SectionName, nameof(General.ShowLogAfterBuild), General.ShowLogAfterBuild);
                General.StopBuildOnError = SettingDictParser.ParseBoolean(generalDict, GeneralSetting.SectionName, nameof(General.StopBuildOnError), General.StopBuildOnError);
                General.EnableSystemLogAlarmBadge = SettingDictParser.ParseBoolean(generalDict, GeneralSetting.SectionName, nameof(General.EnableSystemLogAlarmBadge), General.EnableSystemLogAlarmBadge);
                General.EnableLongFilePath = SettingDictParser.ParseBoolean(generalDict, GeneralSetting.SectionName, nameof(General.EnableLongFilePath), General.EnableLongFilePath);
                General.EnableUpdateServerManagement = SettingDictParser.ParseBoolean(generalDict, GeneralSetting.SectionName, nameof(General.EnableUpdateServerManagement), General.EnableUpdateServerManagement);
                General.UseCustomUserAgent = SettingDictParser.ParseBoolean(generalDict, GeneralSetting.SectionName, nameof(General.UseCustomUserAgent), General.UseCustomUserAgent);
                General.CustomUserAgent = SettingDictParser.ParseString(generalDict, nameof(General.CustomUserAgent), General.CustomUserAgent);
            }

            // Interface
            if (keyDict.TryGetValue(InterfaceSetting.SectionName, out Dictionary<string, string?>? ifaceDict) && ifaceDict is not null)
            {
                // Parse MonospacedFont
                FontWeight monoFontWeight = Interface.MonospacedFont.FontWeight;
                if (ifaceDict[nameof(Interface.MonospacedFontWeight)] is string monoFontWeightStr)
                    monoFontWeight = FontHelper.ParseFontWeight(monoFontWeightStr);
                FontFamily monoFontFamily = ResolveMonospacedFontFamily(ifaceDict[nameof(Interface.MonospacedFontFamily)], monoFontWeight);
                int monoFontSize = SettingDictParser.ParseInteger(ifaceDict, InterfaceSetting.SectionName, nameof(Interface.MonospacedFontSize), Interface.MonospacedFont.PointSize, 1, null);
                Interface.MonospacedFont = new FontHelper.FontInfo(monoFontFamily, monoFontWeight, monoFontSize);
                if (_unusableMonospacedFontName != null)
                    _fallbackMonospacedFont = Interface.MonospacedFont;

                Interface.UseCustomTitle = SettingDictParser.ParseBoolean(ifaceDict, InterfaceSetting.SectionName, nameof(Interface.UseCustomTitle), Interface.UseCustomTitle);
                Interface.CustomTitle = SettingDictParser.ParseString(ifaceDict, nameof(Interface.CustomTitle), Interface.CustomTitle);
                Interface.UseCustomEditor = SettingDictParser.ParseBoolean(ifaceDict, InterfaceSetting.SectionName, nameof(Interface.UseCustomEditor), Interface.UseCustomEditor);
                Interface.CustomEditorPath = SettingDictParser.ParseString(ifaceDict, nameof(Interface.CustomEditorPath), Interface.CustomEditorPath);
                Interface.ScaleFactor = SettingDictParser.ParseInteger(ifaceDict, InterfaceSetting.SectionName, nameof(Interface.ScaleFactor), Interface.ScaleFactor, 70, 200);
                Interface.DisplayShellExecuteConOut = SettingDictParser.ParseBoolean(ifaceDict, InterfaceSetting.SectionName, nameof(Interface.DisplayShellExecuteConOut), Interface.DisplayShellExecuteConOut);
                Interface.InterfaceSize = SettingDictParser.ParseIntEnum(ifaceDict, InterfaceSetting.SectionName, nameof(Interface.InterfaceSize), Interface.InterfaceSize);

                // Read MainWindow area to check validity of window position and size.
                Int32Rect screenArea = new Int32Rect(
                    Convert.ToInt32(SystemParameters.VirtualScreenLeft), 
                    Convert.ToInt32(SystemParameters.VirtualScreenTop), 
                    Convert.ToInt32(SystemParameters.VirtualScreenWidth), 
                    Convert.ToInt32(SystemParameters.VirtualScreenHeight));
                int screenLeft = screenArea.X;
                int screenRight = screenArea.X + screenArea.Width;
                int screenTop = screenArea.Y;
                int screenBottom = screenArea.Y + screenArea.Height;

                Interface.MainWindowLeft = SettingDictParser.ParseInteger(ifaceDict, InterfaceSetting.SectionName, nameof(Interface.MainWindowLeft), Interface.MainWindowLeft, screenLeft, screenRight);
                Interface.MainWindowTop = SettingDictParser.ParseInteger(ifaceDict, InterfaceSetting.SectionName, nameof(Interface.MainWindowTop), Interface.MainWindowTop, screenTop, screenBottom);
                Interface.MainWindowWidth = SettingDictParser.ParseInteger(ifaceDict, InterfaceSetting.SectionName, nameof(Interface.MainWindowWidth), Interface.MainWindowWidth, 600, screenArea.Width);
                Interface.MainWindowHeight = SettingDictParser.ParseInteger(ifaceDict, InterfaceSetting.SectionName, nameof(Interface.MainWindowHeight), Interface.MainWindowHeight, 480, screenArea.Height);
                Interface.MainTreeViewWidth = SettingDictParser.ParseInteger(ifaceDict, InterfaceSetting.SectionName, nameof(Interface.MainTreeViewWidth), Interface.MainTreeViewWidth, 100, 300);
                Interface.MainTreeSelectedScript = SettingDictParser.ParseString(ifaceDict, nameof(Interface.MainTreeSelectedScript), Interface.MainTreeSelectedScript);
                Interface.MainTreeExpandedNodes  = SettingDictParser.ParseString(ifaceDict, nameof(Interface.MainTreeExpandedNodes),  Interface.MainTreeExpandedNodes);
            }

            // Theme
            if (keyDict.TryGetValue(ThemeSetting.SectionName, out Dictionary<string, string?>? themeDict) && themeDict is not null)
            {
                Theme.ThemeType = SettingDictParser.ParseStrEnum(themeDict, ThemeSetting.SectionName, nameof(Theme.ThemeType), Theme.ThemeType);
                Theme.CustomTopPanelBackground = SettingDictParser.ParseColor(themeDict, ThemeSetting.SectionName, nameof(Theme.CustomTopPanelBackground), Theme.CustomTopPanelBackground);
                Theme.CustomTopPanelForeground = SettingDictParser.ParseColor(themeDict, ThemeSetting.SectionName, nameof(Theme.CustomTopPanelForeground), Theme.CustomTopPanelForeground);
                Theme.CustomTopPanelIssueAlarmButton = SettingDictParser.ParseColor(themeDict, ThemeSetting.SectionName, nameof(Theme.CustomTopPanelIssueAlarmButton), Theme.CustomTopPanelIssueAlarmButton);
                Theme.CustomTopPanelIssueAlarmBadge = SettingDictParser.ParseColor(themeDict, ThemeSetting.SectionName, nameof(Theme.CustomTopPanelIssueAlarmBadge), Theme.CustomTopPanelIssueAlarmBadge);
                Theme.CustomTreePanelBackground = SettingDictParser.ParseColor(themeDict, ThemeSetting.SectionName, nameof(Theme.CustomTreePanelBackground), Theme.CustomTreePanelBackground);
                Theme.CustomTreePanelForeground = SettingDictParser.ParseColor(themeDict, ThemeSetting.SectionName, nameof(Theme.CustomTreePanelForeground), Theme.CustomTreePanelForeground);
                Theme.CustomTreePanelHighlight = SettingDictParser.ParseColor(themeDict, ThemeSetting.SectionName, nameof(Theme.CustomTreePanelHighlight), Theme.CustomTreePanelHighlight);
                Theme.CustomScriptPanelBackground = SettingDictParser.ParseColor(themeDict, ThemeSetting.SectionName, nameof(Theme.CustomScriptPanelBackground), Theme.CustomScriptPanelBackground);
                Theme.CustomScriptPanelForeground = SettingDictParser.ParseColor(themeDict, ThemeSetting.SectionName, nameof(Theme.CustomScriptPanelForeground), Theme.CustomScriptPanelForeground);
                Theme.CustomStatusBarBackground = SettingDictParser.ParseColor(themeDict, ThemeSetting.SectionName, nameof(Theme.CustomStatusBarBackground), Theme.CustomStatusBarBackground);
                Theme.CustomStatusBarForeground = SettingDictParser.ParseColor(themeDict, ThemeSetting.SectionName, nameof(Theme.CustomStatusBarForeground), Theme.CustomStatusBarForeground);
            }

            // Script
            if (keyDict.TryGetValue(ScriptSetting.SectionName, out Dictionary<string, string?>? scDict) && scDict is not null)
            {
                Script.EnableCache = SettingDictParser.ParseBoolean(scDict, ScriptSetting.SectionName, nameof(Script.EnableCache), Script.EnableCache);
                Script.AutoSyntaxCheck = SettingDictParser.ParseBoolean(scDict, ScriptSetting.SectionName, nameof(Script.AutoSyntaxCheck), Script.AutoSyntaxCheck);
            }

            // Log
            if (keyDict.TryGetValue(LogSetting.SectionName, out Dictionary<string, string?>? logDict) && logDict is not null)
            {
                Log.DebugLevel = SettingDictParser.ParseIntEnum(logDict, LogSetting.SectionName, nameof(Log.DebugLevel), Log.DebugLevel);
                Log.DeferredLogging = SettingDictParser.ParseBoolean(logDict, LogSetting.SectionName, nameof(Log.DeferredLogging), Log.DeferredLogging);
                Log.MinifyHtmlExport = SettingDictParser.ParseBoolean(logDict, LogSetting.SectionName, nameof(Log.MinifyHtmlExport), Log.MinifyHtmlExport);
            }

            // LogViewer
            if (keyDict.TryGetValue(LogViewerSetting.SectionName, out Dictionary<string, string?>? logViewDict) && logViewDict is not null)
            {
                LogViewer.LogWindowWidth = SettingDictParser.ParseInteger(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.LogWindowWidth), LogViewer.LogWindowWidth, 600, null);
                LogViewer.LogWindowHeight = SettingDictParser.ParseInteger(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.LogWindowHeight), LogViewer.LogWindowHeight, 480, null);
                LogViewer.BuildFullLogTimeVisible = SettingDictParser.ParseBoolean(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogTimeVisible), LogViewer.BuildFullLogTimeVisible);
                LogViewer.BuildFullLogTimeWidth = SettingDictParser.ParseInteger(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogTimeWidth), LogViewer.BuildFullLogTimeWidth, LogViewerSetting.MinColumnWidth, null);
                LogViewer.BuildFullLogScriptOriginVisible = SettingDictParser.ParseBoolean(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogScriptOriginVisible), LogViewer.BuildFullLogScriptOriginVisible);
                LogViewer.BuildFullLogScriptOriginWidth = SettingDictParser.ParseInteger(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogScriptOriginWidth), LogViewer.BuildFullLogScriptOriginWidth, LogViewerSetting.MinColumnWidth, null);
                LogViewer.BuildFullLogDepthVisible = SettingDictParser.ParseBoolean(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogDepthVisible), LogViewer.BuildFullLogDepthVisible);
                LogViewer.BuildFullLogDepthWidth = SettingDictParser.ParseInteger(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogDepthWidth), LogViewer.BuildFullLogDepthWidth, LogViewerSetting.MinColumnWidth, null);
                LogViewer.BuildFullLogStateVisible = SettingDictParser.ParseBoolean(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogStateVisible), LogViewer.BuildFullLogStateVisible);
                LogViewer.BuildFullLogStateWidth = SettingDictParser.ParseInteger(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogStateWidth), LogViewer.BuildFullLogStateWidth, LogViewerSetting.MinColumnWidth, null);
                LogViewer.BuildFullLogFlagsVisible = SettingDictParser.ParseBoolean(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogFlagsVisible), LogViewer.BuildFullLogFlagsVisible);
                LogViewer.BuildFullLogFlagsWidth = SettingDictParser.ParseInteger(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogFlagsWidth), LogViewer.BuildFullLogFlagsWidth, LogViewerSetting.MinColumnWidth, null);
                LogViewer.BuildFullLogMessageVisible = SettingDictParser.ParseBoolean(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogMessageVisible), LogViewer.BuildFullLogMessageVisible);
                LogViewer.BuildFullLogMessageWidth = SettingDictParser.ParseInteger(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogMessageWidth), LogViewer.BuildFullLogMessageWidth, LogViewerSetting.MinColumnWidth, null);
                LogViewer.BuildFullLogRawCodeVisible = SettingDictParser.ParseBoolean(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogRawCodeVisible), LogViewer.BuildFullLogRawCodeVisible);
                LogViewer.BuildFullLogRawCodeWidth = SettingDictParser.ParseInteger(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogRawCodeWidth), LogViewer.BuildFullLogRawCodeWidth, LogViewerSetting.MinColumnWidth, null);
                LogViewer.BuildFullLogLineNumberVisible = SettingDictParser.ParseBoolean(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogLineNumberVisible), LogViewer.BuildFullLogLineNumberVisible);
                LogViewer.BuildFullLogLineNumberWidth = SettingDictParser.ParseInteger(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogLineNumberWidth), LogViewer.BuildFullLogLineNumberWidth, LogViewerSetting.MinColumnWidth, null);
                LogViewer.LogExportFileFormat = SettingDictParser.ParseStrEnum(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.LogExportFileFormat), LogExportFormat.Text);
                LogViewer.LogExportBuildIncludeComments = SettingDictParser.ParseBoolean(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.LogExportBuildIncludeComments), LogViewer.LogExportBuildIncludeComments);
                LogViewer.LogExportBuildIncludeMacros = SettingDictParser.ParseBoolean(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.LogExportBuildIncludeMacros), LogViewer.LogExportBuildIncludeMacros);
                LogViewer.LogExportBuildShowLogFlags = SettingDictParser.ParseBoolean(logViewDict, LogViewerSetting.SectionName, nameof(LogViewer.LogExportBuildShowLogFlags), LogViewer.LogExportBuildShowLogFlags);
            }
        }

        /// <summary>
        /// Return the font of the setting file if it is usable, or fallback to the system default monospaced font.
        /// Every font which had to be skipped is recorded in <see cref="ReadLogs"/>.
        /// </summary>
        /// <param name="savedFontName">Font name from the setting file. Null if there is none.</param>
        private FontFamily ResolveMonospacedFontFamily(string? savedFontName, FontWeight fontWeight)
        {
            FontHelper.FontError? savedFontError = null;
            if (!string.IsNullOrWhiteSpace(savedFontName) && FontHelper.IsFontUsable(savedFontName, fontWeight, out savedFontError))
                return new FontFamily(savedFontName);

            List<FontHelper.FontError> defaultFontErrors = [];
            FontFamily fallback = FontHelper.DefaultMonospacedFontInfo(defaultFontErrors).FontFamily;

            if (savedFontError != null)
            {
                _unusableMonospacedFontName = savedFontName;
                ReadLogs.Add(new LogInfo(LogState.Warning, $"The configured monospaced font [{savedFontName}] is not usable, falling back to [{fallback.Source}] for this session. {savedFontError}"));
            }
            foreach (FontHelper.FontError error in defaultFontErrors)
            {
                // Do not report the same font twice
                if (!error.FontName.Equals(savedFontError?.FontName, StringComparison.OrdinalIgnoreCase))
                    ReadLogs.Add(new LogInfo(LogState.Warning, $"The Default monospaced font [{error.FontName}] is not usable, falling back to [{fallback.Source}]. {error}"));
            }
            return fallback;
        }

        /// <summary>
        /// Return the font name to write to the setting file.
        /// While a fallback is in use, this is the font the user originally set, as it may become usable again
        /// (e.g. temporary font issue, or PEBakery being run from a drive that moves between machines).
        /// </summary>
        private string GetMonospacedFontNameToSave()
        {
            // Compare by reference: if the user explicitly chose a font (even the same one as the fallback), it is a new instance.
            if (_unusableMonospacedFontName != null && ReferenceEquals(Interface.MonospacedFont, _fallbackMonospacedFont))
                return _unusableMonospacedFontName;
            return Interface.MonospacedFont.FontFamily.Source;
        }

        public void WriteToFile()
        {
            static string WriteColor(Color c) => $"{c.R}, {c.G}, {c.B}";

            IniKey[] keys =
            [
                // Project
                new IniKey(ProjectSetting.SectionName, nameof(Project.DefaultProject), Project.DefaultProject), // String
                // General
                new IniKey(GeneralSetting.SectionName, nameof(General.OptimizeCode), General.OptimizeCode.ToString()), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.ShowLogAfterBuild), General.ShowLogAfterBuild.ToString()), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.StopBuildOnError), General.StopBuildOnError.ToString()), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.EnableSystemLogAlarmBadge), General.EnableSystemLogAlarmBadge.ToString()), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.EnableLongFilePath), General.EnableLongFilePath.ToString()), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.EnableUpdateServerManagement), General.EnableUpdateServerManagement.ToString()), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.UseCustomUserAgent), General.UseCustomUserAgent.ToString()), // Boolean
                new IniKey(GeneralSetting.SectionName, nameof(General.CustomUserAgent), General.CustomUserAgent), // String
                // Interface
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.UseCustomTitle), Interface.UseCustomTitle.ToString()), // Boolean
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.CustomTitle), Interface.CustomTitle), // String
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.UseCustomEditor), Interface.UseCustomEditor.ToString()), // Boolean
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.CustomEditorPath), Interface.CustomEditorPath), // String
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MonospacedFontFamily), GetMonospacedFontNameToSave()),
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MonospacedFontWeight), Interface.MonospacedFont.FontWeight.ToString()),
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MonospacedFontSize), Interface.MonospacedFont.PointSize.ToString()),
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.ScaleFactor), Interface.ScaleFactor.ToString(CultureInfo.InvariantCulture)), // Integer
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.DisplayShellExecuteConOut), Interface.DisplayShellExecuteConOut.ToString()), // Boolean
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.InterfaceSize), ((int)Interface.InterfaceSize).ToString()), // Integer
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainWindowTop), Interface.MainWindowTop.ToString()), // Integer
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainWindowLeft), Interface.MainWindowLeft.ToString()), // Integer
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainWindowWidth), Interface.MainWindowWidth.ToString()), // Integer
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainWindowHeight), Interface.MainWindowHeight.ToString()), // Integer
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainTreeViewWidth), Interface.MainTreeViewWidth.ToString()), // Integer
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainTreeSelectedScript), Interface.MainTreeSelectedScript), // String
                new IniKey(InterfaceSetting.SectionName, nameof(Interface.MainTreeExpandedNodes),  Interface.MainTreeExpandedNodes),  // String
                // Theme
                new IniKey(ThemeSetting.SectionName, nameof(Theme.ThemeType), Theme.ThemeType.ToString()), // String
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTopPanelBackground), WriteColor(Theme.CustomTopPanelBackground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTopPanelForeground), WriteColor(Theme.CustomTopPanelForeground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTopPanelIssueAlarmButton), WriteColor(Theme.CustomTopPanelIssueAlarmButton)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTopPanelIssueAlarmBadge), WriteColor(Theme.CustomTopPanelIssueAlarmBadge)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTreePanelBackground), WriteColor(Theme.CustomTreePanelBackground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTreePanelForeground), WriteColor(Theme.CustomTreePanelForeground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomTreePanelHighlight), WriteColor(Theme.CustomTreePanelHighlight)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomScriptPanelBackground), WriteColor(Theme.CustomScriptPanelBackground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomScriptPanelForeground), WriteColor(Theme.CustomScriptPanelForeground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomStatusBarBackground), WriteColor(Theme.CustomStatusBarBackground)), // Color
                new IniKey(ThemeSetting.SectionName, nameof(Theme.CustomStatusBarForeground), WriteColor(Theme.CustomStatusBarForeground)), // Color
                // Script
                new IniKey(ScriptSetting.SectionName, nameof(Script.EnableCache), Script.EnableCache.ToString()), // Boolean
                new IniKey(ScriptSetting.SectionName, nameof(Script.AutoSyntaxCheck), Script.AutoSyntaxCheck.ToString()), // Boolean
                // Log
                new IniKey(LogSetting.SectionName, nameof(Log.DebugLevel), ((int)Log.DebugLevel).ToString()), // Integer
                new IniKey(LogSetting.SectionName, nameof(Log.DeferredLogging), Log.DeferredLogging.ToString()), // Boolean
                new IniKey(LogSetting.SectionName, nameof(Log.MinifyHtmlExport), Log.MinifyHtmlExport.ToString()), // Boolean
                // LogViewer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.LogWindowWidth), LogViewer.LogWindowWidth.ToString()), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.LogWindowHeight), LogViewer.LogWindowHeight.ToString()), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogTimeVisible), LogViewer.BuildFullLogTimeVisible.ToString()), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogTimeWidth), LogViewer.BuildFullLogTimeWidth.ToString()), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogScriptOriginVisible), LogViewer.BuildFullLogScriptOriginVisible.ToString()), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogScriptOriginWidth), LogViewer.BuildFullLogScriptOriginWidth.ToString()), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogDepthVisible), LogViewer.BuildFullLogDepthVisible.ToString()), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogDepthWidth), LogViewer.BuildFullLogDepthWidth.ToString()), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogStateVisible), LogViewer.BuildFullLogStateVisible.ToString()), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogStateWidth), LogViewer.BuildFullLogStateWidth.ToString()), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogFlagsVisible), LogViewer.BuildFullLogFlagsVisible.ToString()), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogFlagsWidth), LogViewer.BuildFullLogFlagsWidth.ToString()), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogMessageVisible), LogViewer.BuildFullLogMessageVisible.ToString()), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogMessageWidth), LogViewer.BuildFullLogMessageWidth.ToString()), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogRawCodeVisible), LogViewer.BuildFullLogRawCodeVisible.ToString()), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogRawCodeWidth), LogViewer.BuildFullLogRawCodeWidth.ToString()), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogLineNumberVisible), LogViewer.BuildFullLogLineNumberVisible.ToString()), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.BuildFullLogLineNumberWidth), LogViewer.BuildFullLogLineNumberWidth.ToString()), // Integer
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.LogExportFileFormat), LogViewer.LogExportFileFormat.ToString()), // Enum
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.LogExportBuildIncludeComments), LogViewer.LogExportBuildIncludeComments.ToString()), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.LogExportBuildIncludeMacros), LogViewer.LogExportBuildIncludeMacros.ToString()), // Boolean
                new IniKey(LogViewerSetting.SectionName, nameof(LogViewer.LogExportBuildShowLogFlags), LogViewer.LogExportBuildShowLogFlags.ToString()), // Boolean
            ];
            IniReadWriter.WriteKeys(_settingFile, keys);
        }
        #endregion
    }
    #endregion

    #region SettingDictParser
    public static class SettingDictParser
    {
        public static string ParseString(Dictionary<string, string?> dict, string key, string defaultValue)
        {
            return SilentDictParser.ParseStringNullable(dict, key, defaultValue);
        }

        public static string ParseString(Dictionary<string, string?> dict, string primaryKey, IReadOnlyList<string> fallbackKeys, string defaultValue)
        {
            return SilentDictParser.ParseStringNullable(dict, primaryKey, fallbackKeys, defaultValue);
        }

        public static bool ParseBoolean(Dictionary<string, string?> dict, string section, string key, bool defaultValue)
        {
            
            bool val = SilentDictParser.ParseBooleanNullable(dict, key, defaultValue, out bool incorrectValue);
            if (incorrectValue)
                Global.Logger.SystemWrite(new LogInfo(LogState.Error, $"Setting [{section}.{key}] has incorrect value: {(dict.TryGetValue(key, out string? valStr) ? valStr : string.Empty)}"));
            return val;
        }

        public static bool ParseBoolean(Dictionary<string, string?> dict, string section, string primaryKey, IReadOnlyList<string> fallbackKeys, bool defaultValue)
        {
            bool val = SilentDictParser.ParseBooleanNullable(dict, primaryKey, fallbackKeys, defaultValue, out bool incorrectValue);
            if (incorrectValue)
                Global.Logger.SystemWrite(new LogInfo(LogState.Error, $"Setting [{section}.{primaryKey}] has incorrect value: {(dict.TryGetValue(primaryKey, out string? valStr) ? valStr : string.Empty)}"));
            return val;
        }

        public static int ParseInteger(Dictionary<string, string?> dict, string section, string key, int defaultValue, int? min, int? max)
        {
            int val = SilentDictParser.ParseIntegerWithinRangeNullable(dict, key, defaultValue, min, max, out bool incorrectValue);
            if (incorrectValue)
            {
                string msg = $"Setting [{section}.{key}] has incorrect value: {(dict.TryGetValue(key, out string? valStr) ? valStr : string.Empty)}";
                if (min is int minVal && val == minVal)
                    msg += $" (Requires [{minVal} <= val])";
                if (max is int maxVal && val == maxVal)
                    msg += $" (Requires [val <= {maxVal}])";
                Global.Logger.SystemWrite(new LogInfo(LogState.Error, msg));
            }
            return val;
        }

        public static int ParseInteger(Dictionary<string, string?> dict, string section, string primaryKey, IReadOnlyList<string> fallbackKeys, int defaultValue, int? min, int? max)
        {
            int val = SilentDictParser.ParseIntegerWithinRangeNullable(dict, primaryKey, fallbackKeys, defaultValue, min, max, out bool incorrectValue);
            if (incorrectValue)
            {
                string msg = $"Setting [{section}.{primaryKey}] has incorrect value: {(dict.TryGetValue(primaryKey, out string? valStr) ? valStr : string.Empty)}";
                if (min is int minVal && val == minVal)
                    msg += $" (Requires [{minVal} <= val])";
                if (max is int maxVal && val == maxVal)
                    msg += $" (Requires [val <= {maxVal}])";
                Global.Logger.SystemWrite(new LogInfo(LogState.Error, msg));
            }
            return val;
        }

        public static TEnum ParseStrEnum<TEnum>(Dictionary<string, string?> dict, string section, string key, TEnum defaultValue)
            where TEnum : struct, Enum
        {
            TEnum val = SilentDictParser.ParseStrEnumNullable(dict, key, defaultValue, out bool incorrectValue);
            if (incorrectValue)
                Global.Logger.SystemWrite(new LogInfo(LogState.Error, $"Setting [{section}.{key}] has incorrect value: {(dict.TryGetValue(key, out string? valStr) ? valStr : string.Empty)}"));
            return val;
        }

        public static TEnum ParseStrEnum<TEnum>(Dictionary<string, string?> dict, string section, string primaryKey, IReadOnlyList<string> fallbackKeys, TEnum defaultValue)
            where TEnum : struct, Enum
        {
            TEnum val = SilentDictParser.ParseStrEnumNullable(dict, primaryKey, fallbackKeys, defaultValue, out bool incorrectValue);
            if (incorrectValue)
                Global.Logger.SystemWrite(new LogInfo(LogState.Error, $"Setting [{section}.{primaryKey}] has incorrect value: {(dict.TryGetValue(primaryKey, out string? valStr) ? valStr : string.Empty)}"));
            return val;
        }

        public static TEnum ParseIntEnum<TEnum>(Dictionary<string, string?> dict, string section, string key, TEnum defaultValue)
            where TEnum : Enum
        {
            TEnum val = SilentDictParser.ParseIntEnumNullable(dict, key, defaultValue, out bool incorrectValue);
            if (incorrectValue)
                Global.Logger.SystemWrite(new LogInfo(LogState.Error, $"Setting [{section}.{key}] has incorrect value: {(dict.TryGetValue(key, out string? valStr) ? valStr : string.Empty)}"));
            return val;
        }

        public static TEnum ParseIntEnum<TEnum>(Dictionary<string, string?> dict, string section, string primaryKey, IReadOnlyList<string> fallbackKeys, TEnum defaultValue)
            where TEnum : Enum
        {
            TEnum val = SilentDictParser.ParseIntEnumNullable(dict, primaryKey, defaultValue, out bool incorrectValue);
            if (incorrectValue)
                Global.Logger.SystemWrite(new LogInfo(LogState.Error, $"Setting [{section}.{primaryKey}] has incorrect value: {(dict.TryGetValue(primaryKey, out string? valStr) ? valStr : string.Empty)}"));
            return val;
        }

        public static Color ParseColor(Dictionary<string, string?> dict, string section, string key, Color defaultValue)
        {
            Color val = SilentDictParser.ParseColorNullable(dict, key, defaultValue, out bool incorrectValue);
            if (incorrectValue)
                Global.Logger.SystemWrite(new LogInfo(LogState.Error, $"Setting [{section}.{key}] has incorrect value: {(dict.TryGetValue(key, out string? valStr) ? valStr : string.Empty)}"));
            return val;
        }

        public static Color ParseColor(Dictionary<string, string?> dict, string section, string primaryKey, IReadOnlyList<string> fallbackKeys, Color defaultValue)
        {
            Color val = SilentDictParser.ParseColorNullable(dict, primaryKey, fallbackKeys, defaultValue, out bool incorrectValue);
            if (incorrectValue)
                Global.Logger.SystemWrite(new LogInfo(LogState.Error, $"Setting [{section}.{primaryKey}] has incorrect value: {(dict.TryGetValue(primaryKey, out string? valStr) ? valStr : string.Empty)}"));
            return val;
        }
    }
    #endregion
}
