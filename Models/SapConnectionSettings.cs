namespace SapRfcExample.Models
{
    /// <summary>
    /// SAP连接配置模型
    /// </summary>
    public class SapConnectionSettings
    {
        /// <summary>
        /// 应用程序服务器地址
        /// </summary>
        public string AppServerHost { get; set; } = string.Empty;

        /// <summary>
        /// 系统实例编号
        /// </summary>
        public string SystemNumber { get; set; } = string.Empty;

        /// <summary>
        /// 客户端
        /// </summary>
        public string Client { get; set; } = string.Empty;

        /// <summary>
        /// 用户名
        /// </summary>
        public string User { get; set; } = string.Empty;

        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// 语言
        /// </summary>
        public string Language { get; set; } = "EN";

        /// <summary>
        /// 连接池大小
        /// </summary>
        public string PoolSize { get; set; } = "5";

        /// <summary>
        /// 最大连接池大小
        /// </summary>
        public string MaxPoolSize { get; set; } = "10";

        /// <summary>
        /// 空闲超时时间（秒）
        /// </summary>
        public string IdleTimeout { get; set; } = "600";
    }
}
