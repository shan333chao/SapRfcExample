using Spectre.Console;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using SapRfcExample.Models;

namespace SapRfcExample.Helpers
{
    /// <summary>
    /// 表格渲染助手类
    /// </summary>
    public static class TableHelper
    {
        /// <summary>
        /// 根据Model的Description和TableColumn特性自动生成表格
        /// </summary>
        public static Table CreateTable<T>(List<T> data) where T : class
        {
            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Grey);

            var properties = typeof(T).GetProperties()
                .Where(p => p.GetCustomAttribute<TableColumnAttribute>() != null)
                .OrderBy(p => p.GetCustomAttribute<TableColumnAttribute>().Order)
                .ToList();

            // 添加列
            foreach (var prop in properties)
            {
                var description = prop.GetCustomAttribute<DescriptionAttribute>()?.Description ?? prop.Name;
                var columnAttr = prop.GetCustomAttribute<TableColumnAttribute>();
                
                var column = new TableColumn($"[cyan]{description}[/]");
                
                // 设置对齐方式
                switch (columnAttr.Alignment)
                {
                    case Justify.Left:
                        column.LeftAligned();
                        break;
                    case Justify.Center:
                        column.Centered();
                        break;
                    case Justify.Right:
                        column.RightAligned();
                        break;
                }
                
                table.AddColumn(column);
            }

            // 添加数据行
            foreach (var item in data)
            {
                var values = new List<string>();
                foreach (var prop in properties)
                {
                    var value = prop.GetValue(item)?.ToString() ?? string.Empty;
                    var columnAttr = prop.GetCustomAttribute<TableColumnAttribute>();
                    
                    // 截断长文本
                    if (value.Length > columnAttr.MaxWidth)
                    {
                        value = TruncateString(value, columnAttr.MaxWidth);
                    }
                    
                    values.Add(value);
                }
                table.AddRow(values.ToArray());
            }

            return table;
        }

        /// <summary>
        /// 获取类型的显示名称（从LDescription特性读取）
        /// </summary>
        public static string GetTypeName<T>() where T : class
        {
            var description = typeof(T).GetCustomAttribute<DescriptionAttribute>()?.Description;
            return description ?? typeof(T).Name;
        }

        /// <summary>
        /// 显示数据列表（通用方法）
        /// </summary>
        public static void DisplayData<T>(List<T> data, string customTitle = null) where T : class
        {
            if (data == null || data.Count == 0)
            {
                var typeName = customTitle ?? GetTypeName<T>();
                AnsiConsole.MarkupLine($"[yellow]未获取到任何{typeName}[/]");
                return;
            }

            var table = CreateTable(data);
            var title = customTitle ?? $"{GetTypeName<T>()}列表";

            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule($"[green]{title}[/]").LeftJustified());
            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine($"[green]总计: {data.Count} 条记录[/]");
        }

        /// <summary>
        /// 截断字符串（处理中文字符）
        /// </summary>
        private static string TruncateString(string str, int maxLength)
        {
            if (string.IsNullOrEmpty(str) || str.Length <= maxLength)
                return str;

            return str.Substring(0, maxLength);
        }
    }
}
