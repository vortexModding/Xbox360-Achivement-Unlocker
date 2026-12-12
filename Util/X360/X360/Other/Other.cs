// NOTE This class is protected under GPL License as well as terms and conditions.
/* */ // Most notably, you must not obfuscate/protect this code, you must include an open source
/* */ // to your project that uses this code, and you must also not make profit on it.
/* */ // For more details, access:
// *http://www.gnu.org/
// *License included in the library source
// *License located at X360.PublicResources.GPL30
// *X360.XAbout.GNUProtected for GNU and TaC (Terms and Conditions)
/* */ // You agree to these terms when you use this code.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Diagnostics;
using X360.STFS;
using X360.IO;

namespace X360.Other
{
    [DebuggerStepThrough]
    internal static class ByteArrayExtentsion
    {
        public static string HexString(this byte[] x)
        {
            return BitConverter.ToString(x).Replace("-", "");
        }
    }

    /// <summary>
    /// X360 Log
    /// </summary>
    [DebuggerStepThrough]
    public sealed class LogRecord
    {
        [CompilerGenerated]
        List<string> xLog = new List<string>();

        /// <summary>
        /// Recorded log
        /// </summary>
        public string[] Log { get { return xLog.ToArray(); } }

        /// <summary>
        /// Executed when a log is performed
        /// </summary>
        /// <param name="xLog"></param>
        public delegate void OnLog(string xLog);
        /// <summary>
        /// On the event of a log
        /// </summary>
        public event OnLog WhenLogged;
        /// <summary>
        /// Initializes a log
        /// </summary>
        public LogRecord() { Control.CheckForIllegalCrossThreadCalls = false; }

        internal void DoLog(object xInput) { DoLog((string)xInput); }

        internal void DoLog(string xInput)
        {
            if (xInput == null || xInput == "")
                return;
            string x = "(" + DateTime.Now.ToString() + ") - " + xInput;
            if (x != null)
                xLog.Add(x);
            if (WhenLogged != null)
                WhenLogged(x);
        }
    }

    /// <summary>
    /// Various Function Exceptions
    /// </summary>
    [DebuggerStepThrough]
    public static class VariousExcepts
    {
        [CompilerGenerated]
        static readonly Exception xByteInput = new Exception("Invalid input");
        /// <summary>
        /// Invalid byte input exception
        /// </summary>
        public static Exception ByteInput { get { return xByteInput; } }
    }

    /// <summary>
    /// Xbox File Types
    /// </summary>
    public enum XboxFileType
    {
        /// <summary>
        /// None
        /// </summary>
        None,
        /// <summary>
        /// Secure Transacted File System
        /// </summary>
        STFS,
        /// <summary>
        /// SVOD (Unknown Name)
        /// </summary>
        SVOD,
        /// <summary>
        /// Game Progress Data
        /// </summary>
        GPD,
        /// <summary>
        /// Game Disc File system
        /// </summary>
        GDF,
        /// <summary>
        /// Music file
        /// </summary>
        Music,
        /// <summary>
        /// File Allocation Tables for the Xbox
        /// </summary>
        FATX,
    }

    [DebuggerStepThrough]
    internal static class Constants
    {
        [CompilerGenerated]
        public const ushort FATX16End = 0xFFFF;
        [CompilerGenerated]
        public const uint STFSEnd = 0xFFFFFF;
        [CompilerGenerated]
        public const uint FATX32End = 0xFFFFFFFF;
        [CompilerGenerated]
        public static readonly uint[] BlockLevel = new uint[] { 0xAA, 0x70E4 };
        [CompilerGenerated]
        public static readonly uint[] SVODBL = new uint[] { 0xCC, 0xA1C4 };

