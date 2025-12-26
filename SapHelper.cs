using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using SAP.Middleware.Connector;
using SapRfcExample.Config;
using SapRfcExample.Models;
using Serilog;

namespace SapRfcExample
{
    /// <summary>
    /// SAP RFC 简化调用助手类
    /// </summary>
    public static class SapHelper
    {
        private static bool _isConfigured = false;
        private const string DESTINATION_NAME = "SAP_DEST";

        /// <summary>
        /// 根据日期获取物料数据
        /// </summary>
        /// <param name="date">日期，格式：yyyyMMdd，例如：20231225</param>
        public static List<MaterialData> GetMaterialsByDate(string date)
        {
            EnsureConfigured();

            var materials = new List<MaterialData>();

            try
            {
                Log.Information("调用SAP接口 ZFI_MM_MATERIAL，参数日期: {Date}", date);
                var destination = RfcDestinationManager.GetDestination(DESTINATION_NAME);
                var function = destination.Repository.CreateFunction("ZFI_MM_MATERIAL");

                // 设置日期参数
                if (!string.IsNullOrEmpty(date))
                    function.SetValue("LAEDA", date);

                // 执行
                function.Invoke(destination);

                // 获取结果
                var table = function.GetTable("I_ZMATERIAL");
                for (int i = 0; i < table.RowCount; i++)
                {
                    table.CurrentIndex = i;
                    materials.Add(new MaterialData
                    {
                        MATNR = GetString(table, "MATNR"),
                        MAKTX = GetString(table, "MAKTX"),
                        MEINS = GetString(table, "MEINS"),
                        WERKS = GetString(table, "WERKS"),
                        LVORM = GetString(table, "LVORM"),
                        ILOOS = GetString(table, "ILOOS"),
                        LAEDA = GetString(table, "LAEDA"),
                        MATKL = GetString(table, "MATKL"),
                        MTART = GetString(table, "MTART"),
                        MAXLZ = GetString(table, "MAXLZ"),
                        LZEIH = GetString(table, "LZEIH"),
                        BRGEW = GetString(table, "BRGEW"),
                        NTGEW = GetString(table, "NTGEW"),
                        DISPO = GetString(table, "DISPO")
                    });
                }
                Log.Information("SAP接口 ZFI_MM_MATERIAL 调用成功，返回 {Count} 条记录", materials.Count);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "调用SAP接口 ZFI_MM_MATERIAL 失败");
                throw;
            }

            return materials;
        }

        /// <summary>
        /// 根据创建日期获取供应商数据
        /// </summary>
        /// <param name="createDate">创建日期，格式：yyyyMMdd，例如：20231225（必填，无数据时接口会报错）</param>
        /// <param name="companyCode">公司代码，可为空</param>
        public static List<SupplierData> GetSuppliersByDate(string createDate, string companyCode = null)
        {
            EnsureConfigured();

            var suppliers = new List<SupplierData>();

            try
            {
                Log.Information("调用SAP接口 ZFI_MM_LIFNR，参数 - 创建日期: {CreateDate}, 公司代码: {CompanyCode}", createDate, companyCode ?? "无");
                var destination = RfcDestinationManager.GetDestination(DESTINATION_NAME);
                var function = destination.Repository.CreateFunction("ZFI_MM_LIFNR");

                // 设置创建日期参数（必填）
                function.SetValue("ERDAT", createDate);

                // 设置公司代码参数（可选）
                if (!string.IsNullOrEmpty(companyCode))
                    function.SetValue("BUKRS", companyCode);

                // 执行
                function.Invoke(destination);

                // 获取结果
                var table = function.GetTable("I_ZLIFNR");
                for (int i = 0; i < table.RowCount; i++)
                {
                    table.CurrentIndex = i;
                    suppliers.Add(new SupplierData
                    {
                        BUKRS = GetString(table, "BUKRS"),
                        LIFNR = GetString(table, "LIFNR"),
                        NAME1 = GetString(table, "NAME1"),
                        EKORG = GetString(table, "EKORG"),
                        BRSCH = GetString(table, "BRSCH"),
                        LOEVM = GetString(table, "LOEVM"),
                        SPERR = GetString(table, "SPERR"),
                        SPERM = GetString(table, "SPERM"),
                        SPERQ = GetString(table, "SPERQ"),
                        ZAHLS = GetString(table, "ZAHLS"),
                        UDATE = GetString(table, "UDATE"),
                        WAERS = GetString(table, "WAERS")
                    });
                }
                Log.Information("SAP接口 ZFI_MM_LIFNR 调用成功，返回 {Count} 条记录", suppliers.Count);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "调用SAP接口 ZFI_MM_LIFNR 失败");
                throw;
            }

