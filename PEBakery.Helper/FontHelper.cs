/*
    Copyright (C) 2016-present Hajin Jang
    Licensed under MIT License.
 
    MIT License

    Permission is hereby granted, free of charge, to any person obtaining a copy
    of this software and associated documentation files (the "Software"), to deal
    in the Software without restriction, including without limitation the rights
    to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
    copies of the Software, and to permit persons to whom the Software is
    furnished to do so, subject to the following conditions:

    The above copyright notice and this permission notice shall be included in all
    copies or substantial portions of the Software.

    THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
    IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
    FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
    AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
    LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
    OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
    SOFTWARE.
*/

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;

// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable EnumUnderlyingTypeIsInt

namespace PEBakery.Helper
{
    #region FontHelper
    public static class FontHelper
    {
        #region (Private) Convert WPF's FontWeight to/from LogFontWeight
        private static NativeMethods.LogFontWeight ConvertToLogFontWeight(FontWeight wpfWeight)
        {
            NativeMethods.LogFontWeight enumWeight;
            if (wpfWeight == FontWeights.Thin)
                enumWeight = NativeMethods.LogFontWeight.FW_THIN;
            else if (wpfWeight == FontWeights.ExtraLight || wpfWeight == FontWeights.UltraLight)
                enumWeight = NativeMethods.LogFontWeight.FW_EXTRALIGHT;
            else if (wpfWeight == FontWeights.Light)
                enumWeight = NativeMethods.LogFontWeight.FW_LIGHT;
            else if (wpfWeight == FontWeights.Regular || wpfWeight == FontWeights.Normal)
                enumWeight = NativeMethods.LogFontWeight.FW_REGULAR;
            else if (wpfWeight == FontWeights.Medium)
                enumWeight = NativeMethods.LogFontWeight.FW_MEDIUM;
            else if (wpfWeight == FontWeights.SemiBold || wpfWeight == FontWeights.DemiBold)
                enumWeight = NativeMethods.LogFontWeight.FW_SEMIBOLD;
            else if (wpfWeight == FontWeights.Bold)
                enumWeight = NativeMethods.LogFontWeight.FW_BOLD;
            else if (wpfWeight == FontWeights.ExtraBold || wpfWeight == FontWeights.UltraBold)
                enumWeight = NativeMethods.LogFontWeight.FW_EXTRABOLD;
            else if (wpfWeight == FontWeights.Heavy || wpfWeight == FontWeights.Black)
                enumWeight = NativeMethods.LogFontWeight.FW_HEAVY;
            else
                enumWeight = NativeMethods.LogFontWeight.FW_REGULAR;
            return enumWeight;
        }

        private static FontWeight ConvertToWpfFontWeight(NativeMethods.LogFontWeight enumWeight)
        {
            FontWeight wpfWeight;
            switch (enumWeight)
            {
                case NativeMethods.LogFontWeight.FW_THIN:
                    wpfWeight = FontWeights.Thin;
                    break;
                case NativeMethods.LogFontWeight.FW_EXTRALIGHT:
                    wpfWeight = FontWeights.ExtraLight;
                    break;
                case NativeMethods.LogFontWeight.FW_LIGHT:
                    wpfWeight = FontWeights.Light;
                    break;
                case NativeMethods.LogFontWeight.FW_REGULAR:
                    wpfWeight = FontWeights.Regular;
                    break;
                case NativeMethods.LogFontWeight.FW_MEDIUM:
                    wpfWeight = FontWeights.Medium;
                    break;
                case NativeMethods.LogFontWeight.FW_SEMIBOLD:
                    wpfWeight = FontWeights.SemiBold;
                    break;
                case NativeMethods.LogFontWeight.FW_BOLD:
                    wpfWeight = FontWeights.Bold;
                    break;
                case NativeMethods.LogFontWeight.FW_EXTRABOLD:
                    wpfWeight = FontWeights.ExtraBold;
                    break;
                case NativeMethods.LogFontWeight.FW_HEAVY:
                    wpfWeight = FontWeights.Heavy;
                    break;
                default:
                    wpfWeight = FontWeights.Regular;
                    break;
            }

            return wpfWeight;
        }
        #endregion

