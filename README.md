# SAP RFC .NET 8.0 调用示例

[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/download)
[![SAP NCo](https://img.shields.io/badge/SAP%20NCo-3.1.6.0-orange.svg)](https://support.sap.com/en/product/connectors/msnet.html)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

一个基于 .NET 8.0 的 SAP RFC（Remote Function Call）接口调用示例项目，展示如何使用 SAP .NET Connector 3.1.6.0 与 SAP 系统进行交互。

## ✨ 特性

- 🚀 **现代化框架**：基于 .NET 8.0，支持跨平台
- 📦 **SAP NCo 3.1.6.0**：使用最新版本的 SAP .NET Connector
- 📊 **美观的表格输出**：使用 Spectre.Console 实现专业的数据展示
- 📝 **完善的日志记录**：集成 Serilog，支持按天分割、自动清理
- 🎯 **元数据驱动**：通过 Description 特性自动生成表格列名和标题
- 🔧 **灵活配置**：支持配置文件管理连接参数和日志设置

## 📋 目录

- [功能展示](#功能展示)
- [环境要求](#环境要求)
- [快速开始](#快速开始)
- [项目结构](#项目结构)
- [配置说明](#配置说明)
- [SAP 接口说明](#sap-接口说明)
- [开发指南](#开发指南)

## 🎬 功能展示

### 1. 物料数据查询
查询 SAP 系统中的物料主数据，包括物料号、描述、工厂、类型等信息。

### 2. 供应商数据查询
获取供应商基本信息，支持按创建日期和公司代码筛选。

### 3. 采购订单查询
查询采购订单主表和明细表，支持复杂的主从结构展示。

### 4. 客户信息查询
获取客户主数据，包括业务员信息。

## 🔧 环境要求

- **.NET SDK**: 8.0 或更高版本
- **SAP .NET Connector**: 3.1.6.0 (64-bit)
- **操作系统**: Windows / Linux / macOS
- **平台**: x64

### SAP NCo 依赖文件

项目需要以下 SAP NCo 库文件（放置在 `lib` 目录）：

```
lib/
├── sapnco.dll              # SAP NCo 主程序集
├── sapnco_utils.dll        # SAP NCo 工具程序集
├── cpc4n.dll              # C++ 运行时库
└── ijwhost.dll            # .NET 互操作主机
```

> **注意**：SAP .NET Connector 需要从 SAP Service Marketplace 下载，需要有效的 SAP S-User 账号。

## 🚀 快速开始

### 1. 克隆项目

```bash

cd SAP_RFC
```

### 2. 配置 SAP 连接

编辑 `appsettings.json` 文件，配置您的 SAP 连接参数：

```json
{
  "SapConnection": {
    "AppServerHost": "your-sap-server",
    "SystemNumber": "00",
    "Client": "200",
    "User": "your-username",
    "Password": "your-password",
    "Language": "ZH",
    "PoolSize": "5",
    "MaxPoolSize": "10",
    "IdleTimeout": "600"
  }
}
```

### 3. 编译项目

```bash
dotnet build -c Release
```

### 4. 运行项目

```bash
dotnet run
```

## 📁 项目结构

```
SAP_RFC/
├── Attributes/              # 自定义特性
│   └── TableColumnAttribute.cs
├── Config/                  # 配置相关
│   ├── LoggingConfig.cs    # 日志配置
│   └── SapRfcConfig.cs     # SAP 连接配置
├── Helpers/                 # 辅助类
│   ├── SapHelper.cs        # SAP 接口调用助手
│   └── TableHelper.cs      # 表格渲染助手
├── Models/                  # 数据模型
│   ├── CustomerData.cs     # 客户数据模型
│   ├── MaterialData.cs     # 物料数据模型
│   ├── PurchaseOrderData.cs # 采购订单模型
│   └── SupplierData.cs     # 供应商数据模型
├── lib/                     # SAP NCo 库文件
├── logs/                    # 日志文件（自动生成）
├── appsettings.json        # 配置文件
├── Program.cs              # 主程序
└── SapRfcExample.csproj    # 项目文件
```

## ⚙️ 配置说明

### appsettings.json

```json
{
  "SapConnection": {
    "AppServerHost": "SAP服务器地址",
    "SystemNumber": "系统编号",
    "Client": "客户端编号",
    "User": "用户名",
    "Password": "密码",
    "Language": "语言(ZH/EN)",
    "PoolSize": "连接池大小",
    "MaxPoolSize": "最大连接池大小",
    "IdleTimeout": "空闲超时时间(秒)"
  },
  "Serilog": {
    "MinimumLevel": "Information",
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/sap-rfc-.log",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 7,
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      }
    ]
  }
}
```

### 日志配置说明

- **按天滚动**：每天自动创建新的日志文件
- **自动清理**：保留最近 7 天的日志
- **双端输出**：同时输出到控制台和文件

## 📡 SAP 接口说明

### 1. 物料数据接口 (ZFI_MM_MATERIAL)

**功能**：查询物料主数据

**输入参数**：
- `IV_DATE` - 查询日期 (格式: YYYYMMDD)

**返回字段**：
- MATNR - 物料号
- MAKTX - 物料描述
- WERKS - 工厂
- MTART - 物料类型
- MEINS - 计量单位
- BRGEW - 毛重
- NTGEW - 净重

### 2. 供应商数据接口 (ZFI_MM_LIFNR)

**功能**：查询供应商主数据

**输入参数**：
- `IV_ERDAT` - 创建日期 (格式: YYYYMMDD)
- `IV_BUKRS` - 公司代码 (可选)

**返回字段**：
- LIFNR - 供应商账号
- NAME1 - 供应商名称
- BUKRS - 公司代码
- EKORG - 采购组织
- LOEVM - 删除标志
- SPERR - 记账冻结
- SPERM - 采购冻结

### 3. 采购订单接口 (ZFI_MM_EKKO)

**功能**：查询采购订单数据

**输入参数**：
- `IV_AEDAT` - 创建日期 (格式: YYYYMMDD)
- `IV_BUKRS` - 公司代码

**返回数据**：
- 订单头信息
- 订单明细行信息

### 4. 客户信息接口 (ZFI_SD_KNA1)

**功能**：查询客户主数据

**输入参数**：
- `IV_ERDAT` - 创建日期 (格式: YYYYMMDD)
- `IV_VKORG` - 销售组织 (可选)

**返回字段**：
- KUNNR - 客户编号
- NAME1 - 客户名称
- KUNN2 - 业务员编码
- NAME2 - 业务员名称
- UDATE - 修改时间
- LOEVM - 删除标志

## 💻 开发指南

### 添加新的数据模型

1. 在 `Models` 目录创建新的模型类
2. 为类添加 `[Description("显示名称")]` 特性
3. 为需要显示的属性添加 `[TableColumn]` 特性

```csharp
[Description("订单数据")]
public class OrderData
{
    [Description("订单号")]
    [TableColumn(Order = 1, Alignment = Justify.Center)]
    public string OrderNo { get; set; }
    
    [Description("订单金额")]
    [TableColumn(Order = 2, Alignment = Justify.Right)]
    public string Amount { get; set; }
}
```

### 调用 SAP 接口

在 `SapHelper.cs` 中添加新的方法：

```csharp
public static List<OrderData> GetOrders(string date)
{
    EnsureConfigured();
    var orders = new List<OrderData>();
    
    try
    {
        Log.Information("调用SAP接口 Z_GET_ORDERS，参数日期: {Date}", date);
        var destination = RfcDestinationManager.GetDestination(DESTINATION_NAME);
        var function = destination.Repository.CreateFunction("Z_GET_ORDERS");
        
        function.SetValue("IV_DATE", date);
        function.Invoke(destination);
        
        var table = function.GetTable("ET_ORDERS");
        for (int i = 0; i < table.RowCount; i++)
        {
            table.CurrentIndex = i;
            orders.Add(new OrderData
            {
                OrderNo = table.GetString("ORDER_NO"),
                Amount = table.GetString("AMOUNT")
            });
        }
        
        Log.Information("SAP接口调用成功，返回 {Count} 条记录", orders.Count);
    }
    catch (Exception ex)
    {
        Log.Error(ex, "调用SAP接口失败");
        throw;
    }
    
    return orders;
}
```

### 显示数据

使用统一的显示方法：

```csharp
var orders = SapHelper.GetOrders("20240101");
TableHelper.DisplayData(orders);
```

## 🎨 输出效果

程序使用 Spectre.Console 实现专业的表格输出：

```
╔═══════════════════════════╗
║                           ║
║ SAP RFC 接口调用示例程序  ║
║ 函数名称: ZFI_MM_MATERIAL ║
║ 表名称: I_ZMATERIAL       ║
║                           ║
╚═══════════════════════════╝

── 物料数据列表 ──────────────────────────────
┌──────────┬────────────────┬──────┬──────────┐
│  物料号  │ 物料描述       │ 工厂 │ 物料类型 │
├──────────┼────────────────┼──────┼──────────┤
│ 10000542 │ 片碱           │ 3311 │   Z001   │
│ 10001872 │ 白土           │ 3310 │   Z001   │
└──────────┴────────────────┴──────┴──────────┘
总计: 44 条记录
```

## 📝 依赖包

- **SAP .NET Connector**: 3.1.6.0 (本地引用)
- **Serilog**: 4.2.0 - 日志框架
- **Serilog.Sinks.Console**: 6.0.0 - 控制台输出
- **Serilog.Sinks.File**: 6.0.0 - 文件输出
- **Serilog.Settings.Configuration**: 8.0.4 - 配置支持
- **Spectre.Console**: 0.49.1 - 终端UI库
- **Newtonsoft.Json**: 13.0.3 - JSON 处理
- **Microsoft.Extensions.Configuration**: 8.0.0 - 配置管理
- **Microsoft.Extensions.Configuration.Json**: 8.0.1 - JSON 配置


⭐ 如果这个项目对您有帮助，请给一个 Star！
