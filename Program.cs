using System;
using System.Collections.Generic;
using SapRfcExample.Config;
using SapRfcExample.Helpers;
using SapRfcExample.Models;
using Serilog;
using Spectre.Console;

namespace SapRfcExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // 从配置文件初始化日志系统
            LoggingConfig.Initialize();

            try
            {
                Log.Information("========== SAP RFC 接口调用程序启动 ==========");
                PrintHeader();

                // 示例1：根据日期获取物料（传入日期参数，格式：yyyyMMdd）
                Log.Information("开始获取物料数据...");
                var materials = SapHelper.GetMaterialsByDate("20231225");
                Log.Information("成功获取 {Count} 条物料数据", materials.Count);
                TableHelper.DisplayData(materials);

                // 示例2：根据创建日期获取供应商
                Log.Information("开始获取供应商数据...");
                var suppliers = SapHelper.GetSuppliersByDate("20241125");
                Log.Information("成功获取 {Count} 条供应商数据", suppliers.Count);
                TableHelper.DisplayData(suppliers);

                // 示例3：获取采购订单
                Log.Information("开始获取采购订单数据...");
                var orders = SapHelper.GetPurchaseOrders("20231025", "3010");
                Log.Information("成功获取 {Count} 个采购订单", orders.Count);
                DisplayPurchaseOrders(orders);

                // 示例4：获取客户信息
                Log.Information("开始获取客户信息数据...");
                var customers = SapHelper.GetCustomers("20250101", "3310");
                Log.Information("成功获取 {Count} 条客户信息数据", customers.Count);
                TableHelper.DisplayData(customers);


                Log.Information("========== 程序执行完成 ==========");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "程序执行失败");
            }
            finally
            {
                Console.ReadKey();
                LoggingConfig.Close();
            }
        }

        /// <summary>
        /// 打印程序头部信息
        /// </summary>
        static void PrintHeader()
        {
            var header = new Panel(
                new Markup("[bold cyan]SAP RFC 接口调用示例程序[/]\n" +
                          "[yellow]函数名称:[/] ZFI_MM_MATERIAL\n" +
                          "[yellow]表名称:[/] I_ZMATERIAL")
            )
            .Border(BoxBorder.Double)
            .BorderColor(Color.Green)
            .Padding(1, 1);
            
            AnsiConsole.Write(header);
            AnsiConsole.WriteLine();
        }

        /// <summary>
        /// 显示采购订单数据（特殊处理：包含主从结构）
        /// </summary>
        static void DisplayPurchaseOrders(List<PurchaseOrderData> orders)
        {
            if (orders == null || orders.Count == 0)
            {
                var typeName = TableHelper.GetTypeName<PurchaseOrderData>();
                AnsiConsole.MarkupLine($"[yellow]未获取到任何{typeName}[/]");
                return;
            }

            var title = TableHelper.GetTypeName<PurchaseOrderData>() + "列表";
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule($"[green]{title}[/]").LeftJustified());
            
            foreach (var order in orders)
            {
                // 订单主信息
                var panel = new Panel(
                    new Markup($"[yellow]采购凭证号:[/] [bold]{order.EBELN}[/]  " +
                              $"[yellow]采购类型:[/] {order.BSART}  " +
                              $"[yellow]供应商:[/] {order.LIFNR}  " +
                              $"[yellow]公司代码:[/] {order.BUKRS}  " +
                              $"[yellow]订单日期:[/] {order.BEDAT}")
                )
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Blue)
                .Padding(1, 0);
                
                AnsiConsole.Write(panel);

                // 订单明细
                if (order.Items != null && order.Items.Count > 0)
                {
                    var itemTable = TableHelper.CreateTable(order.Items);
                    
                    AnsiConsole.Write(itemTable);
                    AnsiConsole.MarkupLine($"[grey]明细行数: {order.Items.Count}[/]");
                }
                else
                {
                    AnsiConsole.MarkupLine("[grey]该订单无明细数据[/]");
                }
                AnsiConsole.WriteLine();
            }

            AnsiConsole.MarkupLine($"[green]总计: {orders.Count} 个{TableHelper.GetTypeName<PurchaseOrderData>()}[/]");
        }
    }
}