        #region class FontInfo
        public class FontInfo
        {
            public FontFamily FontFamily;
            public FontWeight FontWeight;
            public int PointSize; // In Point (72DPI)
            public double DeviceIndependentPixelSize => PointSize * 96 / 72f; // Device Independent Pixel (96DPI)
            /// <summary>
            /// For LOGFONT struct
            /// </summary>
            public int Win32Size => -(int)Math.Round(PointSize * 96 / 72f);

            public FontInfo(FontFamily fontFamily, FontWeight fontWeight, int fontSize)
            {
                FontFamily = fontFamily;
                FontWeight = fontWeight;
                PointSize = fontSize;
            }

            public override string ToString()
            {
                return $"{FontFamily.Source}, {PointSize}pt";
            }
        }
        #endregion

        #region class FontError
        /// <summary>
        /// Describes why a font cannot be used.
        /// </summary>
        public class FontError
        {
            public string FontName { get; }
            /// <summary>
            /// Path of the font file Windows points to. Null if it is unknown.
            /// </summary>
            public string? FontPath { get; }
            public string Reason { get; }

            public FontError(string fontName, string? fontPath, string reason)
            {
                FontName = fontName;
                FontPath = fontPath;
                Reason = reason;
            }

            public override string ToString()
            {
                return $"The font [{FontName}] could not be loaded: {Reason} (Font file: {FontPath ?? "Unknown"})";
            }
        }
        #endregion

        #region ChooseFontDialog
        /// <summary>
        /// Let the user choose a font.
        /// </summary>
        /// <returns>A new instance of the chosen font, or the given <paramref name="font"/> instance if the user canceled.</returns>
        public static FontInfo ChooseFontDialog(FontInfo font, Window window, bool useStyle = false, bool monospaced = false)
        {
            NativeMethods.LOGFONT logFont = new NativeMethods.LOGFONT
            {
                lfCharSet = NativeMethods.LogFontCharSet.DEFAULT_CHARSET,
                lfPitchAndFamily = NativeMethods.LogFontPitchAndFamily.DEFAULT_PITCH | NativeMethods.LogFontPitchAndFamily.FF_DONTCARE,
                lfFaceName = font.FontFamily.Source,
                lfWeight = ConvertToLogFontWeight(font.FontWeight),
                lfHeight = font.Win32Size,
            };
            IntPtr pLogFont = Marshal.AllocHGlobal(Marshal.SizeOf(logFont));
            Marshal.StructureToPtr(logFont, pLogFont, false);

            NativeMethods.CHOOSEFONT chosenFont = new NativeMethods.CHOOSEFONT
            {
                hwndOwner = new WindowInteropHelper(window).Handle,
                lpLogFont = pLogFont,
                Flags = NativeMethods.ChooseFontFlags.CF_SCREENFONTS |
                        NativeMethods.ChooseFontFlags.CF_FORCEFONTEXIST |
                        NativeMethods.ChooseFontFlags.CF_INITTOLOGFONTSTRUCT | // Use LOGFONT
                        NativeMethods.ChooseFontFlags.CF_SCALABLEONLY,
            };
            if (monospaced)
                chosenFont.Flags |= NativeMethods.ChooseFontFlags.CF_FIXEDPITCHONLY;
            if (useStyle)
                chosenFont.Flags |= NativeMethods.ChooseFontFlags.CF_EFFECTS;
            chosenFont.lStructSize = Marshal.SizeOf(chosenFont);

            try
            {
                if (!NativeMethods.ChooseFont(ref chosenFont))
                    return font;

                Marshal.PtrToStructure(pLogFont, logFont);
                FontFamily fontFamily = new FontFamily(logFont.lfFaceName);
                FontWeight fontWeight = ConvertToWpfFontWeight(logFont.lfWeight);
                int fontSize = -(int)Math.Round(logFont.lfHeight * 72 / 96f); // Point - 72DPI, Device Independent Pixel - 96DPI
                return new FontInfo(fontFamily, fontWeight, fontSize);
            }
            finally
            {
                Marshal.FreeHGlobal(pLogFont);
            }
        }
        #endregion

