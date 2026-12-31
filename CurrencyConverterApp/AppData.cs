using CurrencyConverterApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp
{
  
        public static class AppData
        {
            public static CurrencyArchive Archive { get; } = new CurrencyArchive();
        }
    }

