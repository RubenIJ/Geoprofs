using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Geoprofs.Code;
using Krypton.Toolkit;

namespace Geoprofs
{
    public partial class MainForm : KryptonForm
    {
        private DataGridView? gridAanvragen;
        private readonly SetupRooster setupRooster = new SetupRooster(DateTime.Today.Year, DateTime.Today.Month);

        public MainForm()
        {
            InitializeComponent();
            _ = LaadDataAsync();
        }

        private async Task LaadDataAsync()
        {
            await VulOverurenUitDatabaseAsync();
            await setupRooster.SetupRoosterAsync(tabControl1);
            SetupVerlofAanvragenTab();
            await LaadVerlofaanvragenUitDatabaseAsync();
        }

        private async Task VulOverurenUitDatabaseAsync()
        {
            if (dataGridView1 == null) return;

            try
            {
                int afdelingId = GebruikersSessie.AfdelingId ?? -1;
                string query = $"SELECT voornaam || ' ' || achternaam AS medewerker, totale_dagen, gebruikte_dagen, resterende_dagen FROM medewerkers WHERE afdeling_id = {afdelingId};";

                DataTable dt = await Database.GetTableAsync(query);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij ophalen medewerkers/uren: {ex.Message}", "Database Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void SetupVerlofAanvragenTab()
        {
            Panel panelContainer = new Panel
            {
                Dock = DockStyle.Fill
            };

            FlowLayoutPanel panelKnoppen = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 45,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(5)
            };

            Button btnMassaGoedkeuren = new Button
            {
                Text = "Massa Goedkeuren",
                Height = 32,
                Width = 160,
                AutoSize = false,
                BackColor = Color.LightGreen,
                UseVisualStyleBackColor = true
            };
            btnMassaGoedkeuren.Click += BtnMassaGoedkeuren_Click;

            Button btnMassaAfkeuren = new Button
            {
                Text = "Massa Afkeuren",
                Height = 32,
                Width = 160,
                AutoSize = false,
                BackColor = Color.LightCoral,
                UseVisualStyleBackColor = true
            };
            btnMassaAfkeuren.Click += BtnMassaAfkeuren_Click;

            button1.Text = "Exporteer CSV";
            button1.Height = 32;
            button1.Width = 140;
            button1.AutoSize = false;
            button1.UseVisualStyleBackColor = true;

            panelKnoppen.Controls.Add(btnMassaGoedkeuren);
            panelKnoppen.Controls.Add(btnMassaAfkeuren);
            panelKnoppen.Controls.Add(button1);

            gridAanvragen = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            panelContainer.Controls.Add(gridAanvragen);
            panelContainer.Controls.Add(panelKnoppen);

            if (tabControl1.TabPages.Count >= 3)
            {
                tabControl1.TabPages[2].Controls.Clear();
                tabControl1.TabPages[2].Controls.Add(panelContainer);
            }

            gridAanvragen.CellClick += async (sender, e) =>
            {
                if (e.RowIndex < 0 || gridAanvragen == null) return;

                if (gridAanvragen.Columns[e.ColumnIndex].Name == "ColSelect") return;

                string id = gridAanvragen.Rows[e.RowIndex].Cells["id"].Value?.ToString() ?? "";
                string werknemer = gridAanvragen.Rows[e.RowIndex].Cells["werknemer"].Value?.ToString() ?? "";
                string geklikteKolom = gridAanvragen.Columns[e.ColumnIndex].Name;

                if (geklikteKolom == "ColGoedkeuren")
                {
                    await UpdateStatusInDatabaseAsync(id, 2);
                    MessageBox.Show($"Verlofaanvraag van {werknemer} is GOEDGEKEURD.", "Status Bijgewerkt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LaadVerlofaanvragenUitDatabaseAsync();
                    await VulOverurenUitDatabaseAsync();
                }
                else if (geklikteKolom == "ColAfkeuren")
                {
                    await UpdateStatusInDatabaseAsync(id, 3);
                    MessageBox.Show($"Verlofaanvraag van {werknemer} is AFGEWEZEN.", "Status Bijgewerkt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    await LaadVerlofaanvragenUitDatabaseAsync();
                }
            };
        }

        private async void BtnMassaGoedkeuren_Click(object? sender, EventArgs e)
        {
            if (gridAanvragen == null) return;

            List<string> geselecteerdeIds = new List<string>();

            foreach (DataGridViewRow row in gridAanvragen.Rows)
            {
                bool isGeselecteerd = Convert.ToBoolean(row.Cells["ColSelect"]?.Value ?? false);
                if (isGeselecteerd)
                {
                    string id = row.Cells["id"].Value?.ToString() ?? "";
                    if (!string.IsNullOrEmpty(id))
                    {
                        geselecteerdeIds.Add(id);
                    }
                }
            }

            if (geselecteerdeIds.Count == 0)
            {
                MessageBox.Show("Selecteer eerst minimaal één verlofaanvraag via de vinkjes.", "Geen selectie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show($"Weet je zeker dat je {geselecteerdeIds.Count} geselecteerde aanvraag/aanvragen wilt goedkeuren?", "Massa Goedkeuren", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    foreach (string id in geselecteerdeIds)
                    {
                        await UpdateStatusInDatabaseAsync(id, 2);
                    }

                    MessageBox.Show("De geselecteerde aanvragen zijn succesvol goedgekeurd!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LaadVerlofaanvragenUitDatabaseAsync();
                    await VulOverurenUitDatabaseAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fout bij massa-goedkeuring: {ex.Message}", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void BtnMassaAfkeuren_Click(object? sender, EventArgs e)
        {
            if (gridAanvragen == null) return;

            List<string> geselecteerdeIds = new List<string>();

            foreach (DataGridViewRow row in gridAanvragen.Rows)
            {
                bool isGeselecteerd = Convert.ToBoolean(row.Cells["ColSelect"]?.Value ?? false);
                if (isGeselecteerd)
                {
                    string id = row.Cells["id"].Value?.ToString() ?? "";
                    if (!string.IsNullOrEmpty(id))
                    {
                        geselecteerdeIds.Add(id);
                    }
                }
            }

            if (geselecteerdeIds.Count == 0)
            {
                MessageBox.Show("Selecteer eerst minimaal één verlofaanvraag via de vinkjes.", "Geen selectie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show($"Weet je zeker dat je {geselecteerdeIds.Count} geselecteerde aanvraag/aanvragen wilt afwijzen?", "Massa Afkeuren", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    foreach (string id in geselecteerdeIds)
                    {
                        await UpdateStatusInDatabaseAsync(id, 3);
                    }

                    MessageBox.Show("De geselecteerde aanvragen zijn succesvol afgewezen!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LaadVerlofaanvragenUitDatabaseAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fout bij massa-afkeuring: {ex.Message}", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async Task LaadVerlofaanvragenUitDatabaseAsync()
        {
            if (gridAanvragen == null) return;

            try
            {
                int afdelingId = GebruikersSessie.AfdelingId ?? -1;

                string query = $@"
                    SELECT 
                        v.id, 
                        m.voornaam || ' ' || m.achternaam AS werknemer, 
                        v.created_at AS vanaf,
                        v.updated_at AS bijgewerkt_op,
                        v.startdatum AS van, 
                        v.einddatum AS tot, 
                        vr.beschrijving AS reden, 
                        st.naam AS status,
                        v.status_id
                    FROM verlofaanvragen v
                    JOIN medewerkers m ON v.medewerker_id = m.id
                    JOIN verlofredenen vr ON v.verlofreden_id = vr.id
                    JOIN status st ON v.status_id = st.id
                    WHERE v.status_id <> 4 AND m.afdeling_id = {afdelingId};";

                DataTable dt = await Database.GetTableAsync(query);
                gridAanvragen.DataSource = dt;

                if (gridAanvragen.Columns.Contains("status_id"))
                {
                    gridAanvragen.Columns["status_id"].Visible = false;
                }

                if (!gridAanvragen.Columns.Contains("ColSelect"))
                {
                    DataGridViewCheckBoxColumn selectCol = new DataGridViewCheckBoxColumn
                    {
                        Name = "ColSelect",
                        HeaderText = "Selecteer",
                        Width = 70,
                        ReadOnly = false
                    };
                    gridAanvragen.Columns.Insert(0, selectCol);
                }

                if (!gridAanvragen.Columns.Contains("ColGoedkeuren"))
                {
                    DataGridViewButtonColumn btnGoedkeuren = new DataGridViewButtonColumn
                    {
                        Name = "ColGoedkeuren",
                        HeaderText = "Goedkeuren",
                        Text = "goedkeuren",
                        UseColumnTextForButtonValue = true
                    };
                    gridAanvragen.Columns.Add(btnGoedkeuren);
                }

                if (!gridAanvragen.Columns.Contains("ColAfkeuren"))
                {
                    DataGridViewButtonColumn btnAfkeuren = new DataGridViewButtonColumn
                    {
                        Name = "ColAfkeuren",
                        HeaderText = "Afkeuren",
                        Text = "Afwijzen",
                        UseColumnTextForButtonValue = true
                    };
                    gridAanvragen.Columns.Add(btnAfkeuren);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij ophalen verlofaanvragen: {ex.Message}", "Database Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateStatusInDatabaseAsync(string id, int statusId)
        {
            try
            {
                int vorigeStatusId = 0;
                if (statusId == 3)
                {
                    string statusQuery = $"SELECT status_id FROM verlofaanvragen WHERE id = {id};";
                    DataTable dtStatus = await Database.GetTableAsync(statusQuery);
                    if (dtStatus.Rows.Count > 0 && dtStatus.Rows[0]["status_id"] != DBNull.Value)
                    {
                        vorigeStatusId = Convert.ToInt32(dtStatus.Rows[0]["status_id"]);
                    }
                }

                string query = $"UPDATE verlofaanvragen SET status_id = {statusId} WHERE id = {id};";
                await Database.ExecuteNonQueryAsync(query);

                if (statusId == 2)
                {
                    await VerwerkVerlofdagenAsync(id, isGoedkeuring: true);
                }
                else if (statusId == 3 && vorigeStatusId == 2)
                {
                    await VerwerkVerlofdagenAsync(id, isGoedkeuring: false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij bijwerken status in database: {ex.Message}");
            }
        }

        private async Task VerwerkVerlofdagenAsync(string aanvraagId, bool isGoedkeuring)
        {
            
            string selectQuery = $@"
                SELECT medewerker_id, aangevraagde_dagen
                FROM verlofaanvragen
                WHERE id = {aanvraagId};";

            DataTable dt = await Database.GetTableAsync(selectQuery);
            if (dt.Rows.Count == 0) return;

            DataRow row = dt.Rows[0];
            string medewerkerId = row["medewerker_id"]?.ToString() ?? "";
            //controleerd of database niet leef is anders 0
            int aangevraagdeDagen = row["aangevraagde_dagen"] != DBNull.Value
                ? Convert.ToInt32(row["aangevraagde_dagen"])
                : 0;

            // stopt als er geen medewerker is gevonden of wanneer de dagen minder of gelijk is aan 0
            if (string.IsNullOrEmpty(medewerkerId) || aangevraagdeDagen <= 0) return;

            // zet dagen positief als het een goedkeuring is, negatief als het een terugboeking is
            int dagen = isGoedkeuring ? aangevraagdeDagen : -aangevraagdeDagen;


            //verhoogd of verlaagd de waarde met COALESCE en gebruikt GREATEST zodat het nooit leeg kan zijn
            string updateMedewerkerQuery = $@"
                UPDATE medewerkers
                SET gebruikte_dagen = GREATEST(COALESCE(gebruikte_dagen, 0) + {dagen}, 0),
                    resterende_dagen = GREATEST(COALESCE(totale_dagen, 0) - GREATEST(COALESCE(gebruikte_dagen, 0) + {dagen}, 0), 0)
                WHERE id = {medewerkerId};";

            await Database.ExecuteNonQueryAsync(updateMedewerkerQuery);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (gridAanvragen == null) return;

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV bestand (*.csv)|*.csv",
                FileName = $"Afwezigheid_Export_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                StringBuilder csvContent = new StringBuilder();

                csvContent.AppendLine("ID;Van;Tot;Reden");

                foreach (DataGridViewRow row in gridAanvragen.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string id = row.Cells["id"].Value?.ToString() ?? "";
                        string van = row.Cells["van"].Value?.ToString() ?? "";
                        string tot = row.Cells["tot"].Value?.ToString() ?? "";
                        string reden = row.Cells["reden"].Value?.ToString() ?? "";
                        string status = row.Cells["status"].Value?.ToString() ?? "";

                        if (status == "Goedgekeurd")
                        {
                            csvContent.AppendLine($"{id};{van};{tot};{reden}");
                        }
                    }
                }

                File.WriteAllText(saveFileDialog.FileName, csvContent.ToString(), Encoding.UTF8);

                MessageBox.Show("Afwezigheidsgegevens zijn succesvol geëxporteerd!", "Export Voltooid",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}