        // For future use?
        [CompilerGenerated]
        internal static readonly byte[] _1BLKey = new byte[] { 0xDD, 0x88, 0xAD, 0x0C,
            0x9E, 0xD6, 0x69, 0xE7, 0xB5, 0x67, 0x94, 0xFB, 0x68, 0x56, 0x3E, 0xFA };
        [CompilerGenerated]
        internal static readonly byte[] XEX1Key = new byte[] { 0xA2, 0x6C, 0x10, 0xF7,
            0x1F, 0xD9, 0x35, 0xE9, 0x8B, 0x99, 0x92, 0x2C, 0xE9, 0x32, 0x15, 0x72 };
        [CompilerGenerated]
        internal static readonly byte[] XEX2Key = new byte[] { 0x20, 0xB1, 0x85, 0xA5,
            0x9D, 0x28, 0xFD, 0xC3, 0x40, 0x58, 0x3F, 0xBB, 0x08, 0x96, 0xBF, 0x91 };
    }

    /// <summary>
    /// General assembly functions
    /// </summary>
    [DebuggerStepThrough]
    public static class AssemblyFunctions
    {
        /// <summary>
        /// Grabs the name of the process that called to this library
        /// </summary>
        /// <returns></returns>
        public static string GrabParentProcessName() { try { return System.Diagnostics.Process.GetProcessById((int)(new System.Diagnostics.PerformanceCounter("Process", "Creating Process ID", System.Diagnostics.Process.GetCurrentProcess().ProcessName).NextValue())).ProcessName; } catch { return null; } }

        /// <summary>
        /// Grabs the version of the executing code that called to this library
        /// </summary>
        /// <returns></returns>
        public static string GrabCallerVersion() { return System.Reflection.Assembly.GetCallingAssembly().GetName().Version.ToString(); }
    }

    /// <summary>
    /// Various programming functions
    /// </summary>
    [DebuggerStepThrough]
    public static class VariousFunctions
    {
        /// <summary>
        /// Returns your Console ID from the System Console ID located on your console (System Info tab)
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public static long IDToConsoleID(long ID)
        {
            string xid = ID.ToString();
            xid = xid.Substring(0, xid.Length - 1);
            byte xcrc = 0;
            foreach (char x in xid)
                xcrc = (byte)((byte.Parse(x.ToString()) + xcrc) % 10);
            return (long.Parse(xid) << 4 |
                xcrc);
        }

        /// <summary>
        /// Returns your System Console ID from the Console ID (Make sure to convert to Hex)
        /// </summary>
        /// <param name="ConsoleID"></param>
        /// <returns></returns>
        public static long ConsoleIDToID(long ConsoleID)
        {
            string xid = (ConsoleID >> 4).ToString();
            byte xcrc = 0;
            foreach (char x in xid)
                xcrc = (byte)((byte.Parse(x.ToString()) + xcrc) % 10);
            return long.Parse(xid + xcrc.ToString());
        }

        /// <summary>
        /// Gets a File Filter from just a file name
        /// </summary>
        /// <param name="File"></param>
        /// <returns></returns>
        public static string GetFilter(string File)
        {
            string xReturn = "";
            for (int i = File.Length - 1; i >= 0; i--)
            {
                if (File.Substring(i, 1) == ".")
                    xReturn = File.Substring(i, File.Length - i);
            }
            for (int i = 0; i < xReturn.Length; i++)
            {
                if (xReturn.Substring(i, 1) == "/" || xReturn.Substring(i, 0) == "\\")
                    return "";
            }
            if (xReturn.Length == 0)
                return xReturn;
            return xReturn.Substring(1).ToUpper() + "|*" + xReturn;
        }

        /// <summary>
        /// Deletes all unused X360 temporary files
        /// </summary>
        /// <returns></returns>
        public static bool DeleteTempFiles()
        {
            string xpath = Path.GetTempPath() + "X360/";
            if (!Directory.Exists(xpath))
                return true;
            string[] xFolders = Directory.GetDirectories(xpath);
            foreach (string x in xFolders)
            {
                try { Directory.Delete(x, true); }
                catch { }
            }
            string[] xFiles = Directory.GetFiles(xpath);
            foreach (string x in xFiles)
                DeleteFile(x);
            return true;

        }

