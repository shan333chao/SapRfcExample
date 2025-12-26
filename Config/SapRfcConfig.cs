using System;
using System.Collections.Generic;
using SAP.Middleware.Connector;
using SapRfcExample.Models;

namespace SapRfcExample.Config
{
    /// <summary>
    /// SAP RFC连接配置类
    /// </summary>
    public class SapRfcConfig : IDestinationConfiguration
    {
        private readonly Dictionary<string, RfcConfigParameters> _destinations;
        private readonly SapConnectionSettings _settings;

        public SapRfcConfig(SapConnectionSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _destinations = new Dictionary<string, RfcConfigParameters>();
            InitializeDestinations();
        }

        /// <summary>
        /// 初始化SAP连接配置
        /// </summary>
        private void InitializeDestinations()
        {
            try
            {
                var parameters = new RfcConfigParameters();
                
                parameters[RfcConfigParameters.AppServerHost] = _settings.AppServerHost;
                parameters[RfcConfigParameters.SystemNumber] = _settings.SystemNumber;
                parameters[RfcConfigParameters.Client] = _settings.Client;
                parameters[RfcConfigParameters.User] = _settings.User;
                parameters[RfcConfigParameters.Password] = _settings.Password;
                parameters[RfcConfigParameters.Language] = _settings.Language;
                parameters[RfcConfigParameters.PoolSize] = _settings.PoolSize;
                parameters[RfcConfigParameters.PeakConnectionsLimit] = _settings.MaxPoolSize;
                parameters[RfcConfigParameters.ConnectionIdleTimeout] = _settings.IdleTimeout;

                _destinations.Add("SAP_DEST", parameters);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "创建 SAP RFC 连接配置失败");
                throw;
            }
        }

        public RfcConfigParameters GetParameters(string destinationName)
        {
            if (_destinations.ContainsKey(destinationName))
            {
                return _destinations[destinationName];
            }

            throw new RfcInvalidParameterException($"目标连接 '{destinationName}' 未配置");
        }

        public bool ChangeEventsSupported()
        {
            return false;
        }

        public event RfcDestinationManager.ConfigurationChangeHandler ConfigurationChanged;
    }
}
