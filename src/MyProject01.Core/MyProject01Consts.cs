using MyProject01.Debugging;

namespace MyProject01
{
    public class MyProject01Consts
    {
        public const string LocalizationSourceName = "MyProject01";

        public const string ConnectionStringName = "Default";

        public const bool MultiTenancyEnabled = true;


        /// <summary>
        /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
        /// </summary>
        public static readonly string DefaultPassPhrase =
            DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "0a135f33855145f38f92445fc184b088";
    }
}
