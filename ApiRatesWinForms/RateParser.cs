using System.Text.Json;

namespace ApiRatesWinForms
{
    public static class RateParser
    {
        public static bool TryGetRate(string json, string currency,
                                      out double rate, out string error)
        {
            rate = 0;
            error = "";
            ExchangeRateResponse? data;

            try { data = JsonSerializer.Deserialize<ExchangeRateResponse>(json); }
            catch (JsonException) { error = "Некоректний JSON"; return false; }

            if (data?.rates == null) error = "Некоректна відповідь API";
            else if (data.result != "success") error = "API повернув помилку";
            else if (!data.rates.TryGetValue(currency, out rate)) error = $"{currency} відсутня";
            else if (rate <= 0) error = "Некоректний курс";

            return error == "";
        }
    }
}