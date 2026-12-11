using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace Geoprofs.Code
{
    public class SetupRooster
    {
        private int huidigeJaar;
        private int huidigeMaand;
        private KryptonDataGridView? grid;

        public SetupRooster(int startJaar, int startMaand)
        {
            huidigeJaar = startJaar;
            huidigeMaand = startMaand;
        }

        public async Task SetupRoosterAsync(TabControl tabControl1)
        {
            if (tabControl1.TabPages.Count <= 1) return;
            TabPage tabRooster = tabControl1.TabPages[1];

            Panel? panelContainer = tabRooster.Controls.OfType<Panel>().FirstOrDefault(p => p.Name == "panelRoosterContainer");

            Button? btnVorige = null;
            Button? btnVolgende = null;
            Label? lblMaandJaar = null;

            if (panelContainer == null)
            {
                tabRooster.Controls.Clear();

                panelContainer = new Panel
                {
                    Name = "panelRoosterContainer",
                    Dock = DockStyle.Fill
                };

                FlowLayoutPanel panelNav = new FlowLayoutPanel
                {
                    Dock = DockStyle.Top,
                    Height = 45,
                    FlowDirection = FlowDirection.LeftToRight,
                    Padding = new Padding(5)
                };

                btnVorige = new Button
                {
                    Text = "< Vorige Maand",
                    Width = 150,
                    Height = 32,
                    UseVisualStyleBackColor = true
                };
                btnVorige.Click += async (s, e) =>
                {
                    huidigeMaand--;
                    if (huidigeMaand < 1)
                    {
                        huidigeMaand = 12;
                        huidigeJaar--;
                    }
                    await SetupRoosterAsync(tabControl1);
                };

                lblMaandJaar = new Label
                {
                    Name = "lblMaandJaar",
                    Width = 180,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    Margin = new Padding(10, 5, 10, 0)
                };

                btnVolgende = new Button
                {
                    Text = "Volgende Maand >",
                    Width = 150,
                    Height = 32,
                    UseVisualStyleBackColor = true
                };
                btnVolgende.Click += async (s, e) =>
                {
                    huidigeMaand++;
                    if (huidigeMaand > 12)
                    {
                        huidigeMaand = 1;
                        huidigeJaar++;
                    }
                    await SetupRoosterAsync(tabControl1);
                };

                panelNav.Controls.Add(btnVorige);
                panelNav.Controls.Add(lblMaandJaar);
                panelNav.Controls.Add(btnVolgende);

                grid = new KryptonDataGridView
                {
                    Dock = DockStyle.Fill,
                    AllowUserToAddRows = false,
                    RowHeadersVisible = false,
                    ColumnHeadersHeight = 40,
                    Visible = true
                };

                panelContainer.Controls.Add(grid);
                panelContainer.Controls.Add(panelNav);
                tabRooster.Controls.Add(panelContainer);
            }
            else
            {
                lblMaandJaar = panelContainer.Controls.OfType<FlowLayoutPanel>().FirstOrDefault()?.Controls.OfType<Label>().FirstOrDefault(l => l.Name == "lblMaandJaar");
                grid = panelContainer.Controls.OfType<KryptonDataGridView>().FirstOrDefault() ?? grid;
                if (grid != null)
                {
                    grid.Columns.Clear();
                    grid.Rows.Clear();
                }
            }

            if (grid == null) return;

            CultureInfo nlCulture = new CultureInfo("nl-NL");
            DateTime eersteDagVanMaand = new DateTime(huidigeJaar, huidigeMaand, 1);
            if (lblMaandJaar != null)
            {
                lblMaandJaar.Text = eersteDagVanMaand.ToString("MMMM yyyy", nlCulture);
            }

            int aantalDagen = DateTime.DaysInMonth(huidigeJaar, huidigeMaand);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            DataGridViewTextBoxColumn colMedewerker = new DataGridViewTextBoxColumn
            {
                Name = "ColMedewerker",
                HeaderText = "Medewerker",
                Width = 140,
                Frozen = true
            };
            grid.Columns.Add(colMedewerker);

            for (int d = 1; d <= aantalDagen; d++)
            {
                DateTime dag = new DateTime(huidigeJaar, huidigeMaand, d);
                string dagKort = dag.ToString("ddd", nlCulture);

                DataGridViewTextBoxColumn colDag = new DataGridViewTextBoxColumn
                {
                    Name = $"ColDag_{d}",
                    HeaderText = $"{d}\n{dagKort}",
                    Width = 42
                };
                grid.Columns.Add(colDag);
            }

            try
            {
                int afdelingId = GebruikersSessie.AfdelingId ?? -1;

                string queryMedewerkers = $"SELECT id, voornaam || ' ' || achternaam AS naam FROM medewerkers WHERE afdeling_id = {afdelingId};";
                DataTable dtMedewerkers = await Database.GetTableAsync(queryMedewerkers);

                string queryVerlof = $@"
                    SELECT v.medewerker_id, v.startdatum, v.einddatum 
                    FROM verlofaanvragen v
                    JOIN medewerkers m ON v.medewerker_id = m.id
                    WHERE v.status_id = 2 AND m.afdeling_id = {afdelingId};";
                DataTable dtVerlof = await Database.GetTableAsync(queryVerlof);

                foreach (DataRow medewerkerRow in dtMedewerkers.Rows)
                {
                    string medewerkerId = medewerkerRow["id"].ToString() ?? "";
                    string naam = medewerkerRow["naam"].ToString() ?? "";

                    object[] rowValues = new object[aantalDagen + 1];
                    rowValues[0] = naam;

                    for (int i = 1; i <= aantalDagen; i++)
                    {
                        rowValues[i] = "";
                    }

                    int rowIndex = grid.Rows.Add(rowValues);

                    for (int d = 1; d <= aantalDagen; d++)
                    {
                        DateTime huidigeDag = new DateTime(huidigeJaar, huidigeMaand, d);
                        DataGridViewCell cel = grid.Rows[rowIndex].Cells[d];

                        if (huidigeDag.DayOfWeek == DayOfWeek.Saturday || huidigeDag.DayOfWeek == DayOfWeek.Sunday)
                        {
                            cel.Style.BackColor = Color.LightGray;
                            continue;
                        }

                        cel.Value = "A";
                        cel.Style.BackColor = Color.LightGreen;
                        cel.ToolTipText = $"{naam}: Aanwezig op {huidigeDag:dd-MM-yyyy}";

                        foreach (DataRow verlofRow in dtVerlof.Rows)
                        {
                            if (verlofRow["medewerker_id"].ToString() == medewerkerId)
                            {
                                DateTime startdatum = verlofRow["startdatum"] is DateOnly dStart
                                    ? dStart.ToDateTime(TimeOnly.MinValue)
                                    : Convert.ToDateTime(verlofRow["startdatum"]);

                                DateTime einddatum = verlofRow["einddatum"] is DateOnly dEnd
                                    ? dEnd.ToDateTime(TimeOnly.MinValue)
                                    : Convert.ToDateTime(verlofRow["einddatum"]);

                                if (huidigeDag.Date >= startdatum.Date && huidigeDag.Date <= einddatum.Date)
                                {
                                    cel.Value = "V";
                                    cel.Style.BackColor = Color.LightCoral;
                                    cel.ToolTipText = $"{naam}: Verlof op {huidigeDag:dd-MM-yyyy}";
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij laden van de maandkalender: {ex.Message}", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}