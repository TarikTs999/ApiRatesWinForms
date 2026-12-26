using System.Text.Json;

namespace ApiRatesWinForms
{
    public class ApiTestSuite
    {
        public async Task<List<TestResult>> RunTests(string baseCurrency)
        {
            var results = new List<TestResult>();

            string url = $"{ApiConfig.BaseUrl}{baseCurrency}";

            using HttpClient client = new HttpClient();

            try
            {
                string json = await client.GetStringAsync(url);
                var data = JsonSerializer.Deserialize<ExchangeRateResponse>(json);

                // Test 1
                if (data == null)
                {
                    results.Add(new TestResult
                    {
                        TestName = "Data not null",
                        Passed = false,
                        Message = "Response data is null"
                    });
                }
                else
                {
                    results.Add(new TestResult
                    {
                        TestName = "Data not null",
                        Passed = true,
                        Message = "OK"
                    });
                }

                // Test 2
                if (data?.rates == null)
                {
                    results.Add(new TestResult
                    {
                        TestName = "Rates not null",
                        Passed = false,
                        Message = "Rates is null"
                    });
                }
                else
                {
                    results.Add(new TestResult
                    {
                        TestName = "Rates not null",
                        Passed = true,
                        Message = "OK"
                    });
                }

                // Test 3
                if (data?.rates != null && data.rates.ContainsKey("UAH"))
                {
                    results.Add(new TestResult
                    {
                        TestName = "UAH exists",
                        Passed = true,
                        Message = "OK"
                    });
                }
                else
                {
                    results.Add(new TestResult
                    {
                        TestName = "UAH exists",
                        Passed = false,
                        Message = "UAH not found"
                    });
                }

                results.Add(new TestResult
                {
                    TestName = "Result is success",
                    Passed = data?.result == "success",
                    Message = data?.result == "success" ? "OK" : $"result = {data?.result}"
                });
            }
            catch (Exception ex)
            {
                results.Add(new TestResult
                {
                    TestName = "API Call",
                    Passed = false,
                    Message = ex.Message
                });
            }

            return results;
        }
    }
}