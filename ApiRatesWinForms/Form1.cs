using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ApiRatesWinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbBase.SelectedIndex = 0; 

            this.Shown += async (s, e) => await LoadRate();

            Logger.OnLog += (message) =>
            {
                lstLog.Items.Insert(0, message);
            };
        }
       
        private async Task LoadRate()
        {
            btnGetRate.Enabled = false;
            string baseCurrency = cmbBase.Text;
            string url = $"https://open.er-api.com/v6/latest/{baseCurrency}";
            using HttpClient client = new HttpClient();

            try
            {
                lblRate.Text = "Завантаження...";
                string json = await client.GetStringAsync(url);
                var data = JsonSerializer.Deserialize<ExchangeRateResponse>(json);
                if (data == null || data.rates == null)
                {
                    lblRate.Text = "Некоректна відповідь API";
                    return;
                }
                if (data.result != "success")
                {
                    lblRate.Text = "API повернув помилку";
                    lstLog.Items.Insert(0, $"{DateTime.Now:HH:mm:ss} | API result != success");
                    return;
                }
                if (!data.rates.ContainsKey("UAH"))
                {
                    lblRate.Text = "UAH відсутня у відповіді";
                    lstLog.Items.Insert(0, $"{DateTime.Now:HH:mm:ss} | UAH not found in rates");
                    return;
                }
                double uahRate = data.rates["UAH"];
                lblRate.Text = $"1 {baseCurrency} → {uahRate:0.00} UAH";
                string time = DateTime.Now.ToString("HH:mm:ss");
                lstLog.Items.Insert(0, $"{time} | {baseCurrency} → {uahRate:0.00} UAH");
            }
            catch (Exception ex)
            {
                lblRate.Text = "Помилка";
                MessageBox.Show(ex.Message);
                string time = DateTime.Now.ToString("HH:mm:ss");
                lstLog.Items.Insert(0, $"{time} | ПОМИЛКА: {ex.Message}");
            }
            finally
            {
                btnGetRate.Enabled = true;
            }

        }

        private async void btnGetRate_Click(object sender, EventArgs e)
        {
            await LoadRate();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private async void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            await LoadRate();
            timer1.Enabled = true;
        }

        private void btnAuto_Click(object sender, EventArgs e)
        {
            timer1.Enabled = !timer1.Enabled;

            btnAuto.Text = timer1.Enabled ? "Auto: ON" : "Auto: OFF";
        }
        private void WriteTestSummary(List<TestResult> results)
        {
            int total = results.Count;
            int passed = results.Count(t => t.Passed);
            int failed = total - passed;

            string report =
                "===== TEST RUN SUMMARY =====\n" +
                $"Time: {DateTime.Now:HH:mm:ss}\n\n" +
                $"Total: {total}\n" +
                $"Passed: {passed}\n" +
                $"Failed: {failed}\n" +
                "============================\n\n";

            File.AppendAllText("test_report.txt", report);
        }
        private async void btnRunTests_Click(object sender, EventArgs e)
        {
            Logger.Log("----- RUNNING TESTS -----");

            var suite = new ApiTestSuite();

            var results = await suite.RunTests(cmbBase.Text);

            int passed = results.Count(t => t.Passed);
            int failed = results.Count(t => !t.Passed);

            Logger.Log($"PASSED: {passed}, FAILED: {failed}");

            WriteTestSummary(results);

            Logger.Log("RUN FINISHED");

            foreach (var test in results)
            {
                string status = test.Passed ? "✅" : "❌";

                lstLog.Items.Insert(0,
                    $"{DateTime.Now:HH:mm:ss} | {status} {test.TestName} - {test.Message}");
            }

            lstLog.Items.Insert(0, $"TOTAL: {results.Count}");
            lstLog.Items.Insert(0, $"PASSED: {passed}");
            lstLog.Items.Insert(0, $"FAILED: {failed}");
        }

        private void lstLog_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

    }
}