            return suppliers;
        }

        /// <summary>
        /// 获取采购订单数据
        /// </summary>
        /// <param name="dateRange">时间范围（必填），格式：yyyyMMdd</param>
        /// <param name="companyCode">公司代码（必填）</param>
        /// <param name="supplierCode">供应商编码（可选）</param>
        /// <param name="purchaseType">采购类型（可选）</param>
        /// <param name="purchaseDoc">采购凭证号（可选）</param>
        public static List<PurchaseOrderData> GetPurchaseOrders(
            string dateRange,
            string companyCode,
            string supplierCode = null,
            string purchaseType = null,
            string purchaseDoc = null)
        {
            EnsureConfigured();

            var orders = new List<PurchaseOrderData>();

            try
            {
                var destination = RfcDestinationManager.GetDestination(DESTINATION_NAME);
                var function = destination.Repository.CreateFunction("ZFI_MM_EBELN");

                // 设置必填参数
                function.SetValue("BEDAT", dateRange);
                function.SetValue("BUKRS", companyCode);

                // 设置可选参数
                if (!string.IsNullOrEmpty(supplierCode))
                    function.SetValue("LIFNR", supplierCode);
                
                if (!string.IsNullOrEmpty(purchaseType))
                    function.SetValue("BSART", purchaseType);
                
                if (!string.IsNullOrEmpty(purchaseDoc))
                    function.SetValue("EBELN", purchaseDoc);

                // 执行
                function.Invoke(destination);

                // 获取主表
                var mainTable = function.GetTable("I_ZEBELNTT");
                // 获取明细表
                var itemTable = function.GetTable("I_ZEBELNMX");

                // 解析主表
                for (int i = 0; i < mainTable.RowCount; i++)
                {
                    mainTable.CurrentIndex = i;
                    var order = new PurchaseOrderData
                    {
                        BSART = GetString(mainTable, "BSART"),
                        EBELN = GetString(mainTable, "EBELN"),
                        LIFNR = GetString(mainTable, "LIFNR"),
                        BEDAT = GetString(mainTable, "BEDAT"),
                        EKORG = GetString(mainTable, "EKORG"),
                        EKGRP = GetString(mainTable, "EKGRP"),
                        BUKRS = GetString(mainTable, "BUKRS"),
                        ZHTH = GetString(mainTable, "ZHTH"),
                        ZHUOZ = GetString(mainTable, "ZHUOZ"),
                        ZHUOZ1 = GetString(mainTable, "ZHUOZ1"),
                        ZDDLX = GetString(mainTable, "ZDDLX"),
                        ZDDLX1 = GetString(mainTable, "ZDDLX1"),
                        ZBZNO = GetString(mainTable, "ZBZNO"),
                        ZBZTX = GetString(mainTable, "ZBZTX"),
                        Items = new List<PurchaseOrderItemData>()
                    };
                    orders.Add(order);
                }

                // 解析明细表并关联到主表
                for (int i = 0; i < itemTable.RowCount; i++)
                {
                    itemTable.CurrentIndex = i;
                    var item = new PurchaseOrderItemData
                    {
                        EBELN = GetString(itemTable, "EBELN"),
                        EBELP = GetString(itemTable, "EBELP"),
                        PSTYP = GetString(itemTable, "PSTYP"),
                        MATNR = GetString(itemTable, "MATNR"),
                        TXZ01 = GetString(itemTable, "TXZ01"),
                        MENGE = GetString(itemTable, "MENGE"),
                        MBLNR = GetString(itemTable, "MBLNR"),
                        ZEILE = GetString(itemTable, "ZEILE"),
                        MEINS = GetString(itemTable, "MEINS"),
                        EINDT = GetString(itemTable, "EINDT"),
                        NETPR = GetString(itemTable, "NETPR"),
                        PEINH = GetString(itemTable, "PEINH"),
                        MATKL = GetString(itemTable, "MATKL"),
                        WERKS = GetString(itemTable, "WERKS"),
                        LGORT = GetString(itemTable, "LGORT"),
                        CHARG = GetString(itemTable, "CHARG"),
                        AFNAM = GetString(itemTable, "AFNAM"),
                        INFNR = GetString(itemTable, "INFNR"),
                        RETPO = GetString(itemTable, "RETPO"),
                        UMSON = GetString(itemTable, "UMSON"),
                        UEBTO = GetString(itemTable, "UEBTO"),
                        UNTTO = GetString(itemTable, "UNTTO"),
                        WEPOS = GetString(itemTable, "WEPOS"),
                        ELIKZ = GetString(itemTable, "ELIKZ"),
                        REPOS = GetString(itemTable, "REPOS"),
                        WEBRE = GetString(itemTable, "WEBRE"),
                        MWSKZ = GetString(itemTable, "MWSKZ"),
                        ZDCCGJHH = GetString(itemTable, "ZDCCGJHH"),
                        ZDCCGJHHH = GetString(itemTable, "ZDCCGJHHH")
                    };

                    // 关联到对应的主表订单
                    var order = orders.Find(o => o.EBELN == item.EBELN);
                    if (order != null)
                    {
                        order.Items.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "调用SAP接口 ZFI_MM_EBELN 失败");
                throw;
            }

            return orders;
        }

        /// <summary>
        /// 获取客户信息数据
        /// </summary>
        /// <param name="updateDate">时间范围（创建时间/更新时间，必填），格式：yyyyMMdd</param>
        /// <param name="companyCode">公司代码（必填）</param>
        /// <param name="customerCode">客户编号（可选）</param>
        public static List<CustomerData> GetCustomers(
            string updateDate,
            string companyCode,
            string customerCode = null)
        {
            EnsureConfigured();

            var customers = new List<CustomerData>();

            try
            {
                var destination = RfcDestinationManager.GetDestination(DESTINATION_NAME);
                var function = destination.Repository.CreateFunction("ZFI_SD_KUNNR");

                // 设置必填参数
                function.SetValue("UDATE", updateDate);
                function.SetValue("BUKRS", companyCode);

                // 设置可选参数
                if (!string.IsNullOrEmpty(customerCode))
                    function.SetValue("KUNNR", customerCode);

                // 执行
                function.Invoke(destination);

                // 获取结果
                var table = function.GetTable("I_ZKUNNR");
                for (int i = 0; i < table.RowCount; i++)
                {
                    table.CurrentIndex = i;
                    customers.Add(new CustomerData
                    {
                        KUNNR = GetString(table, "KUNNR"),
                        NAME1 = GetString(table, "NAME1"),
                        KUNN2 = GetString(table, "KUNN2"),
                        NAME2 = GetString(table, "NAME2"),
                        UDATE = GetString(table, "UDATE"),
                        LOEVM = GetString(table, "LOEVM")
                    });
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "调用SAP接口 ZFI_SD_KUNNR 失败");
                throw;
            }

            return customers;
        }

        // 私有方法
        private static void EnsureConfigured()
        {
            if (_isConfigured) return;

            // 加载配置
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            string json = File.ReadAllText(configPath);
            var config = JsonConvert.DeserializeObject<Dictionary<string, SapConnectionSettings>>(json);
            var settings = config["SapConnection"];

            // 注册配置
            var sapConfig = new SapRfcConfig(settings);
            RfcDestinationManager.RegisterDestinationConfiguration(sapConfig);

            _isConfigured = true;
        }

        private static string GetString(IRfcTable table, string fieldName)
        {
            try
            {
                return table.GetString(fieldName)?.Trim() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
