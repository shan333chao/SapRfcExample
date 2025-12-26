using Microsoft.Extensions.Configuration;
using Serilog;
using System;
using System.IO;

namespace SapRfcExample.Config
{
    /// <summary>
    /// 日志配置加载类
    /// </summary>
    public static class LoggingConfig
    {
        /// <summary>
        /// 从配置文件初始化 Serilog
        /// </summary>
        public static void Initialize()
        {
            // 构建配置
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // 从配置文件读取 Serilog 配置
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            Log.Information("日志系统初始化完成");
        }

        /// <summary>
        /// 关闭日志系统
        /// </summary>
        public static void Close()
        {
            Log.Information("日志系统关闭");
            Log.CloseAndFlush();
        }
    }
}
