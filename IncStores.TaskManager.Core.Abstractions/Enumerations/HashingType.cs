namespace IncStores.TaskManager.Core.Enumerations
{
    /// <summary>
    /// An enum of hash types.
    /// </summary>
    public enum HashingType
    {
        /// <summary>
        /// Secure Hash Algorithm 1. 
        /// </summary>
        SHA1,

        /// <summary>
        /// SHA-256 has function of Secure Hash Algorithm 2.
        /// </summary>
        SHA256,

        /// <summary>
        /// Keyed-Hash Message Authentication Code using SHA1.
        /// </summary>
        HMACSHA1,

        /// <summary>
        /// Keyed-Hash Message Authentication Code using SHA256.
        /// </summary>
        HMACSHA256
    }
}
