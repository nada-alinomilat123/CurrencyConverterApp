using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverterApp.Models;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Services
{
public class CurrencyArchive
    {
        public DailyRates Latest
        {
            get
            {
                if (Days.Count == 0) return null;
                return Days.Values[Days.Count - 1];
            }
        }

        public SortedList<DateTime, DailyRates> Days { get; } = new SortedList<DateTime, DailyRates>();

            public void AddDay(DailyRates day)
            {

            Days[day.Date] = day;
            }
           public void LoadFolder(string folderPath)
        {
            string[] files = Directory.GetFiles(folderPath, "*.json");
            foreach (string file in files)
            {
                DailyRates day = CurrencyRateLoader.Load(file);
                AddDay(day);
            }
        }
    }
    }

