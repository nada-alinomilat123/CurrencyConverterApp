using CurrencyConverterApp.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

using System.Threading.Tasks;


namespace CurrencyConverterApp.Services
{
    internal class CurrencyRateLoader
    {
        public static DailyRates Load(string filePath)
        {
            string text = File.ReadAllText(filePath);
            JObject root = JObject.Parse(text);
            string dateText = root["date"].ToString();
            DateTime date = DateTime.ParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            string baseCurrency = root["base"].ToString();
            if (baseCurrency != "USD")
            {
                throw new InvalidDataException("العملة الأساسية يجب أن تكون USD");
            }

            Dictionary<string, decimal> rates = root["rates"].ToObject<Dictionary<string, decimal>>();
            if (rates == null || !rates.ContainsKey("USD") || rates["USD"] != 1m)
            {
                throw new InvalidDataException("يجب أن يحتوي الملف على USD بقيمة 1");
            }

            foreach (var pair in rates)
            {
                if (pair.Value <= 0)
                {
                    throw new InvalidDataException("السعر يجب أن يكون أكبر من صفر: " + pair.Key);
                }
            }

            return new DailyRates(date, rates);
        }
    }
}
