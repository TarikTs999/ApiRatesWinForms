using System;
using System.Collections.Generic;
using System.Text;

namespace ApiRatesWinForms
{
    public class ExchangeRateResponse
    {
        public string result { get; set; }
        public Dictionary<string, double> rates { get; set; }
    }
}