        #region ParseFontWeight
        public static FontWeight ParseFontWeight(string str)
        {
            FontWeight wpfWeight;

            if (str.Equals("Thin", StringComparison.OrdinalIgnoreCase))
                wpfWeight = FontWeights.Thin;
            else if (str.Equals("ExtraLight", StringComparison.OrdinalIgnoreCase) ||
                str.Equals("UltraLight", StringComparison.OrdinalIgnoreCase))
                wpfWeight = FontWeights.ExtraLight;
            else if (str.Equals("Light", StringComparison.OrdinalIgnoreCase))
                wpfWeight = FontWeights.Light;
            else if (str.Equals("Regular", StringComparison.OrdinalIgnoreCase) ||
                str.Equals("Normal", StringComparison.OrdinalIgnoreCase))
                wpfWeight = FontWeights.Regular;
            else if (str.Equals("Medium", StringComparison.OrdinalIgnoreCase))
                wpfWeight = FontWeights.Medium;
            else if (str.Equals("SemiBold", StringComparison.OrdinalIgnoreCase) ||
                str.Equals("DemiBold", StringComparison.OrdinalIgnoreCase))
                wpfWeight = FontWeights.SemiBold;
            else if (str.Equals("Bold", StringComparison.OrdinalIgnoreCase))
                wpfWeight = FontWeights.Bold;
            else if (str.Equals("ExtraBold", StringComparison.OrdinalIgnoreCase) ||
                str.Equals("UltraBold", StringComparison.OrdinalIgnoreCase))
                wpfWeight = FontWeights.ExtraBold;
            else if (str.Equals("Heavy", StringComparison.OrdinalIgnoreCase) ||
                str.Equals("Black", StringComparison.OrdinalIgnoreCase))
                wpfWeight = FontWeights.Heavy;
            else
                return FontWeights.Regular;

            return wpfWeight;
        }
        #endregion

