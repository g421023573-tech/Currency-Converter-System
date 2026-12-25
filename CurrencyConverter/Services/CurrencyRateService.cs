
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class CurrencyRateService
    {
        private SortedList<DateTime, CurrencyData> ratesArchive =
            new SortedList<DateTime, CurrencyData>();

        public void LoadJsonFile(string filePath)
        {
            string json = File.ReadAllText(filePath);

            CurrencyData data =
                JsonConvert.DeserializeObject<CurrencyData>(json);

            if (data == null)
                throw new Exception("ملف البيانات فارغ أو غير صالح.");

            DateTime date;

            if (!DateTime.TryParseExact(
                data.Date,
                new[] { "yyyy-MM-dd", "dd-MM-yyyy" },
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
            {
                throw new Exception("تاريخ الملف غير صحيح.");
            }

            if (data.Base != "USD")
                throw new Exception("العملة الأساسية يجب أن تكون USD.");

            if (data.Rates == null || data.Rates.Count == 0)
                throw new Exception("لا توجد أسعار عملات في الملف.");

            foreach (var rate in data.Rates)
            {
                if (rate.Value <= 0)
                    throw new Exception("يجب أن تكون أسعار العملات أكبر من صفر.");
            }

            if (!data.Rates.ContainsKey("USD") ||
                data.Rates["USD"] != 1)
            {
                throw new Exception("سعر الدولار USD يجب أن يساوي 1.");
            }

            if (ratesArchive.ContainsKey(date))
            {
                ratesArchive[date] = data;
            }
            else
            {
                ratesArchive.Add(date, data);
            }
        }

        public SortedList<DateTime, CurrencyData> GetRatesArchive()
        {
            return ratesArchive;
        }

        public void LoadInitialData()
        {
            string dataFolder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data");

            string[] files =
            {
        "2026-12-01.json",
        "2026-12-02.json",
        "2026-12-03.json",
        "2026-12-04.json",
        "2026-12-05.json"
    };

            foreach (string file in files)
            {
                string filePath = Path.Combine(dataFolder, file);

                if (File.Exists(filePath))
                {
                    LoadJsonFile(filePath);
                }
                else
                {
                    throw new FileNotFoundException(
                        "لم يتم العثور على ملف البيانات: " + file);
                }
            }
            
    }
        public decimal ConvertCurrency(
    decimal amount,
    string fromCurrency,
    string toCurrency)
        {
            if (amount < 0)
                throw new ArgumentException("المبلغ غير صالح.");

            if (ratesArchive.Count == 0)
                throw new Exception("لا توجد بيانات أسعار.");

            DateTime latestDate = ratesArchive.Keys[
                ratesArchive.Count - 1];

            var rates = ratesArchive[latestDate].Rates;

            if (!rates.ContainsKey(fromCurrency) ||
                !rates.ContainsKey(toCurrency))
            {
                throw new ArgumentException("العملة غير متوفرة.");
            }

            return amount * (rates[toCurrency] / rates[fromCurrency]);
        }
    }
}