        /// <summary>
        /// Generates a reserved temporary file location
        /// </summary>
        /// <returns></returns>
        public static string GetTempFileLocale()
        {
            string xpath = Path.GetTempPath() + "X360/";
            if (!VariousFunctions.xCheckDirectory(xpath))
                return null;
            return xpath + GrabRandomString();
        }

        static Random rand = new Random();

        static string GrabRandomString()
        {
            byte[] buff = new byte[5];
            rand.NextBytes(buff);
            return buff.HexString() + ".tmp";
        }

        /// <summary>
        /// Attempts to delete a file
        /// </summary>
        /// <param name="xLongFileName"></param>
        /// <returns></returns>
        public static bool DeleteFile(string xLongFileName)
        {
            try { File.Delete(xLongFileName); return true; }
            catch { return false; }
        }

        /// <summary>
        /// Converts a hexidecimal string to bytes, returns nothing if error
        /// </summary>
        /// <param name="xInput"></param>
        /// <returns></returns>
        public static byte[] HexToBytes(this string xInput)
        {
            xInput = xInput.Replace(" ", "");
            xInput = xInput.Replace("-", "");
            xInput = xInput.Replace("0x", "");
            xInput = xInput.Replace("0X", "");
            if ((xInput.Length % 2) != 0)
                xInput = "0" + xInput;
            byte[] xOutput = new byte[(xInput.Length / 2)];
            try
            {
                for (int i = 0; i < xOutput.Length; i++)
                    xOutput[i] = Convert.ToByte(xInput.Substring((i * 2), 2), 16);
            }
            catch { throw VariousExcepts.ByteInput; }
            return xOutput;
        }

        /// <summary>
        /// Converts
        /// </summary>
        /// <param name="xInput"></param>
        /// <returns></returns>
        public static long BinaryToLong(string xInput)
        {
            try { return Convert.ToInt64(xInput, 2); }
            catch (Exception x) { throw x; }
        }

        /// <summary>
        /// Converts a byte array to a hexidecimal string
        /// </summary>
        /// <param name="xInput"></param>
        /// <returns></returns>
        public static string BytesToHex(byte[] xInput) { return BitConverter.ToString(xInput).Replace("-", ""); }

        /// <summary>
        /// Gets a piece of an array from a specified position and size
        /// </summary>
        /// <param name="xInput"></param>
        /// <param name="xOffset"></param>
        /// <param name="xSize"></param>
        /// <returns></returns>
        public static byte[] BytePiece(this byte[] xInput, int xOffset, int xSize)
        {
            byte[] buff = new byte[xSize];
            Array.Copy(xInput, xOffset, buff, 0, xSize);
            return buff;
        }

        /// <summary>
        /// Converts the "endianess" of a byte array
        /// </summary>
        /// <param name="xInput"></param>
        /// <returns></returns>
        public static byte[] EndianConvert(this byte[] xInput)
        {
            Array.Reverse(xInput);
            return xInput;
        }

        /// <summary>
        /// Adds a byte to the specified array
        /// </summary>
        /// <param name="xArray"></param>
        /// <param name="xAdd"></param>
        /// <returns></returns>
        public static bool ByteArrayCombine(ref byte[] xArray, byte[] xAdd)
        {
            try
            {
                List<byte> xReturn = xArray.ToList();
                xReturn.AddRange(xAdd);
                xArray = xReturn.ToArray();
                return true;
            }
            catch { return false; }
        }

        /// <summary>
        /// Moves a file
        /// </summary>
        /// <param name="Source"></param>
        /// <param name="Dest"></param>
        /// <returns></returns>
        public static bool MoveFile(string Source, string Dest)
        {
            try
            {
                DeleteFile(Dest);
                File.Move(Source, Dest);
                return true;
            }
            catch { return false; }
        }