        #region IsFontInstalled
        /// <summary>
        /// Is the given font is installed on system?
        /// Fontname is searched as Culture-neutral (English).
        /// </summary>
        /// <param name="fontName">Culture-neutral (English) fontname</param>
        public static bool IsFontInstalled(string fontName)
        {
            foreach (FontFamily f in Fonts.SystemFontFamilies)
            {
                // FontFamily.Source: English font name
                if (f.Source.Equals(fontName, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Is the given font is installed on system?
        /// Fontname is searched as given culture language.
        /// </summary>
        /// <param name="fontName">Culture-specific fontname</param>
        /// <param name="culture">Fontname in specific language</param>
        public static bool IsFontInstalled(string fontName, CultureInfo culture)
        {
            // Korean font "맑은 고딕" is represented as
            // en-US: Malgun Gothic
            // ko-KR: 맑은 고딕
            XmlLanguage lang = XmlLanguage.GetLanguage(culture.IetfLanguageTag);

            foreach (FontFamily f in Fonts.SystemFontFamilies)
            {
                LanguageSpecificStringDictionary dict = f.FamilyNames;
                if (dict.ContainsKey(lang))
                {
                    string cultureFontName = dict[lang];
                    if (cultureFontName.Equals(fontName, StringComparison.InvariantCultureIgnoreCase))
                        return true;
                }
            }
            return false;
        }
        #endregion

        #region IsFontUsable
        /// <summary>
        /// Can WPF actually draw text with the given font?
        /// </summary>
        /// <remarks>
        /// Windows can list a font whose file is missing, inaccessible or corrupted (e.g. a stale path left by a Microsoft Store app update).
        /// WPF throws while measuring text with such a font, which crashes the app if it happens in a layout pass.
        /// WPF silently substitutes unknown font names, so use <see cref="IsFontUsable(string, FontWeight)"/> to also check that the font is installed.
        /// </remarks>
        public static bool CanRenderFont(FontFamily fontFamily, FontWeight fontWeight)
        {
            return CanRenderFont(fontFamily, fontWeight, out _);
        }

        /// <inheritdoc cref="CanRenderFont(FontFamily, FontWeight)"/>
        /// <param name="error">Reason of the failure. Null if the font is usable.</param>
        public static bool CanRenderFont(FontFamily fontFamily, FontWeight fontWeight, [NotNullWhen(false)] out FontError? error)
        {
            error = null;
            Typeface typeface = new Typeface(fontFamily, FontStyles.Normal, fontWeight, FontStretches.Normal);
            try
            {
                FormattedText text = new FormattedText("PEBakery 0123", CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                    typeface, 12, Brushes.Black, 1.0);
                // FormattedText is lazy. Reading its width makes WPF load the font file and measure the glyphs.
                if (0 < text.Width)
                    return true;
                error = new FontError(fontFamily.Source, GetFontPath(typeface), "Text has no width.");
            }
            catch (Exception e)
            {
                // The exception type depends on why DirectWrite failed (FileNotFoundException, UnauthorizedAccessException, FileFormatException, ...).
                error = new FontError(fontFamily.Source, GetFontPath(typeface), $"{e.GetType().Name}: {e.Message}");
            }
            return false;
        }

        /// <summary>
        /// Get the path of the font file Windows points to. The file may not exist.
        /// </summary>
        /// <returns>Null if WPF cannot determine the path.</returns>
        private static string? GetFontPath(Typeface typeface)
        {
            try
            {
                return typeface.TryGetGlyphTypeface(out GlyphTypeface glyphTypeface) ? glyphTypeface.FontUri.LocalPath : null;
            }
            catch (Exception)
            {
                // A broken font can also throw here, depending on how early DirectWrite fails.
                return null;
            }
        }

        /// <summary>
        /// Is the given font installed on system, and can WPF actually draw text with it?
        /// </summary>
        /// <param name="fontName">Culture-neutral (English) fontname</param>
        /// <param name="fontWeight">Font weight to test, as each weight can be a separate font file</param>
        public static bool IsFontUsable(string fontName, FontWeight fontWeight)
        {
            return IsFontUsable(fontName, fontWeight, out _);
        }

        /// <inheritdoc cref="IsFontUsable(string, FontWeight)"/>
        /// <param name="error">Reason of the failure. Null if the font is usable.</param>
        public static bool IsFontUsable(string fontName, FontWeight fontWeight, [NotNullWhen(false)] out FontError? error)
        {
            if (!IsFontInstalled(fontName))
            {
                error = new FontError(fontName, null, "The font is not installed.");
                return false;
            }
            return CanRenderFont(new FontFamily(fontName), fontWeight, out error);
        }
        #endregion

        #region DefaultMonospaceFont
        public static string DefaultMonospacedFontName()
        {
            return DefaultMonospacedFontInfo().FontFamily.Source;
        }

        /// <param name="errors">If not null, installed fonts which were skipped because they are broken are added here.</param>
        public static FontInfo DefaultMonospacedFontInfo(ICollection<FontError>? errors = null)
        {
            // The monospace font is bundled with Windows Terminal. Glyph width is the modest.
            // https://docs.microsoft.com/en-us/windows/terminal/cascadia-code
            // https://github.com/microsoft/cascadia-code
            const string cascadiaMono = "Cascadia Mono";
            // The monospace font supports both English and Korean, and glyphs are the slimmest.
            const string d2coding = "d2coding";
            // The monospace font that is pre-installed even on Windows 7. Glyph width is the thickest.
            const string consolas = "Consolas";

            (string Name, int Size)[] candidates = [(cascadiaMono, 11), (d2coding, 12)];
            foreach ((string name, int size) in candidates)
            {
                // These fonts are optional, so a font not being installed is not an error.
                if (!IsFontInstalled(name))
                    continue;

                FontFamily family = new FontFamily(name);
                if (CanRenderFont(family, FontWeights.Regular, out FontError? error))
                    return new FontInfo(family, FontWeights.Regular, size);
                errors?.Add(error);
            }
            return new FontInfo(new FontFamily(consolas), FontWeights.Regular, 11);
        }
        #endregion
    }
    #endregion
}
