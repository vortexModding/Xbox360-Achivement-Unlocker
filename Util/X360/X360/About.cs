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
using System.Runtime.CompilerServices;
using System.Web;
using System.IO;
using System.Net;
using System.Reflection;
using System.Windows.Forms;
using X360.IO;

namespace X360
{
    /// <summary>
    /// Object to handle updates
    /// </summary>
    public sealed class UpdateReturn
    {
        [CompilerGenerated]
        internal string newvers = "";
        [CompilerGenerated]
        internal string link = "";
        [CompilerGenerated]
        internal bool reachedserver = false;
        [CompilerGenerated]
        internal bool needsup = false;
        [CompilerGenerated]
        internal string notes = "";

        /// <summary>
        /// New Version String
        /// </summary>
        public string NewVersion { get { return newvers; } }
        /// <summary>
        /// Download Link (if applicable)
        /// </summary>
        public string DownloadLink { get { return link; } }
        /// <summary>
        /// Able to locate server
        /// </summary>
        public bool ServerReached { get { return reachedserver; } }
        /// <summary>
        /// Update needed
        /// </summary>
        public bool NeedsUpdate { get { return needsup; } }
        /// <summary>
        /// Notes on the update (if applicable)
        /// </summary>
        public string UpdateNotes { get { return notes; } }

        internal UpdateReturn() { }
    }
    
    /// <summary>
    /// Object to hold information about this library
    /// </summary>
    public static class XAbout
    {
        /// <summary></summary>
        /// <summary></summary>
        public static string Build { get { return Assembly.GetExecutingAssembly().GetName().Version.ToString(); } }

    }
}