        internal static void xSetByteArray(ref byte[] xOutput, byte[] xInput)
        {
            if (xInput.Length >= xOutput.Length)
                Array.Copy(xInput, 0, xOutput, 0, xOutput.Length);
            else Array.Copy(xInput, 0, xOutput, 0, xInput.Length);
        }

        internal static string xGetUnusedFile(string xIn)
        {
            long y = 0;
            int indx = xIn.Length - 1;
            string xadd = "";
            for (int i = 0; i < xIn.Length; i++)
            {
                if (xIn[i] == '.')
                {
                    xadd = xIn.Substring(i, xIn.Length - i);
                    xIn = xIn.Substring(0, i);
                    indx = i;
                    break;
                }
            }
            while (File.Exists(xIn + xadd))
                xIn = xIn.Substring(0, indx) + "(" + (y++).ToString() + ")";
            return xIn + xadd;
        }

        internal static bool xCheckDirectory(string xOutLocale)
        {
            // Checks for directory
            if (!Directory.Exists(xOutLocale))
            {
                // Tries and creates it, string could be 'bitchfit' for all we know
                try { Directory.CreateDirectory(xOutLocale); }
                catch { }
                if (!Directory.Exists(xOutLocale))
                    return false; // Whoops, must be bitchfit...
            }
            return true;
        }

        internal static string xExtractLegitPath(this string xin)
        {
            if (xin == null || xin == "")
                return "";
            xin = xin.Replace('\\', '/');
            if (xin[0] == '/')
                xin = xin.Substring(1, xin.Length - 1);
            if (xin[xin.Length - 1] == '/')
                xin = xin.Substring(0, xin.Length - 1);
            return xin;
        }

        internal static string xExtractName(this string xin)
        {
            int idx = xin.LastIndexOf('/');
            if (idx == -1)
                return xin;
            return xin.Substring(idx + 1, xin.Length - idx - 1);
        }

        internal static int xPathCount(this string xin) { return xin.Split(new char[] { '/' }).Length; }

        /// <summary>
        /// Checks if the name is a valid Xbox Name
        /// </summary>
        /// <param name="x">String value</param>
        /// <returns>True if valid</returns>
        public static bool IsValidXboxName(this string x)
        {
            if (x != null && x != "")
            {
                List<char> no = new List<char>();
                for (byte i = 0; i < 0x20; i++)
                    no.Add((char)i);
                // char 0x20 - 0x2D usable symbols except 0x22 and 0x2A
                no.Add((char)0x22); // '"'
                no.Add((char)0x2A); // '*'
                no.Add((char)0x2F); // '/'
                // char 0x30 - 0x39 are '0' - '9'
                no.Add((char)0x3A); // ':'
                // char 0x3B and 0x3D are usable
                no.Add((char)0x3C); // '<'
                for (byte i = 0x3E; i < 0x40; i++)
                    no.Add((char)i); // unusuable
                // 0x41 - 0x5A are A - Z, usable symbols up thru 0x60 except 0x5C
                no.Add((char)0x5C); // '\'
                // 0x61 - 0x7A are a - z, 0x7B, 0x7D, and 0x7E are usable
                no.Add((char)0x7C); // '|'
                for (byte i = 0x7F; i < 0xFF; i++)
                    no.Add((char)i);
                no.Add((char)0xFF);
                if (x.IndexOfAny(no.ToArray()) == -1)
                    return true;
            }
            throw STFSExcepts.InvalChars;
        }

        /// <summary>
        /// Grabs a location from the end user
        /// </summary>
        /// <param name="Title">Dialog Title</param>
        /// <param name="Filter">Dialog Filter</param>
        /// <param name="IsOpen">True for Open File Dialog, false for Save File Dialog</param>
        /// <returns></returns>
        public static string GetUserFileLocale(string Title, string Filter, bool IsOpen)
        {
            return GetUserFileLocale(Title, Filter, "", IsOpen);
        }

