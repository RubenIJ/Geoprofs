using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;

namespace Geoprofs
{
    public partial class LoginForm : Form
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public LoginForm()
        {
            InitializeComponent();
        }

        private async void button1_Click_1(object sender, EventArgs e)
        {
            string email = textBox1?.Text?.Trim() ?? "";
            string wachtwoord = textBox2?.Text ?? "";

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(wachtwoord))
            {
                MessageBox.Show("Vul zowel een e-mailadres als een wachtwoord in.", "Waarschuwing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .Build();

                string backendUrl = configuration["BackendUrl"] ?? "http://localhost:8080";
                string endpoint = $"{backendUrl.TrimEnd('/')}/api/auth/controleer-manager";

                var payload = new
                {
                    email = email,
                    wachtwoord = wachtwoord
                };

                using HttpResponseMessage response = await httpClient.PostAsJsonAsync(endpoint, payload);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show("Onjuist e-mailadres of wachtwoord.", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (textBox2 != null) textBox2.Clear();
                    textBox1?.Focus();
                    return;
                }

                if (!response.IsSuccessStatusCode && response.StatusCode != HttpStatusCode.Forbidden)
                {
                    MessageBox.Show($"Backendfout bij inloggen ({(int)response.StatusCode}).", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string jsonResponse = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(jsonResponse);
                JsonElement root = doc.RootElement;

                bool? toegangToegestaan = LeesBool(root, "toegangToegestaan", "toegang_toegestaan");
                int? rolId = LeesInt(root, "rolId", "rol_id");
                int? afdelingId = LeesInt(root, "afdelingId", "afdeling_id");

                if (toegangToegestaan != true || rolId == null || afdelingId == null || rolId != 1)
                {
                    GebruikersSessie.AfdelingId = null;
                    GebruikersSessie.RolId = null;
                    MessageBox.Show("Dit is geen login van een Manager", "Geen Toegang", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    if (textBox2 != null) textBox2.Clear();
                    textBox1?.Focus();
                    return;
                }

                GebruikersSessie.RolId = rolId;
                GebruikersSessie.AfdelingId = afdelingId;

                MessageBox.Show("Welkom bij GeoProfs!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Inloggen mislukt: {ex.Message}", "Authenticatie Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int? LeesInt(JsonElement element, params string[] propertyNames)
        {
            foreach (string name in propertyNames)
            {
                if (element.TryGetProperty(name, out JsonElement prop) && prop.ValueKind == JsonValueKind.Number && prop.TryGetInt32(out int value))
                {
                    return value;
                }
            }
            return null;
        }

        private static bool? LeesBool(JsonElement element, params string[] propertyNames)
        {
            foreach (string name in propertyNames)
            {
                if (element.TryGetProperty(name, out JsonElement prop) && (prop.ValueKind == JsonValueKind.True || prop.ValueKind == JsonValueKind.False))
                {
                    return prop.GetBoolean();
                }
            }
            return null;
        }
    }
}