using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace StrazcaPredplatnych
{
    // Hlavné okno aplikácie.
    // Dnes má skoro každý kopu predplatných (Netflix, Spotify, hry, posilňovňa…) a nevie, koľko ho to dokopy stojí.
    // Každé je „len pár eur“, ale za rok je to veľa peňazí a na niektoré človek úplne zabudne.
    // Appka mi ukáže, koľko platím mesačne aj ročne, kedy budem najbližšie platiť
    // a koľko ušetrím, keď zruším to, čo nepoužívam.
    public partial class HlavneOkno : Form
    {
        // Tu mám všetky predplatné, kým program beží.
        private readonly List<Predplatne> predplatne = new List<Predplatne>();

        // Súbor, kam sa zoznam ukladá, aby sa po zavretí appky nestratil.
        // Je v tom istom priečinku ako .exe súbor.
        private readonly string cestaKSuboru = Path.Combine(Application.StartupPath, "predplatne.txt");

        // Kým sa okno celé nenačíta, nič neukladám.
        // Inak by som si uložený súbor prepísal ešte prázdnym zoznamom.
        private bool oknoNacitane = false;

        // Farby riadkov v tabuľke (rovnaké ako vysvetlivky pod tabuľkou).
        // Pozadie je svetlé a text tmavší, aby sa to dobre čítalo.
        private readonly Color farbaPlatbaCoskoro = Color.FromArgb(254, 243, 199);   // svetložltá
        private readonly Color farbaTextCoskoro = Color.FromArgb(146, 64, 14);       // tmavooranžová
        private readonly Color farbaNepouzivam = Color.FromArgb(254, 226, 226);      // svetločervená
        private readonly Color farbaTextNepouzivam = Color.FromArgb(153, 27, 27);    // tmavočervená

        // Farby textov v súhrne vľavo dole: červená = zlé, zelená = dobré, sivá = zatiaľ nič.
        private readonly Color farbaCervena = Color.FromArgb(185, 28, 28);
        private readonly Color farbaZelena = Color.FromArgb(21, 128, 61);
        private readonly Color farbaSeda = Color.FromArgb(100, 116, 139);

        public HlavneOkno()
        {
            // Vytvorí všetko, čo som naklikal v návrhári (HlavneOkno.Designer.cs).
            InitializeComponent();
        }

        // ---------------------------------------------------------------
        //  UDALOSTI – čo sa stane, keď niečo kliknem alebo zmením
        // ---------------------------------------------------------------

        // Spustí sa pri otvorení okna: načíta uložené predplatné a ukáže ich.
        private void HlavneOkno_Load(object sender, EventArgs e)
        {
            dtpPlatba.Value = DateTime.Today;

            // Do hlavičky napíšem dnešný dátum, napr. „Dnes je piatok 18. 12. 2026“.
            lblDnes.Text = "Dnes je " + DateTime.Today.ToString("dddd d. M. yyyy", new CultureInfo("sk-SK"));

            bool datumySaPosunuli = NacitajZoSuboru();
            oknoNacitane = true;

            // Ak sa nejakému predplatnému posunul dátum platby, hneď to uložím.
            if (datumySaPosunuli)
                UlozDoSuboru();

            ObnovTabulku(null);
        }

        // Spustí sa, keď sa okno ukáže. Tabuľka by sama označila prvý riadok,
        // tak to zruším – riadok si vyberiem sám.
        private void HlavneOkno_Shown(object sender, EventArgs e)
        {
            dgvPredplatne.ClearSelection();
            txtNazov.Focus();
        }

        // Tlačidlo „Pridať predplatné“ (funguje aj Enter).
        private void btnPridat_Click(object sender, EventArgs e)
        {
            // Najprv skontrolujem, či je všetko dobre vyplnené. Ak nie, ďalej nejdem.
            if (!SuVstupySpravne())
                return;

            // Z vyplnených políčok spravím nové predplatné.
            Predplatne nove = new Predplatne();
            nove.Nazov = txtNazov.Text.Trim();
            nove.Kategoria = cmbKategoria.SelectedItem.ToString();
            nove.Cena = numCena.Value;
            nove.PlatimRocne = rbRocne.Checked;
            nove.DalsiaPlatba = dtpPlatba.Value.Date;
            nove.Pouzivam = chkPouzivam.Checked;

            predplatne.Add(nove);
            UlozDoSuboru();
            ObnovTabulku(nove);
            VycistiFormular();

            // Správu dole píšem až po obnovení tabuľky, inak by ju prepísal súhrn.
            lblStatus.Text = $"Predplatné „{nove.Nazov}“ bolo pridané. Ročne ťa bude stáť {nove.RocnaCena:0.00} €.";
        }

        // Tlačidlo „Prepnúť používam“: z „používam“ spraví „nepoužívam“ a naopak.
        private void btnPrepnut_Click(object sender, EventArgs e)
        {
            Predplatne vybrane = VybranePredplatne();
            if (vybrane == null)
                return;

            vybrane.Pouzivam = !vybrane.Pouzivam;
            UlozDoSuboru();
            ObnovTabulku(vybrane);

            if (vybrane.Pouzivam)
                lblStatus.Text = $"„{vybrane.Nazov}“ je označené ako používané.";
            else
                lblStatus.Text = $"„{vybrane.Nazov}“ je označené ako nepoužívané – zrušením ušetríš {vybrane.RocnaCena:0.00} € ročne.";
        }

        // Tlačidlo „Odstrániť“: vymaže vybrané predplatné zo zoznamu (napr. keď som ho zrušil).
        private void btnOdstranit_Click(object sender, EventArgs e)
        {
            Predplatne vybrane = VybranePredplatne();
            if (vybrane == null)
                return;

            // Mazanie sa nedá vrátiť, tak sa najprv spýtam.
            DialogResult odpoved = MessageBox.Show(
                $"Naozaj chceš odstrániť „{vybrane.Nazov}“ zo zoznamu?\n\n" +
                "Pozor: aplikácia ho len vymaže zo zoznamu. Samotné predplatné musíš zrušiť u poskytovateľa.",
                "Potvrdenie odstránenia",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (odpoved == DialogResult.Yes)
            {
                predplatne.Remove(vybrane);
                UlozDoSuboru();
                ObnovTabulku(null);
                lblStatus.Text = $"„{vybrane.Nazov}“ bolo odstránené zo zoznamu.";
            }
        }

        // Prepnutie mesačne / ročne: zmením text pri cene, aby bolo jasné, za aké obdobie ju píšem.
        private void rbObdobie_CheckedChanged(object sender, EventArgs e)
        {
            if (rbRocne.Checked)
                lblCenaZa.Text = "€ za rok";
            else
                lblCenaZa.Text = "€ za mesiac";

            // Tým sa zmení aj kontrola dátumu, tak starú chybu pri dátume schovám.
            errorProvider.SetError(dtpPlatba, "");
        }

        // Keď zmením mesačný limit, prepočítam percentá a limit uložím.
        private void numLimit_ValueChanged(object sender, EventArgs e)
        {
            ObnovSuhrn();
            UlozDoSuboru();
        }

        // Keď začnem opravovať políčko, červený výkričník pri ňom zmizne.
        private void txtNazov_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtNazov, "");
        }

        // To isté pre kategóriu.
        private void cmbKategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cmbKategoria, "");
        }

        // A pre dátum.
        private void dtpPlatba_ValueChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(dtpPlatba, "");
        }

        // ---------------------------------------------------------------
        //  KONTROLA VSTUPOV
        // ---------------------------------------------------------------

        // Skontroluje všetky políčka. Pri zlom políčku ukáže červený výkričník s vysvetlením
        // (text sa ukáže, keď naň prejdem myšou). Vráti true, ak je všetko OK.
        private bool SuVstupySpravne()
        {
            bool vsetkoOk = true;
            errorProvider.Clear();

            // Názov: nesmie byť prázdny, musí mať aspoň 2 znaky a aspoň jedno písmeno,
            // nesmie mať „;“ (tým oddeľujem údaje v súbore) a nesmie tam byť dvakrát.
            string nazov = txtNazov.Text.Trim();
            if (nazov == "")
            {
                errorProvider.SetError(txtNazov, "Zadaj názov predplatného, napr. Netflix.");
                vsetkoOk = false;
            }
            else if (nazov.Length < 2)
            {
                errorProvider.SetError(txtNazov, "Názov je príliš krátky, napíš aspoň 2 znaky.");
                vsetkoOk = false;
            }
            else if (!nazov.Any(char.IsLetter))
            {
                errorProvider.SetError(txtNazov, "Názov musí obsahovať aspoň jedno písmeno.");
                vsetkoOk = false;
            }
            else if (nazov.Contains(";"))
            {
                errorProvider.SetError(txtNazov, "Názov nesmie obsahovať znak „;“.");
                vsetkoOk = false;
            }
            else if (predplatne.Any(p => p.Nazov.Equals(nazov, StringComparison.OrdinalIgnoreCase)))
            {
                errorProvider.SetError(txtNazov, "Toto predplatné už v zozname máš.");
                vsetkoOk = false;
            }

            // Kategória musí byť vybraná (do ComboBoxu sa nedá písať, len vyberať).
            if (cmbKategoria.SelectedIndex == -1)
            {
                errorProvider.SetError(cmbKategoria, "Vyber kategóriu zo zoznamu.");
                vsetkoOk = false;
            }

            // Cenu kontrolovať netreba – NumericUpDown nepustí písmená
            // ani číslo mimo 0,01 až 999,99 €.

            // Dátum platby nesmie byť v minulosti. Pri mesačnom predplatnom môže byť
            // najviac o mesiac, pri ročnom najviac o rok.
            DateTime datum = dtpPlatba.Value.Date;
            if (datum < DateTime.Today)
            {
                errorProvider.SetError(dtpPlatba, "Tento dátum už prešiel. Zadaj, kedy budeš platiť nabudúce.");
                vsetkoOk = false;
            }
            else if (rbMesacne.Checked && datum > DateTime.Today.AddMonths(1))
            {
                errorProvider.SetError(dtpPlatba, "Pri mesačnom predplatnom je najbližšia platba najneskôr o mesiac.");
                vsetkoOk = false;
            }
            else if (rbRocne.Checked && datum > DateTime.Today.AddYears(1))
            {
                errorProvider.SetError(dtpPlatba, "Pri ročnom predplatnom je najbližšia platba najneskôr o rok.");
                vsetkoOk = false;
            }

            // Keď je niečo zle, napíšem to dole do pásika a pípne to.
            if (!vsetkoOk)
            {
                lblStatus.Text = "Niektoré údaje chýbajú alebo nie sú správne – prejdi myšou na červený výkričník.";
                System.Media.SystemSounds.Beep.Play();
            }

            return vsetkoOk;
        }

        // ---------------------------------------------------------------
        //  ZOBRAZENIE ÚDAJOV
        // ---------------------------------------------------------------

        // Vymaže tabuľku a naplní ju znova podľa zoznamu.
        // „oznacit“ = predplatné, ktoré má byť potom označené (null = žiadne).
        private void ObnovTabulku(Predplatne oznacit)
        {
            dgvPredplatne.Rows.Clear();

            // Zoradím podľa dátumu platby – navrchu je to, čo budem platiť najskôr.
            List<Predplatne> zoradene = predplatne.OrderBy(p => p.DalsiaPlatba).ThenBy(p => p.Nazov).ToList();

            foreach (Predplatne p in zoradene)
            {
                int index = dgvPredplatne.Rows.Add(p.Nazov, p.Kategoria, p.Cena, p.Obdobie, p.MesacnaCena,
                                                   p.DalsiaPlatba, p.DniDoPlatby, p.Pouzivam ? "áno" : "nie");
                DataGridViewRow riadok = dgvPredplatne.Rows[index];

                // Ku každému riadku si uložím jeho predplatné,
                // aby som po kliknutí na riadok vedel, ktoré to je.
                riadok.Tag = p;

                // Nepoužívané predplatné sú červené (oplatí sa ich zrušiť),
                // tie s platbou do 3 dní sú žlté.
                if (!p.Pouzivam)
                {
                    riadok.DefaultCellStyle.BackColor = farbaNepouzivam;
                    riadok.DefaultCellStyle.ForeColor = farbaTextNepouzivam;
                }
                else if (p.DniDoPlatby <= Predplatne.DniNaUpozornenie)
                {
                    riadok.DefaultCellStyle.BackColor = farbaPlatbaCoskoro;
                    riadok.DefaultCellStyle.ForeColor = farbaTextCoskoro;
                }
            }

            // Zruším označenie, ktoré tabuľka spraví sama, a označím to, ktoré chcem.
            dgvPredplatne.ClearSelection();
            if (oznacit != null)
            {
                foreach (DataGridViewRow riadok in dgvPredplatne.Rows)
                {
                    if (riadok.Tag == oznacit)
                    {
                        dgvPredplatne.CurrentCell = riadok.Cells[0];
                        riadok.Selected = true;
                        break;
                    }
                }
            }

            ObnovSuhrn();
        }

        // Prepočíta súhrn vľavo dole (mesačne, ročne, úspora, limit) a pásik úplne dole.
        private void ObnovSuhrn()
        {
            decimal mesacne = predplatne.Sum(p => p.MesacnaCena);
            decimal rocne = predplatne.Sum(p => p.RocnaCena);
            decimal uspora = predplatne.Where(p => !p.Pouzivam).Sum(p => p.RocnaCena);

            lblMesacne.Text = $"Mesačne: {mesacne:0.00} €";
            lblRocne.Text = $"Ročne: {rocne:0.00} €";

            // Koľko ušetrím, keď zruším to, čo nepoužívam.
            if (predplatne.Count == 0)
            {
                lblUspora.ForeColor = farbaSeda;
                lblUspora.Text = "Zatiaľ nemáš žiadne predplatné. Pridaj prvé pomocou formulára hore.";
            }
            else if (uspora > 0)
            {
                lblUspora.ForeColor = farbaCervena;
                lblUspora.Text = $"Ak zrušíš nepoužívané predplatné, ušetríš {uspora:0.00} € ročne.";
            }
            else
            {
                lblUspora.ForeColor = farbaZelena;
                lblUspora.Text = "Všetky predplatné aj využívaš – super.";
            }

            // Koľko percent z mesačného limitu minú predplatné.
            // ProgressBar ide len do 100, takže keď limit prekročím, ostane plný.
            decimal limit = numLimit.Value;
            int percenta = (int)Math.Round(mesacne / limit * 100);
            progressLimit.Value = Math.Min(percenta, 100);

            if (mesacne > limit)
            {
                lblLimitInfo.ForeColor = farbaCervena;
                lblLimitInfo.Text = $"Limit je prekročený o {mesacne - limit:0.00} € mesačne!";
            }
            else
            {
                lblLimitInfo.ForeColor = farbaZelena;
                lblLimitInfo.Text = $"Využívaš {percenta} % limitu, zostáva ti {limit - mesacne:0.00} €.";
            }

            // Pásik dole: koľko mám predplatných a čo platím najskôr.
            if (predplatne.Count == 0)
            {
                lblStatus.Text = "Žiadne predplatné.";
            }
            else
            {
                Predplatne najblizsie = predplatne.OrderBy(p => p.DalsiaPlatba).First();
                lblStatus.Text = $"Predplatných: {predplatne.Count}   |   Najbližšie platíš: {najblizsie.Nazov} " +
                                 $"{najblizsie.Cena:0.00} € {KedyText(najblizsie.DniDoPlatby)}";
            }
        }

        // Z počtu dní spraví text: „dnes“, „zajtra“, „o 3 dni“, „o 10 dní“.
        private string KedyText(int dni)
        {
            if (dni == 0) return "dnes";
            if (dni == 1) return "zajtra";
            if (dni >= 2 && dni <= 4) return $"o {dni} dni";
            return $"o {dni} dní";
        }

        // Vráti predplatné z označeného riadku.
        // Keď nie je nič označené, upozorní ma a vráti null.
        private Predplatne VybranePredplatne()
        {
            if (dgvPredplatne.SelectedRows.Count == 0)
            {
                MessageBox.Show("Najprv v tabuľke klikni na riadok s predplatným.",
                    "Nič nie je vybrané", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            return (Predplatne)dgvPredplatne.SelectedRows[0].Tag;
        }

        // Po pridaní vyprázdni formulár, aby som mohol hneď pridať ďalšie predplatné.
        private void VycistiFormular()
        {
            txtNazov.Clear();
            cmbKategoria.SelectedIndex = -1;
            numCena.Value = 9.99m;
            rbMesacne.Checked = true;
            dtpPlatba.Value = DateTime.Today;
            chkPouzivam.Checked = true;
            errorProvider.Clear();
            txtNazov.Focus();
        }

        // ---------------------------------------------------------------
        //  PRÁCA SO SÚBOROM
        // ---------------------------------------------------------------

        // Uloží limit a všetky predplatné do súboru.
        // Prvý riadok je limit (napr. LIMIT;30), potom každé predplatné na novom riadku.
        private void UlozDoSuboru()
        {
            // Kým sa okno nenačítalo, neukladám (vysvetlené hore pri oknoNacitane).
            if (!oknoNacitane)
                return;

            try
            {
                List<string> riadky = new List<string>();
                riadky.Add("LIMIT;" + numLimit.Value.ToString(CultureInfo.InvariantCulture));
                foreach (Predplatne p in predplatne)
                    riadky.Add(p.NaRiadokSuboru());

                File.WriteAllLines(cestaKSuboru, riadky, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                // Keď sa uložiť nedá (napr. súbor je otvorený inde), ukážem chybu a program nespadne.
                MessageBox.Show("Zoznam sa nepodarilo uložiť.\n\nDôvod: " + ex.Message,
                    "Chyba pri ukladaní", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Pri štarte načíta limit a predplatné zo súboru. Keď súbor ešte nie je (prvé spustenie), nerobí nič.
        // Vráti true, ak sa nejaký dátum platby posunul (vtedy treba súbor znova uložiť).
        private bool NacitajZoSuboru()
        {
            bool nejakyDatumSaPosunul = false;

            if (!File.Exists(cestaKSuboru))
                return false;

            try
            {
                int poskodeneRiadky = 0;

                foreach (string riadok in File.ReadAllLines(cestaKSuboru, Encoding.UTF8))
                {
                    // Prázdne riadky preskočím.
                    if (string.IsNullOrWhiteSpace(riadok))
                        continue;

                    // Riadok s limitom spracujem zvlášť.
                    if (riadok.StartsWith("LIMIT;"))
                    {
                        decimal limit;
                        if (decimal.TryParse(riadok.Substring(6), NumberStyles.Number, CultureInfo.InvariantCulture, out limit)
                            && limit >= numLimit.Minimum && limit <= numLimit.Maximum)
                            numLimit.Value = limit;
                        continue;
                    }

                    // Pokazený riadok si len zarátam a preskočím.
                    Predplatne p = Predplatne.ZRiadkuSuboru(riadok);
                    if (p == null)
                    {
                        poskodeneRiadky++;
                        continue;
                    }

                    // Keď dátum platby medzitým prešiel, posuniem ho dopredu.
                    if (p.PosunPlatbuDoBuducnosti())
                        nejakyDatumSaPosunul = true;

                    predplatne.Add(p);
                }

                // Keď boli v súbore pokazené riadky, upozorním na to, ale program ide ďalej.
                if (poskodeneRiadky > 0)
                {
                    MessageBox.Show($"V uloženom súbore bolo {poskodeneRiadky} poškodených riadkov. Tie sa preskočili.",
                        "Upozornenie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // Keď sa súbor nedá prečítať, ukážem chybu a začnem s prázdnym zoznamom.
                MessageBox.Show("Uložený zoznam sa nepodarilo načítať.\n\nDôvod: " + ex.Message,
                    "Chyba pri načítaní", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return nejakyDatumSaPosunul;
        }
    }
}