        /// <summary>
        /// Grabs a user selected file
        /// </summary>
        /// <param name="Title"></param>
        /// <param name="Filter"></param>
        /// <param name="StartingFileName"></param>
        /// <param name="IsOpen"></param>
        /// <returns></returns>
        public static string GetUserFileLocale(string Title, string Filter, string StartingFileName, bool IsOpen)
        {
            if (IsOpen)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Title = Title;
                ofd.Filter = Filter;
                if (ofd.ShowDialog() != DialogResult.OK)
                    return null;
                return ofd.FileName;
            }
            else
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Title = Title;
                sfd.Filter = Filter;
                if (sfd.ShowDialog() != DialogResult.OK)
                    return null;
                return sfd.FileName;
            }
        }

        /// <summary>
        /// Grabs a user selected folder path
        /// </summary>
        /// <param name="Description"></param>
        /// <returns></returns>
        public static string GetUserFolderLocale(string Description)
        {
            return GetUserFolderLocale(Description, "");
        }

        /// <summary>
        /// Grabs a user selected folder path with a starting folder point
        /// </summary>
        /// <param name="Description"></param>
        /// <param name="StartPath"></param>
        /// <returns></returns>
        public static string GetUserFolderLocale(string Description, string StartPath)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.Description = Description;
            if (StartPath != null && StartPath != "")
                fbd.SelectedPath = StartPath;
            if (fbd.ShowDialog() != DialogResult.OK)
                return null;
            return fbd.SelectedPath;
        }

        /// <summary>
        /// Attempts to find the type of the file
        /// </summary>
        /// <param name="FileLocale"></param>
        /// <returns></returns>
        /// 
        public static XboxFileType ReadFileTypeFilePath(string FileLocale)
        {
            DJsIO xIO = new DJsIO(FileLocale, DJFileMode.Open, true);

            try
            {
                return ReadFileType(xIO);
            }
            finally
            {
                xIO.Dispose(); // Dispose appelle déjà Close
            }

        }

        public static XboxFileType ReadFileTypeMemory(MemoryStream Buffer)
        {
            DJsIO xIO = new DJsIO(Buffer, true);
            return ReadFileType(xIO);
        }

        public static XboxFileType ReadFileType(DJsIO xIO)
        {
            if (xIO == null)
                throw new ArgumentNullException("xIO");

            long length = xIO.Length;
            if (length < sizeof(uint))
                return XboxFileType.None;

            xIO.Position = 0;
            uint signature = xIO.ReadUInt32();
            switch (signature)
            {
                case (uint)AllMagic.CON:
                case (uint)AllMagic.LIVE:
                case (uint)AllMagic.PIRS:
                    if (length >= 0x37C)
                    {
                        xIO.Position = 0x379;
                        byte[] descriptor = xIO.ReadBytes(3);
                        if (descriptor[0] == 0x24 && descriptor[1] == 0 &&
                            descriptor[2] <= 2)
                            return XboxFileType.STFS;
                        if (descriptor[0] == 0x24 && descriptor[1] == 5 &&
                            descriptor[2] == 5)
                            return XboxFileType.SVOD;
                    }
                    break;

                case (uint)AllMagic.Music:
                    return XboxFileType.Music;

                case (uint)AllMagic.XDBF:
                    return XboxFileType.GPD;

                case 0:
                    if (length >= 0x130EB0004)
                    {
                        xIO.Position = 0x130EB0000;
                        if (xIO.ReadUInt32() == (uint)AllMagic.FATX)
                            return XboxFileType.FATX;
                    }
                    break;

                case (uint)AllMagic.XSF:
                    return XboxFileType.GDF;
            }

            long[] gdfOffsets = { 0, 0x1FB20, 0x30600 };
            foreach (long offset in gdfOffsets)
            {
                if (length >= offset + GDFX.GDFMagic.XMedia.Length)
                {
                    xIO.Position = offset;
                    if (xIO.ReadBytes(GDFX.GDFMagic.XMedia.Length)
                        .SequenceEqual(GDFX.GDFMagic.XMedia))
                        return XboxFileType.GDF;
                }
            }

            if (length >= 0x7FF004)
            {
                xIO.Position = 0x7FF000;
                if (xIO.ReadUInt32() == (uint)AllMagic.FATX)
                    return XboxFileType.FATX;
            }

            if (length >= 0xFDA0000 + GDFX.GDFMagic.XMedia.Length)
            {
                xIO.Position = 0xFDA0000;
                if (xIO.ReadBytes(GDFX.GDFMagic.XMedia.Length)
                    .SequenceEqual(GDFX.GDFMagic.XMedia))
                    return XboxFileType.GDF;
            }

            if (length >= 0x130EB0004)
            {
                xIO.Position = 0x130EB0000;
                if (xIO.ReadUInt32() == (uint)AllMagic.FATX)
                    return XboxFileType.FATX;
            }

            return XboxFileType.None;
        }

        /// <summary>
        /// Grabs the response of a webpage
        /// </summary>
        /// <param name="URL"></param>
        /// <returns></returns>
        public static StreamReader GetWebPageResponse(string URL)
        {
            return new StreamReader(System.Net.WebRequest.Create(URL).GetResponse().GetResponseStream());
        }

        /// <summary>
        /// Returns a string on the friendly size of a file or disk
        /// </summary>
        /// <param name="xSize"></param>
        /// <returns></returns>
        public static string GetFriendlySize(long xSize)
        {
            double size = xSize / 1024.0;
            if (size < 1)
                return xSize.ToString("#.00") + " Bytes";
            if ((size / 1024) < 1)
                return size.ToString("#.00") + " KB";
            size /= 1024;
            if ((size / 1024) < 1)
                return size.ToString("#.00") + " MB";
            size /= 1024;
            if ((size / 1024) < 1)
                return size.ToString("#.00") + " GB";
            return (size / (double)1024.0).ToString("#.00") + " TB";
        }
    }

    /// <summary>
    /// General Time Stamps used
    /// </summary>
    [DebuggerStepThrough]
    public static class TimeStamps
    {
        /// <summary>
        /// Converts an Int64 FileTime to a DateTime
        /// </summary>
        /// <param name="xInput"></param>
        /// <returns></returns>
        public static DateTime LongToDateTime(long xInput)
        {
            try { return DateTime.FromFileTime(xInput); }
            catch { return DateTime.Now; }
        }

        /// <summary>
        /// Converts a DateTime to an Int64 FileTime
        /// </summary>
        /// <param name="xInput"></param>
        /// <returns></returns>
        public static long DateTimeToLong(DateTime xInput)
        {
            try { return xInput.ToFileTime(); }
            catch { return DateTime.Now.ToFileTime(); }
        }

        /// <summary>
        /// Converts an Int32 FatTime to a DateTime
        /// </summary>
        /// <param name="xDateTime"></param>
        /// <returns></returns>
        public static DateTime FatTimeDT(int xDateTime)
        {
            short xDate = (short)(xDateTime >> 0x10);
            short xTime = (short)(xDateTime & 0xFFFF);
            if (xDate == 0 && xTime == 0)
                return DateTime.Now;
            else
            {
                return new DateTime(
                    (((xDate & 0xFE00) >> 9) + 0x7BC),
                    ((xDate & 0x1E0) >> 5),
                    (xDate & 0x1F),
                    ((xTime & 0xF800) >> 0xB),
                    ((xTime & 0x7E0) >> 5),
                    ((xTime & 0x1F) * 2));
            }
        }

        /// <summary>
        /// Returns an all 0 DateTime
        /// </summary>
        /// <returns></returns>
        public static DateTime DateTimeZero { get { return new DateTime(0); } }

        /// <summary>
        /// Converts a DateTime to an Int32 FatTime
        /// </summary>
        /// <param name="xDateTime"></param>
        /// <returns></returns>
        public static int FatTimeInt(DateTime xDateTime)
        {
            if (xDateTime.Year < 1980)
                xDateTime = new DateTime(1980, xDateTime.Month, xDateTime.Day,
                    xDateTime.Hour, xDateTime.Minute, xDateTime.Second);
            int xTime = (((int)xDateTime.Hour << 11) | ((int)xDateTime.Minute << 5)) | ((int)xDateTime.Second >> 1);
            int xDate = ((((int)xDateTime.Year - 1980) << 9) | ((int)xDateTime.Month << 5)) | (int)xDateTime.Day;
            return ((xDate << 0x10) | xTime);
        }
    }

    /// <summary>
    /// Conversion of bytes for imaging
    /// </summary>
    [DebuggerStepThrough]
    public static class Imaging
    {
        /// <summary>
        /// Attempts to convert a byte array to an Image
        /// </summary>
        /// <param name="xBytes"></param>
        /// <returns></returns>
        public static Image BytesToImage(this byte[] xBytes)
        {
            MemoryStream xMS = new MemoryStream(xBytes);
            Image xReturn = null;
            try { xReturn = Image.FromStream(xMS); }
            catch (Exception xerror)
            { throw xerror; }
            xMS.Dispose();
            return xReturn;
        }

        /// <summary>
        /// Converts an Image to a byte array
        /// </summary>
        /// <param name="xImage"></param>
        /// <param name="xFormat"></param>
        /// <returns></returns>
        public static byte[] ImageToBytes(this Image xImage, ImageFormat xFormat)
        {
            MemoryStream xMS = new MemoryStream();
            xImage.Save(xMS, xFormat);
            byte[] xReturn = xMS.ToArray();
            xMS.Dispose();
            return xReturn;
        }
    }

    /// <summary>
    /// All headers for Xbox 360 Packages
    /// </summary>
    public enum AllMagic : uint
    {
        /// <summary>
        /// Music files
        /// </summary>
        Music = 0x464D494D,
        /// <summary>
        /// Console signed STFS
        /// </summary>
        CON = (uint)PackageMagic.CON,
        /// <summary>
        /// Xbox Live Server signed STFS
        /// </summary>
        LIVE = (uint)PackageMagic.LIVE,
        /// <summary>
        /// Xbox Development signed STFS
        /// </summary>
        PIRS = (uint)PackageMagic.PIRS,
        /// <summary>
        /// Xbox Data Base File
        /// </summary>
        XDBF = 0x58444246,
        /// <summary>
        /// Xbox FAT magic
        /// </summary>
        FATX = 0x58544146,
        /// <summary>
        /// 
        /// </summary>
        XSF = 0x5853461A,
        /// <summary>
        /// Xbox executable magic
        /// </summary>
        XEX2 = 0x58455832,
    }

    [DebuggerStepThrough]
    internal static class BitConv
    {
        // USED INTERNALLY, no size or position checks

        public static short ToInt16(byte[] value, bool BigEndian)
        {
            if (BigEndian)
                return (short)((value[0] << 8) | value[1]);
            return (short)(value[0] | (value[1] << 8));
        }

        public static ushort ToUInt16(byte[] value, bool BigEndian)
        {
            if (BigEndian)
                return (ushort)((value[0] << 8) | value[1]);
            return (ushort)(value[0] | (value[1] << 8));
        }

        public static int ToInt32(byte[] value, bool BigEndian)
        {
            if (BigEndian)
                return (value[0] << 24) | (value[1] << 16) | (value[2] << 8) | value[3];
            return value[0] | (value[1] << 8) | (value[2] << 16) | (value[3] << 24);
        }

        public static uint ToUInt32(byte[] value, bool BigEndian)
        {
            if (BigEndian)
                return ((uint)value[0] << 24) | ((uint)value[1] << 16) | ((uint)value[2] << 8) | value[3];
            return value[0] | ((uint)value[1] << 8) | ((uint)value[2] << 16) | ((uint)value[3] << 24);
        }

        public static long ToInt64(byte[] value, bool BigEndian)
        {
            return (long)ToUInt64(value, BigEndian);
        }

        public static ulong ToUInt64(byte[] value, bool BigEndian)
        {
            if (BigEndian)
            {
                return ((ulong)value[0] << 56) | ((ulong)value[1] << 48) |
                       ((ulong)value[2] << 40) | ((ulong)value[3] << 32) |
                       ((ulong)value[4] << 24) | ((ulong)value[5] << 16) |
                       ((ulong)value[6] << 8) | value[7];
            }

            return value[0] | ((ulong)value[1] << 8) | ((ulong)value[2] << 16) |
                   ((ulong)value[3] << 24) | ((ulong)value[4] << 32) |
                   ((ulong)value[5] << 40) | ((ulong)value[6] << 48) |
                   ((ulong)value[7] << 56);
        }

        public static float ToSingle(byte[] value, bool BigEndian)
        {
            byte[] buff = new byte[4];
            Array.Copy(value, buff, buff.Length);
            if (BigEndian)
                Array.Reverse(buff);

            using (MemoryStream stream = new MemoryStream(buff))
            using (BinaryReader reader = new BinaryReader(stream))
                return reader.ReadSingle();
        }

        public static double ToDouble(byte[] value, bool BigEndian)
        {
            byte[] buff = new byte[8];
            Array.Copy(value, buff, buff.Length);
            if (BigEndian)
                Array.Reverse(buff);

            using (MemoryStream stream = new MemoryStream(buff))
            using (BinaryReader reader = new BinaryReader(stream))
                return reader.ReadDouble();
        }

        public static byte[] GetBytes(short value, bool BigEndian)
        {
            if (BigEndian)
                return new byte[] { (byte)(value >> 8), (byte)value };
            return new byte[] { (byte)value, (byte)(value >> 8) };
        }

        public static byte[] GetBytes(ushort value, bool BigEndian)
        {
            if (BigEndian)
                return new byte[] { (byte)(value >> 8), (byte)value };
            return new byte[] { (byte)value, (byte)(value >> 8) };
        }

        public static byte[] GetBytes(int value, bool BigEndian)
        {
            byte[] buff = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                int shift = BigEndian ? (24 - (i * 8)) : (i * 8);
                buff[i] = (byte)(value >> shift);
            }
            return buff;
        }

        public static byte[] GetBytes(uint value, bool BigEndian)
        {
            byte[] buff = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                int shift = BigEndian ? (24 - (i * 8)) : (i * 8);
                buff[i] = (byte)(value >> shift);
            }
            return buff;
        }

        public static byte[] GetBytes(long value, bool BigEndian)
        {
            return GetBytes((ulong)value, BigEndian);
        }

        public static byte[] GetBytes(ulong value, bool BigEndian)
        {
            byte[] buff = new byte[8];
            for (int i = 0; i < 8; i++)
            {
                int shift = BigEndian ? (56 - (i * 8)) : (i * 8);
                buff[i] = (byte)(value >> shift);
            }
            return buff;
        }

        public static byte[] GetBytes(float value, bool BigEndian)
        {
            using (MemoryStream stream = new MemoryStream())
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write(value);
                byte[] buff = stream.ToArray();
                if (BigEndian)
                    Array.Reverse(buff);
                return buff;
            }
        }

        public static byte[] GetBytes(double value, bool BigEndian)
        {
            using (MemoryStream stream = new MemoryStream())
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write(value);
                byte[] buff = stream.ToArray();
                if (BigEndian)
                    Array.Reverse(buff);
                return buff;
            }
        }
    }
}