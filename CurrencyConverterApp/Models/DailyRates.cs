using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public class DailyRates
    {
        public DateTime Date { get; private set; }
        public Dictionary<string, decimal> Rates { get; private set; }
        public DailyRates(DateTime date, Dictionary<string, decimal> rates)
        {
            Date = date;
            Rates = rates;
        }
    }
}