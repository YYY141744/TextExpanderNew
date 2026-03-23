using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TextExpander
{
    public static class DateTimePlaceholder
    {
        private static readonly Dictionary<string, string> DefaultFormats = new Dictionary<string, string>
        {
            { "date", "yyyy-MM-dd" },
            { "time", "HH:mm:ss" },
            { "datetime", "yyyy-MM-dd HH:mm:ss" },
            { "timestamp", "yyyyMMddHHmmss" }
        };

        public static string ReplacePlaceholders(string input, DateTime? baseDate = null)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            DateTime now = baseDate ?? DateTime.Now;
            string result = input;

            // 匹配 %date(+/-)n% 或 %date%
            result = Regex.Replace(result, @"%(date(?:[+-]\d+)?)%", match =>
            {
                string placeholder = match.Groups[1].Value;
                return GetDateValue(placeholder, now);
            });

            // 匹配 %time%
            result = Regex.Replace(result, @"%time%", match =>
            {
                return now.ToString(DefaultFormats["time"]);
            });

            // 匹配 %datetime%
            result = Regex.Replace(result, @"%datetime%", match =>
            {
                return now.ToString(DefaultFormats["datetime"]);
            });

            // 匹配 %timestamp%
            result = Regex.Replace(result, @"%timestamp%", match =>
            {
                return now.ToString(DefaultFormats["timestamp"]);
            });

            // 匹配 %weekday% 或 %weekdaycn% (中文星期)
            result = Regex.Replace(result, @"%weekday%", match =>
            {
                return now.ToString("dddd");
            });

            result = Regex.Replace(result, @"%weekdaycn%", match =>
            {
                string[] weekdays = { "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六" };
                return weekdays[(int)now.DayOfWeek];
            });

            return result;
        }

        private static string GetDateValue(string placeholder, DateTime baseDate)
        {
            // 解析 date+1 或 date-1
            if (placeholder.Length > 4)
            {
                string op = placeholder.Substring(4, 1);
                if (op == "+" || op == "-")
                {
                    string numStr = placeholder.Substring(5);
                    if (int.TryParse(numStr, out int days))
                    {
                        if (op == "-")
                            days = -days;
                        
                        DateTime targetDate = baseDate.AddDays(days);
                        return targetDate.ToString(DefaultFormats["date"]);
                    }
                }
            }

            // 默认 %date%
            return baseDate.ToString(DefaultFormats["date"]);
        }

        public static string GetHelpText()
        {
            return @"支持的占位符：
%date%          - 当前日期 (yyyy-MM-dd)
%date+N%        - N天后的日期
%date-N%        - N天前的日期
%time%          - 当前时间 (HH:mm:ss)
%datetime%      - 当前日期时间 (yyyy-MM-dd HH:mm:ss)
%timestamp%     - 时间戳 (yyyyMMddHHmmss)
%weekday%       - 星期几 (英文)
%weekdaycn%     - 星期几 (中文)

示例：
规则：sql>select * from table where date = '%date%'
输入：sql + 空格
结果：select * from table where date = '2026-03-13'

规则：tod>to_date('%date% 00:00:00','yyyy-mm-dd hh24:mi:ss')
输入：tod + 空格
结果：to_date('2026-03-13 00:00:00','yyyy-mm-dd hh24:mi:ss')

规则：tom>明天是 %weekdaycn%（%date+1%）
输入：tom + 空格
结果：明天是 星期一（2026-03-14）";
        }
    }
}
