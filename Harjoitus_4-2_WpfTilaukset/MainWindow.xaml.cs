using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Migrations;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Harjoitus_4_2_WpfTilaukset
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        TilausDBEntities dbContext = new TilausDBEntities();
        bool isUpdate = false;
        int? AsiakasID = null;
        int? Henkilo_id = null;
        int? TilausID = null;
        int? TilausriviID = null;
        int? TuoteID = null;
                      
        public MainWindow()
        {
            InitializeComponent();
            Bind_All();
            Populate_All();
            Clear_All();
        }

        #region BindComboBoxes
        private void Bind_All() 
        {
            BindAsiakasComboBox();
            BindVastuumyyjaComboBox();
            BindTilausnroComboBox();
            BindTuoteComboBox();
        }

        private void BindAsiakasComboBox()
        {
            try 
            {
                var asiakkaat = dbContext.Asiakkaat
                .Select(a => new
                {
                    a.AsiakasID,
                    a.Nimi
                })
                .OrderBy(a => a.Nimi)
                .ToList();
                AsiakasComboBox.ItemsSource = asiakkaat;
                AsiakasComboBox.DisplayMemberPath = "Nimi";
                AsiakasComboBox.SelectedValuePath = "AsiakasID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe sidottaessa ComboBoxia asiakkaisiin: " + ex.Message);
            }
        }

        private void BindVastuumyyjaComboBox()
        {
            try
            {
                var henkilot = dbContext.Henkilot
                    .Select(h => new
                    {
                        h.Henkilo_id,
                        h.Etunimi,
                        h.Sukunimi
                    })
                    .OrderBy(v => v.Sukunimi)
                    .ToList();

                // Create a new list with combined name and id for display
                var vastuumyyjat = henkilot
                    .Select(h => new
                    {
                        h.Henkilo_id,
                        Nimi = h.Etunimi + " " + h.Sukunimi
                    })
                    .ToList();

                VastuumyyjaComboBox.ItemsSource = vastuumyyjat;
                VastuumyyjaComboBox.DisplayMemberPath = "Nimi";
                VastuumyyjaComboBox.SelectedValuePath = "Henkilo_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe sidottaessa ComboBoxia vastuumyyjiin: " + ex.Message);
            }
        }

        private void BindTilausnroComboBox()
        {
            try
            {
                var tilaukset = dbContext.Tilaukset
                    .Select(t => new
                    {
                        t.TilausID
                    })
                    .ToList();
                TilausnroComboBox.ItemsSource = tilaukset;
                TilausnroComboBox.DisplayMemberPath = "TilausID";
                TilausnroComboBox.SelectedValuePath = "TilausID";
                TilausComboBox.ItemsSource = tilaukset;
                TilausComboBox.DisplayMemberPath = "TilausID";
                TilausComboBox.SelectedValuePath = "TilausID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe sidottaessa ComboBoxia tilauksiin: " + ex.Message);
            }
        }

        private void BindTuoteComboBox() 
        {
            try
            {
                var tuotteet = dbContext.Tuotteet
                    .Select(t => new 
                    {
                        t.TuoteID,
                        t.Nimi
                    })
                    .OrderBy(t => t.Nimi)
                    .ToList();
                TuoteComboBox.ItemsSource = tuotteet;
                TuoteComboBox.DisplayMemberPath = "Nimi";
                TuoteComboBox.SelectedValuePath = "TuoteID";
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Virhe sidottaessa ComboBoxia tuotteisiin: " + ex.Message);
            } 
        }
        #endregion

        #region PopulateDataGrids
        private void Populate_All() 
        {
            PopulatePostitoimipaikatDataGrid();
            PopulateAsiakkaatDataGrid();
            PopulateHenkilotDataGrid();
            PopulateTilausrivitDataGrid();
            PopulateTuotteetDataGrid();
        }
        
        private void PopulateAsiakkaatDataGrid()
        {
            try
            {
                var asiakkaat = dbContext.Asiakkaat
                    .Join(dbContext.Postitoimipaikat,
                        a => a.Postinumero,
                        p => p.Postinumero,
                        (a, p) => new
                        {
                            a.AsiakasID,
                            a.Nimi,
                            a.Osoite,
                            a.Postinumero,
                            p.Postitoimipaikka,
                            Luottoraja = a.Luottoraja.ToString().Replace(".", ",") ?? string.Empty,
                            a.Websivut,
                            a.Vastuumyyja
                        })
                    .ToList();

                var asiakkaat2 = asiakkaat
                    .GroupJoin(dbContext.Henkilot,
                    v => v.Vastuumyyja,
                    h => h.Henkilo_id,
                    (v, h) => new
                    {
                        v.AsiakasID,
                        v.Nimi,
                        v.Osoite,
                        v.Postinumero,
                        v.Postitoimipaikka,
                        v.Luottoraja,
                        v.Websivut,
                        Vastuumyyja = h.FirstOrDefault() != null
                            ? h.First().Etunimi + " " + h.First().Sukunimi
                            : string.Empty,
                        VastuumyyjaID = h.FirstOrDefault()?.Henkilo_id
                    })
                    .ToList();

                AsiakkaatDataGrid.ItemsSource = asiakkaat2;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe ladattaessa asiakkaita: " + ex.Message);
            }
        }

        private void PopulateHenkilotDataGrid()
        {
            try
            {
                var henkilot = dbContext.Henkilot
                    .Join(dbContext.Postitoimipaikat,
                    h => h.Postinumero,
                    p => p.Postinumero,
                    (h, p) => new
                    {
                        h.Henkilo_id,
                        h.Etunimi,
                        h.Sukunimi,
                        h.Osoite,
                        h.Esimies,
                        h.Postinumero,
                        h.Sahkoposti,
                        p.Postitoimipaikka
                    })
                    .ToList();
                HenkilotDataGrid.ItemsSource = henkilot;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe ladattaessa henkilöitä: " + ex.Message);
            }
        }

        private void PopulatePostitoimipaikatDataGrid()
        {
            try
            {
                var postitoimipaikat = dbContext.Postitoimipaikat
                    .Select(p => new
                    {
                        p.Postinumero,
                        p.Postitoimipaikka
                    })
                    .ToList();

                PostitoimipaikatDataGrid.ItemsSource = postitoimipaikat;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe ladattaessa postiosoitteita: " + ex.Message);
            }
        }

        private void PopulateTilausrivitDataGrid()
        {
            try
            {
                var tilausrivit = dbContext.Tilausrivit
                    .GroupJoin(dbContext.Tuotteet,
                    r => r.TuoteID,
                    t => t.TuoteID,
                    (r, t) => new
                    {
                        r.TilausID,
                        r.TilausriviID,
                        r.TuoteID,
                        Nimi = t.FirstOrDefault().Nimi ?? string.Empty,
                        r.Maara,
                        Ahinta = t.FirstOrDefault().Ahinta.ToString().Replace(".", ",") ?? string.Empty,
                        Summa = r.Summa.ToString().Replace(".", ",") ?? string.Empty
                    })
                    .ToList();
                TilausrivitDataGrid.ItemsSource = tilausrivit;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe ladattaessa tilausrivejä: " + ex.Message);
            }
        }

        private void PopulateTuotteetDataGrid() 
        {
            try
            {
                var tuotteet = dbContext.Tuotteet
                    .Select(t => new 
                    {
                        t.TuoteID,
                        t.Nimi,
                        Ahinta = t.Ahinta.ToString().Replace(".", ",") ?? string.Empty
                    })
                    .ToList();
                TuotteetDataGrid.ItemsSource = tuotteet;
            }
            catch(Exception ex) 
            {
                MessageBox.Show("Virhe ladattaessa tuotteita: " + ex.Message);
            } 
        }
        #endregion

        #region MiscMethods
        private void Clear_All()
        {
            //Clear everything on Asiakkaat
            VastuumyyjaComboBox.SelectedValue = null;
            NimiTextBox.Text = string.Empty;
            OsoiteTextBox.Text = string.Empty;
            PostinumeroTextBox.Text = string.Empty;
            PostitoimipaikkaTextBox.Text = string.Empty;
            LuottorajaTextBox.Text = string.Empty;
            WebsivutTextBox.Text = string.Empty;

            //Clear everything on Henkilöt
            EtunimiTextBox.Text = string.Empty;
            SukunimiTextBox.Text = string.Empty;
            HenkiloOsoiteTextBox.Text = string.Empty;
            HenkiloPostinumeroTextBox.Text = string.Empty;
            HenkiloPostitoimipaikkaTextBox.Text = string.Empty;
            SahkopostiTextBox.Text = string.Empty;
            EsimiesTextBox.Text = string.Empty;

            //Clear everything on Tilaukset
            TilausComboBox.SelectedValue = null;
            AsiakasComboBox.SelectedValue = null;
            TilausnumeroTextBox.Text = string.Empty;
            ToimAikaTextBox.Text = string.Empty;
            MaksettuTextBox.Text = string.Empty;
            LoppusummaTextBox.Text = string.Empty;
            AsiakkaanNumeroTextBox.Text = string.Empty;
            ToimitusosoiteTextBox.Text = string.Empty;
            ToimituspostinumeroTextBox.Text = string.Empty;
            ToimituspostitoimipaikkaTextBox.Text = string.Empty;
            TilauspvmDatePicker.SelectedDate = null;
            ToimituspvmDatePicker.SelectedDate = null;

            //Clear everything on Tilausrivit
            TilausnroComboBox.SelectedValue = null;
            TuoteComboBox.SelectedValue = null;
            TuotenroTextBox.Text = string.Empty;
            HintaTextBox.Text = string.Empty;
            MaaraTextBox.Text = string.Empty;
            SummaTextBox.Text = string.Empty;

            //Clear everything on Tuotteet
            TuotenimiTextBox.Text = string.Empty;
            TuotehintaTextBox.Text = string.Empty;

            //Reset all global ID's
            AsiakasID = null;
            Henkilo_id = null;
            TilausID = null;
            TilausriviID = null;
            TuoteID = null;

            //Reset all Save button texts
            TallennaAsiakas_Button.Content = "Tallenna asiakas";
            LisaaHenkilo_Button.Content = "Lisää henkilö";
            LisaaTilausrivi_Button.Content = "Lisää tilausrivi";
            TallennaTuote_Button.Content = "Tallenna tuote";

            //Reset isUpdate switch for the Save methods
            isUpdate = false;
        }

        private void ReadPostalCodesFromFile()
        {
            string filePath = string.Empty;
            var dialog = new OpenFileDialog();
            dialog.Filter = "PCF Data Files (PCF_*.dat)|PCF_*.dat";
            dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                filePath = dialog.FileName;
                
            }
            if (string.IsNullOrWhiteSpace(filePath))
            {
                MessageBox.Show("Polku ei voi olla tyhjä.");
                return;
            }

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Tiedostoa ei löydy: " + filePath);
                return;
            }

            try
            {
                var existingCodes = dbContext.Postitoimipaikat.ToList();
                if (existingCodes.Count > 0)
                {
                    dbContext.Postitoimipaikat.RemoveRange(existingCodes);
                    dbContext.SaveChanges();
                }

                using (var reader = new StreamReader(filePath, Encoding.GetEncoding("iso-8859-1")))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.Length < 48)
                            continue;

                        string postalCode = line.Substring(13, 5).Trim();
                        string postalPlace = line.Substring(18, 30).Trim();

                        if (!string.IsNullOrWhiteSpace(postalCode) && !string.IsNullOrWhiteSpace(postalPlace))
                        {
                            dbContext.Postitoimipaikat.Add(new Postitoimipaikat
                            {
                                Postinumero = postalCode,
                                Postitoimipaikka = postalPlace
                            });
                        }
                    }
                }
                dbContext.SaveChanges();
                MessageBox.Show("Postitoimipaikat ladattiin onnistuneesti.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe luettaessa tieodostoa: " + ex.Message);
            }
            finally 
            {
                PopulatePostitoimipaikatDataGrid();
            }
        }

        private string FindPostalPlace(string postalCode)
        {
            var postalPlaceEntry = dbContext.Postitoimipaikat
                .FirstOrDefault(p => p.Postinumero == postalCode);
            string postalPlace = postalPlaceEntry != null ? postalPlaceEntry.Postitoimipaikka : string.Empty;

            return postalPlace;
        }

        private bool AsiakasPostitoimipaikka()
        {
            string postalCode = PostinumeroTextBox.Text;
            string postalPlace = string.Empty;
            try
            {
                if (string.IsNullOrWhiteSpace(postalCode))
                {
                    MessageBox.Show("Postinumero ei voi olla tyhjä.");
                    return false;
                }
                postalPlace = FindPostalPlace(postalCode);
                if (postalPlace != null && postalPlace != string.Empty)
                {
                    PostitoimipaikkaTextBox.Text = postalPlace;
                    return true;
                }
                else
                {
                    PostitoimipaikkaTextBox.Text = string.Empty;
                    MessageBox.Show("Postinumeroa ei löydy tietokannasta.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe: " + ex.Message);
                return false;
            }
        }

        private bool HenkiloPostitoimipaikka()
        {
            string postalCode = HenkiloPostinumeroTextBox.Text;
            string postalPlace = string.Empty;
            try
            {
                if (string.IsNullOrWhiteSpace(postalCode))
                {
                    MessageBox.Show("Postinumero ei voi olla tyhjä.");
                    return false;
                }
                postalPlace = FindPostalPlace(postalCode);
                if (postalPlace != null && postalPlace != string.Empty)
                {
                    HenkiloPostitoimipaikkaTextBox.Text = postalPlace;
                    return true;
                }
                else
                {
                    HenkiloPostitoimipaikkaTextBox.Text = string.Empty;
                    MessageBox.Show("Postinumeroa ei löydy tietokannasta.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe: " + ex.Message);
                return false;
            }
        }

        private void AlterInvoiceState()
        {
            try
            {
                var tilaus = dbContext.Tilaukset
                    .FirstOrDefault(a => a.TilausID == TilausID);
                if (tilaus != null)
                {
                    tilaus.Maksettu = tilaus.Maksettu == false ? true : false;
                    MaksettuTextBox.Text = tilaus.Maksettu == false ? "Ei maksettu" : "Maksettu";
                    dbContext.Tilaukset.AddOrUpdate(tilaus);
                    dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Clear_All();
                MessageBox.Show("Virhe: " + ex.Message);
            }
        }

        private void DeleteOrderFromDatabase()
        {
            if (TilausComboBox.SelectedValue is null)
            {
                MessageBox.Show("Valitse poistettava tilaus!");
                return;
            }
            try
            {
                if (MessageBox.Show("Haluatko varmasti poistaa tilauksen ja sen tilausrivit?", "Information", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    TilausID = (int)TilausComboBox.SelectedValue;
                    var orderFromDatabase = dbContext.Tilaukset
                        .FirstOrDefault(o => o.TilausID == TilausID);
                    var orderLinesFromDatabase = dbContext.Tilausrivit
                        .ToList()
                        .Where(ol => ol.TilausID == TilausID)
                        .ToList();
                    if (orderFromDatabase != null)
                    {                        
                        if (orderLinesFromDatabase != null)
                        {
                            foreach (var line in orderLinesFromDatabase)
                            {
                                dbContext.Tilausrivit.Remove(line);
                            }
                        }
                        dbContext.Tilaukset.Remove(orderFromDatabase);
                        dbContext.SaveChanges();
                        MessageBox.Show("Tilaus ja sen tilausrivit poistettu onnistuneesti.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe tilauksen poistossa: " + ex.Message);
            }
            finally 
            {
                BindTilausnroComboBox();
                PopulateTilausrivitDataGrid();
                Clear_All();
            }
        }
        #endregion

        #region SaveMethods
        private void SaveCustomerToDatabase(bool isUpdate)
        {
            bool isSuccess = AsiakasPostitoimipaikka();
            if (isSuccess)
            {
                if (!isUpdate)
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(NimiTextBox.Text) ||
                            string.IsNullOrWhiteSpace(OsoiteTextBox.Text) ||
                            string.IsNullOrWhiteSpace(PostinumeroTextBox.Text) ||
                            string.IsNullOrWhiteSpace(LuottorajaTextBox.Text) ||
                            string.IsNullOrWhiteSpace(WebsivutTextBox.Text) ||
                            VastuumyyjaComboBox.SelectedValue is null)
                        {
                            throw new Exception("Kaikki kentät on täytettävä.");
                        }
                        var newCustomer = new Asiakkaat
                        {
                            Nimi = NimiTextBox.Text,
                            Osoite = OsoiteTextBox.Text,
                            Postinumero = PostinumeroTextBox.Text,
                            Vastuumyyja = (int)VastuumyyjaComboBox.SelectedValue,
                            Luottoraja = Decimal.Parse(LuottorajaTextBox.Text, new CultureInfo("fi-FI")),
                            Websivut = WebsivutTextBox.Text
                        };
                        if (newCustomer != null)
                        {
                            dbContext.Asiakkaat.Add(newCustomer);
                            dbContext.SaveChanges();
                            MessageBox.Show("Asiakas tallennettu onnistuneesti.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Virhe asiakkaan tallennuksessa: " + ex.Message);
                    }
                    finally
                    {
                        PopulateAsiakkaatDataGrid();
                        BindAsiakasComboBox();
                        Clear_All();
                    }
                }
                else if (MessageBox.Show("Haluatko varmasti päivittää tiedot?", "Information", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        var customerFromDatabase = dbContext.Asiakkaat
                            .FirstOrDefault(a => a.AsiakasID == AsiakasID);
                        if (customerFromDatabase != null)
                        {
                            customerFromDatabase.Nimi = NimiTextBox.Text;
                            customerFromDatabase.Osoite = OsoiteTextBox.Text;
                            customerFromDatabase.Postinumero = PostinumeroTextBox.Text;
                            customerFromDatabase.Vastuumyyja = (int)VastuumyyjaComboBox.SelectedValue;
                            customerFromDatabase.Luottoraja = Decimal.Parse(LuottorajaTextBox.Text, new CultureInfo("fi-FI"));
                            customerFromDatabase.Websivut = WebsivutTextBox.Text;
                            dbContext.Asiakkaat.AddOrUpdate(customerFromDatabase);
                            dbContext.SaveChanges();
                            MessageBox.Show("Asiakas päivitetty onnistuneesti.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Virhe tietojen päivittämisessä: " + ex.Message);
                    }
                    finally
                    {
                        PopulateAsiakkaatDataGrid();
                        BindAsiakasComboBox();
                        Clear_All();
                    }
                }
            }
        }

        private void SavePersonToDatabase(bool isUpdate)
        {
            bool isSuccess = HenkiloPostitoimipaikka();
            if (isSuccess)
            {
                if (!isUpdate)
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(EtunimiTextBox.Text) ||
                            string.IsNullOrWhiteSpace(SukunimiTextBox.Text) ||
                            string.IsNullOrWhiteSpace(HenkiloOsoiteTextBox.Text) ||
                            string.IsNullOrWhiteSpace(HenkiloPostinumeroTextBox.Text) ||
                            string.IsNullOrWhiteSpace(EsimiesTextBox.Text) ||
                            string.IsNullOrWhiteSpace(SahkopostiTextBox.Text))
                        {
                            throw new Exception("Kaikki kentät on täytettävä.");
                        }
                        var newPerson = new Henkilot
                        {
                            Etunimi = EtunimiTextBox.Text,
                            Sukunimi = SukunimiTextBox.Text,
                            Osoite = HenkiloOsoiteTextBox.Text,
                            Esimies = Int32.Parse(EsimiesTextBox.Text),
                            Postinumero = HenkiloPostinumeroTextBox.Text,
                            Sahkoposti = SahkopostiTextBox.Text
                        };
                        if (newPerson != null)
                        {
                            dbContext.Henkilot.Add(newPerson);
                            dbContext.SaveChanges();
                            MessageBox.Show("Henkilö tallennettu onnistuneesti.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Virhe henkilön tallennuksessa: " + ex.Message);
                    }
                    finally
                    {
                        PopulateHenkilotDataGrid();
                        BindVastuumyyjaComboBox();
                        Clear_All();
                    }

                }
                else if (MessageBox.Show("Haluatko varmasti päivittää tiedot?", "Information", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        var personFromDatabase = dbContext.Henkilot
                            .FirstOrDefault(h => h.Henkilo_id == Henkilo_id);
                        if (personFromDatabase != null)
                        {
                            personFromDatabase.Etunimi = EtunimiTextBox.Text;
                            personFromDatabase.Sukunimi = SukunimiTextBox.Text;
                            personFromDatabase.Osoite = HenkiloOsoiteTextBox.Text;
                            personFromDatabase.Postinumero = HenkiloPostinumeroTextBox.Text;
                            personFromDatabase.Esimies = Int32.Parse(EsimiesTextBox.Text);
                            personFromDatabase.Sahkoposti = SahkopostiTextBox.Text;
                            dbContext.Henkilot.AddOrUpdate(personFromDatabase);
                            dbContext.SaveChanges();
                            MessageBox.Show("Henkilö päivitetty onnistuneesti.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Virhe tietojen päivittämisessä: " + ex.Message);
                    }
                    finally
                    {
                        PopulateHenkilotDataGrid();
                        BindVastuumyyjaComboBox();
                        Clear_All();
                    }
                }
            }
        }

        private void SaveOrderToDatabase()
        {
            try
            {
                if (AsiakasComboBox.SelectedValue is null ||
                    TilauspvmDatePicker.SelectedDate is null ||
                    ToimituspvmDatePicker.SelectedDate is null)
                {
                    throw new Exception("Kaikki kentät on täytettävä.");
                }
                AsiakasID = (int)AsiakasComboBox.SelectedValue;
                var currentCustomer = dbContext.Asiakkaat
                    .FirstOrDefault(c => c.AsiakasID == AsiakasID);
                decimal totalInvoices = 0;
                if (currentCustomer != null)
                {
                    var unpaidOrders = dbContext.Tilaukset
                        .ToList()
                        .Where(o => o.AsiakasID == AsiakasID)
                        .ToList()
                        .Where(o => o.Maksettu == false)
                        .ToList();
                    foreach (var unpaid in unpaidOrders)
                    {
                        totalInvoices += unpaid.Loppusumma;
                    }
                }
                if(totalInvoices >= currentCustomer.Luottoraja) 
                {
                    throw new Exception("Maksamattomien laskujen määrä on suurempi tai yhtäsuuri kuin asiakkaan luottoraja!");
                }
                
                var newOrder = new Tilaukset
                {
                    AsiakasID = AsiakasID,
                    Toimitusosoite = ToimitusosoiteTextBox.Text,
                    Postinumero = ToimituspostinumeroTextBox.Text,
                    Tilauspvm = TilauspvmDatePicker.SelectedDate,
                    Toimituspvm = ToimituspvmDatePicker.SelectedDate
                };

                if (newOrder != null)
                {
                    dbContext.Tilaukset.Add(newOrder);
                    dbContext.SaveChanges();
                    TilausnumeroTextBox.Text = newOrder.TilausID.ToString();
                    ToimAikaTextBox.Text = newOrder.Toimituspvm.HasValue && newOrder.Tilauspvm.HasValue
                        ? (newOrder.Toimituspvm.Value - newOrder.Tilauspvm.Value).Days.ToString()
                        : string.Empty;
                    MaksettuTextBox.Text = newOrder.Maksettu == false ? "Ei maksettu" : "Maksettu";
                    LoppusummaTextBox.Text = newOrder.Loppusumma.ToString().Replace(".",",");
                    MessageBox.Show("Tilaus tallennettu onnistuneesti.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe tilausta tallennettaessa: " + ex.Message);
            }
            finally 
            {
                BindTilausnroComboBox();
            }
        }

        private void SaveOrderLineToDatabase(bool isUpdate)
        {
            if (!isUpdate)
            {
                try
                {
                    if (TilausnroComboBox.SelectedValue is null ||
                        TuoteComboBox.SelectedValue is null ||
                        string.IsNullOrWhiteSpace(TuotenroTextBox.Text) ||
                        string.IsNullOrWhiteSpace(HintaTextBox.Text) ||
                        string.IsNullOrWhiteSpace(MaaraTextBox.Text))
                    {
                        throw new Exception("Kaikki kentät on täytettävä.");
                    }
                    TilausID = (int)TilausnroComboBox.SelectedValue;
                    TuoteID = (int)TuoteComboBox.SelectedValue;
                    var order = dbContext.Tilaukset
                        .FirstOrDefault(o => o.TilausID == TilausID);
                    AsiakasID = (int?)order.AsiakasID;
                    if(AsiakasID is null) 
                    {
                        throw new Exception("Asiakas on poistettu, ei voi lisätä uutta tilausriviä.");
                    }
                    var currentCustomer = dbContext.Asiakkaat
                        .FirstOrDefault(c => c.AsiakasID == AsiakasID);
                    var product = dbContext.Tuotteet
                        .FirstOrDefault(p => p.TuoteID == TuoteID);
                    var price = product.Ahinta ?? 0;
                    var amount = Int32.Parse(MaaraTextBox.Text);
                    var sum = amount * price;
                    decimal totalInvoices = 0;
                    if (currentCustomer != null)
                    {
                        var unpaidOrders = dbContext.Tilaukset
                            .ToList()
                            .Where(o => o.AsiakasID == AsiakasID)
                            .ToList()
                            .Where(o => o.Maksettu == false)
                            .ToList();
                        foreach (var unpaid in unpaidOrders)
                        {
                            totalInvoices += unpaid.Loppusumma;
                        }
                    }
                    if (totalInvoices + sum > currentCustomer.Luottoraja)
                    {
                        throw new Exception("Maksamattomien laskujen määrä on suurempi tai yhtäsuuri kuin asiakkaan luottoraja!");
                    }
                    var newOrderLine = new Tilausrivit
                    {
                        TilausID = TilausID,
                        TuoteID = TuoteID,
                        Maara = amount,
                        Summa = sum
                    };
                    if (newOrderLine != null && order != null)
                    {
                        order.Loppusumma += newOrderLine.Summa ?? 0; 
                        dbContext.Tilausrivit.Add(newOrderLine);
                        dbContext.Tilaukset.AddOrUpdate(order);
                        dbContext.SaveChanges();
                        MessageBox.Show("Tilausrivi tallennettu onnistuneesti.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Virhe tilausriviä tallennettaessa: " + ex.Message);
                }
                finally 
                {
                    PopulateTilausrivitDataGrid();
                    Clear_All();
                }
            }
            else if (MessageBox.Show("Haluatko varmasti päivittää tiedot?", "Information", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    TilausID = (int)TilausnroComboBox.SelectedValue;
                    TuoteID = (int)TuoteComboBox.SelectedValue;
                    var order = dbContext.Tilaukset
                        .FirstOrDefault(o => o.TilausID == TilausID);
                    AsiakasID = (int?)order.AsiakasID;
                    if(AsiakasID is null) 
                    {
                        throw new Exception("Asiakas on poistettu, ei voi muokata tilausriviä.");
                    }
                    var currentCustomer = dbContext.Asiakkaat
                        .FirstOrDefault(c => c.AsiakasID == AsiakasID);
                    var product = dbContext.Tuotteet
                        .FirstOrDefault(p => p.TuoteID == TuoteID);
                    decimal? price = product.Ahinta ?? 0;
                    var amount = Int32.Parse(MaaraTextBox.Text);
                    var sum = amount * price;
                    var orderLineFromDatabase = dbContext.Tilausrivit
                        .FirstOrDefault(ol => ol.TilausriviID == TilausriviID);
                    decimal totalInvoices = 0;
                    if (currentCustomer != null)
                    {
                        var unpaidOrders = dbContext.Tilaukset
                            .ToList()
                            .Where(o => o.AsiakasID == AsiakasID)
                            .ToList()
                            .Where(o => o.Maksettu == false)
                            .ToList();
                        foreach (var unpaid in unpaidOrders)
                        {
                            totalInvoices += unpaid.Loppusumma;
                        }
                    }
                    if (totalInvoices - orderLineFromDatabase.Summa + sum > currentCustomer.Luottoraja)
                    {
                        throw new Exception("Maksamattomien laskujen määrä on suurempi tai yhtäsuuri kuin asiakkaan luottoraja!");
                    }
                    if (orderLineFromDatabase != null)
                    {
                        orderLineFromDatabase.TilausID = TilausID;
                        orderLineFromDatabase.TuoteID = TuoteID;
                        orderLineFromDatabase.Maara = amount;
                        order.Loppusumma -= orderLineFromDatabase.Summa ?? 0;
                        orderLineFromDatabase.Summa = sum;
                        order.Loppusumma += orderLineFromDatabase.Summa ?? 0;
                        SummaTextBox.Text = orderLineFromDatabase.Summa.ToString().Replace(".", ",");
                        dbContext.Tilausrivit.AddOrUpdate(orderLineFromDatabase);
                        dbContext.SaveChanges();
                        MessageBox.Show("Tilausrivi päivitetty onnistuneesti.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Virhe tietojen päivittämisessä: " + ex.Message);
                }
                finally 
                {
                    PopulateTilausrivitDataGrid();
                    Clear_All();
                }
            }
        }

        private void SaveProductToDatabase(bool isUpdate)
        {
            if (!isUpdate)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(TuotenimiTextBox.Text) ||
                       string.IsNullOrWhiteSpace(TuotehintaTextBox.Text))
                    {
                        throw new Exception("Kaikki kentät on täytettävä.");
                    }
                    var newProduct = new Tuotteet
                    {
                        Nimi = TuotenimiTextBox.Text,
                        Ahinta = Decimal.Parse(TuotehintaTextBox.Text, new CultureInfo("fi-FI")),
                    };
                    if (newProduct != null)
                    {
                        dbContext.Tuotteet.Add(newProduct);
                        dbContext.SaveChanges();
                        MessageBox.Show("Tuote tallennettu onnistuneesti.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Virhe tuotetta tallennettaessa: " + ex.Message);
                }
                finally 
                {
                    PopulateTuotteetDataGrid();
                    BindTuoteComboBox();
                    Clear_All();
                }
            }
            else if (MessageBox.Show("Haluatko varmasti päivittää tiedot?", "Information", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var productFromDatabase = dbContext.Tuotteet
                        .FirstOrDefault(a => a.TuoteID == TuoteID);
                    if (productFromDatabase != null)
                    {
                        productFromDatabase.Nimi = TuotenimiTextBox.Text;
                        productFromDatabase.Ahinta = Decimal.Parse(TuotehintaTextBox.Text, new CultureInfo("fi-FI"));
                        dbContext.Tuotteet.AddOrUpdate(productFromDatabase);
                        dbContext.SaveChanges();
                        MessageBox.Show("Tuote päivitetty onnistuneesti.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Virhe tietojen päivittämisessä: " + ex.Message);
                }
                finally 
                {
                    PopulateTuotteetDataGrid();
                    BindTuoteComboBox();
                    Clear_All();
                }
            }
        }
        #endregion

        #region ButtonClickEvents
        private void TallennaAsiakasButton_Click(object sender, RoutedEventArgs e)
        {            
            SaveCustomerToDatabase(isUpdate);
        }

        private void HaePostitoimipaikkaButton_Click(object sender, RoutedEventArgs e)
        {
            AsiakasPostitoimipaikka();
        }

        private void LisaaHenkilo_Button_Click(object sender, RoutedEventArgs e)
        {
            SavePersonToDatabase(isUpdate);
        }

        private void HaeHenkilonPostitoimipaikka_Button_Click(object sender, RoutedEventArgs e)
        {
            HenkiloPostitoimipaikka();
        }

        private void OpenFileButton_Click(object sender, RoutedEventArgs e)
        {
            ReadPostalCodesFromFile();
        }

        private void LuoTilaus_Button_Click(object sender, RoutedEventArgs e)
        {
            SaveOrderToDatabase();
        }

        private void MuutaLaskunTila_ButtonClick(object sender, RoutedEventArgs e)
        {
            AlterInvoiceState();
        }

        private void LisaaTilausrivi_Button_Click(object sender, RoutedEventArgs e)
        {
            SaveOrderLineToDatabase(isUpdate);
        }

        private void TallennaTuote_Button_Click(object sender, RoutedEventArgs e)
        {
            SaveProductToDatabase(isUpdate);
        }

        private void TyhjennaAsiakkaanKentat_Button_Click(object sender, RoutedEventArgs e)
        {
            Clear_All();
        }

        private void TyhjennaHenkilonKentat_Button_Click(object sender, RoutedEventArgs e)
        {
            Clear_All();
        }

        private void TyhjennaTilauksenKentat_Button_Click(object sender, RoutedEventArgs e)
        {
            Clear_All();
        }

        private void TyhjennaTilausrivinKentat_Button_Click(object sender, RoutedEventArgs e)
        {
            Clear_All();
        }

        private void TyhjennaTuotteenKentat(object sender, RoutedEventArgs e)
        {
            Clear_All();
        }

        private void PoistaTilaus_Button_Click(object sender, RoutedEventArgs e)
        {
            DeleteOrderFromDatabase();
        }
        #endregion

        #region ComboBoxSelectionChangedEvents
        private void AsiakasComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (AsiakasComboBox.SelectedValue == null)
                    return;
                AsiakasID = (int)AsiakasComboBox.SelectedValue;
                var asiakas = dbContext.Asiakkaat
                    .FirstOrDefault(a => a.AsiakasID == AsiakasID);
                if (asiakas != null)
                {
                    AsiakkaanNumeroTextBox.Text = asiakas.AsiakasID.ToString();
                    ToimitusosoiteTextBox.Text = asiakas.Osoite;
                    ToimituspostinumeroTextBox.Text = asiakas.Postinumero;
                    ToimituspostitoimipaikkaTextBox.Text = FindPostalPlace(asiakas.Postinumero);
                }
            }
            catch (Exception ex)
            {
                Clear_All();
                MessageBox.Show("Virhe ladattaessa asiakastietoja: " + ex.Message);
            }
        }

        private void TilausComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (TilausComboBox.SelectedValue is null)
                    return;
                TilausID = (int)TilausComboBox.SelectedValue;
                var tilaus = dbContext.Tilaukset
                    .FirstOrDefault(a => a.TilausID == TilausID);
                if (tilaus != null)
                {
                    TilausnumeroTextBox.Text = tilaus.TilausID.ToString();
                    AsiakasComboBox.SelectedValue = (int?)tilaus.AsiakasID;
                    ToimAikaTextBox.Text = tilaus.Toimituspvm.HasValue && tilaus.Tilauspvm.HasValue
                        ? (tilaus.Toimituspvm.Value - tilaus.Tilauspvm.Value).Days.ToString()
                        : string.Empty;
                    MaksettuTextBox.Text = tilaus.Maksettu == false ? "Ei maksettu" : "Maksettu";
                    LoppusummaTextBox.Text = tilaus.Loppusumma.ToString().Replace(".", ",");
                    AsiakkaanNumeroTextBox.Text = AsiakasComboBox.SelectedValue?.ToString() ?? string.Empty;
                    ToimitusosoiteTextBox.Text = tilaus.Toimitusosoite.ToString();
                    ToimituspostinumeroTextBox.Text = tilaus.Postinumero;
                    ToimituspostitoimipaikkaTextBox.Text = FindPostalPlace(tilaus.Postinumero);
                    TilauspvmDatePicker.SelectedDate = tilaus.Tilauspvm;
                    ToimituspvmDatePicker.SelectedDate = tilaus.Toimituspvm;
                }
            }
            catch (Exception ex)
            {
                Clear_All();
                MessageBox.Show("Virhe ladattaessa tilauksen tietoja: " + ex.Message);
            }
        }

        private void TuoteComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try 
            {
                if(TuoteComboBox.SelectedValue is null)
                    return;
                TuoteID = (int)TuoteComboBox.SelectedValue;
                var tuote = dbContext.Tuotteet
                    .FirstOrDefault(t => t.TuoteID == TuoteID);
                if (tuote != null) 
                { 
                    TuotenroTextBox.Text = tuote.TuoteID.ToString();
                    HintaTextBox.Text = tuote.Ahinta.ToString().Replace(".",",");
                }
            }
            catch (Exception ex) 
            {
                Clear_All();
                MessageBox.Show("Virhe ladattaessa tuotetietoja: " + ex.Message);
            }
        }
        #endregion

        #region TextBoxPreviewKeyDownEvents
        private void PostinumeroTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AsiakasPostitoimipaikka();
            }
        }

        private void HenkiloPostinumeroTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                HenkiloPostitoimipaikka();
            }
        }

        private void MaaraTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                decimal sum = Int32.Parse(MaaraTextBox.Text) * Decimal.Parse(HintaTextBox.Text, new CultureInfo("fi-FI"));
                SummaTextBox.Text = sum.ToString().Replace(".",",");
            }
        }
        #endregion

        #region DataGridSelectedCellsChangedEvents
        private void AsiakkaatDataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            try
            {
                DataGrid grid = (DataGrid)sender;
                if (grid.SelectedCells.Count > 0 && grid.CurrentItem != null)
                {
                    dynamic selectedRow = grid.CurrentItem;

                    if (AsiakkaatDataGrid.Items.Count > 0)
                    {
                        if (grid.SelectedCells[0].Column.DisplayIndex == 0)
                        {
                            AsiakasID = selectedRow.AsiakasID;
                            NimiTextBox.Text = selectedRow.Nimi;
                            OsoiteTextBox.Text = selectedRow.Osoite;
                            PostinumeroTextBox.Text = selectedRow.Postinumero;
                            PostitoimipaikkaTextBox.Text = selectedRow.Postitoimipaikka;
                            VastuumyyjaComboBox.SelectedValue = selectedRow.VastuumyyjaID ?? null;
                            LuottorajaTextBox.Text = selectedRow.Luottoraja.ToString();
                            WebsivutTextBox.Text = selectedRow.Websivut;
                            TallennaAsiakas_Button.Content = "Päivitä tiedot";
                            isUpdate = true;
                        }
                        else if (grid.SelectedCells[0].Column.DisplayIndex == 1) 
                        {
                            if (MessageBox.Show("Haluatko varmasti poistaa asiakkaan?", "Information", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                AsiakasID = selectedRow.AsiakasID;
                                var customerFromDatabase = dbContext.Asiakkaat
                                    .FirstOrDefault(a => a.AsiakasID == AsiakasID);
                                if (customerFromDatabase != null) 
                                {
                                    dbContext.Asiakkaat.Remove(customerFromDatabase);
                                    dbContext.SaveChanges();
                                    Clear_All();
                                    MessageBox.Show("Asiakas poistettu onnistuneesti.");
                                }
                            }
                        } 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe: " + ex.Message);
            }
            finally 
            {
                BindAsiakasComboBox();
                PopulateAsiakkaatDataGrid();
            }
        }

        private void HenkilotDataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            try
            {
                DataGrid grid = (DataGrid)sender;
                if (grid.SelectedCells.Count > 0 && grid.CurrentItem != null)
                {
                    dynamic selectedRow = grid.CurrentItem;

                    if (HenkilotDataGrid.Items.Count > 0)
                    {
                        if (grid.SelectedCells[0].Column.DisplayIndex == 0)
                        {
                            Henkilo_id = selectedRow.Henkilo_id;
                            EtunimiTextBox.Text = selectedRow.Etunimi;
                            SukunimiTextBox.Text = selectedRow.Sukunimi;
                            HenkiloOsoiteTextBox.Text = selectedRow.Osoite;
                            HenkiloPostinumeroTextBox.Text = selectedRow.Postinumero;
                            HenkiloPostitoimipaikkaTextBox.Text = selectedRow.Postitoimipaikka;
                            SahkopostiTextBox.Text = selectedRow.Sahkoposti;
                            EsimiesTextBox.Text = selectedRow.Esimies.ToString();
                            LisaaHenkilo_Button.Content = "Päivitä tiedot";
                            isUpdate = true;
                        }
                        else if (grid.SelectedCells[0].Column.DisplayIndex == 1)
                        {
                            if (MessageBox.Show("Haluatko varmasti poistaa henkilön?", "Information", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                Henkilo_id = selectedRow.Henkilo_id;
                                var personFromDatabase = dbContext.Henkilot
                                    .FirstOrDefault(h => h.Henkilo_id == Henkilo_id);
                                var customersFromDatabase = dbContext.Asiakkaat
                                    .ToList()
                                    .Where(v => v.Vastuumyyja == Henkilo_id)
                                    .ToList();
                                if (personFromDatabase != null)
                                {
                                    if (customersFromDatabase != null) 
                                    {
                                        foreach(var cust in customersFromDatabase) 
                                        {
                                            cust.Vastuumyyja = null;
                                            dbContext.Asiakkaat.AddOrUpdate(cust);
                                        }
                                    }                                    
                                    dbContext.Henkilot.Remove(personFromDatabase);
                                    dbContext.SaveChanges();
                                    Clear_All();
                                    MessageBox.Show("Henkilö poistettu onnistuneesti.");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe: " + ex.Message);
            }
            finally 
            {
                PopulateAsiakkaatDataGrid();
                PopulateHenkilotDataGrid();
                BindVastuumyyjaComboBox();
            }
        }

        private void TilausrivitDataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            try
            {
                DataGrid grid = (DataGrid)sender;
                if (grid.SelectedCells.Count > 0 && grid.CurrentItem != null)
                {
                    dynamic selectedRow = grid.CurrentItem;

                    if (TilausrivitDataGrid.Items.Count > 0)
                    {
                        if (grid.SelectedCells[0].Column.DisplayIndex == 0)
                        {
                            TilausriviID = selectedRow.TilausriviID;
                            TilausnroComboBox.SelectedValue = selectedRow.TilausID;
                            TuoteComboBox.SelectedValue = selectedRow.TuoteID ?? null;
                            TuotenroTextBox.Text = selectedRow.TuoteID.ToString() ?? string.Empty;
                            MaaraTextBox.Text = selectedRow.Maara.ToString();
                            HintaTextBox.Text = selectedRow.Ahinta.ToString() ?? string.Empty;
                            SummaTextBox.Text = selectedRow.Summa.ToString();
                            LisaaTilausrivi_Button.Content = "Päivitä tiedot";
                            isUpdate = true;
                        }
                        else if (grid.SelectedCells[0].Column.DisplayIndex == 1)
                        {
                            if (MessageBox.Show("Haluatko varmasti poistaa tilausrivin?", "Information", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                TilausriviID = selectedRow.TilausriviID;
                                var orderLineFromDatabase = dbContext.Tilausrivit
                                    .FirstOrDefault(a => a.TilausriviID == TilausriviID);
                                TilausID = selectedRow.TilausID;
                                var order = dbContext.Tilaukset
                                    .FirstOrDefault(o => o.TilausID == TilausID);
                                if (orderLineFromDatabase != null && order != null)
                                {
                                    order.Loppusumma -= orderLineFromDatabase.Summa ?? 0;
                                    dbContext.Tilausrivit.Remove(orderLineFromDatabase);
                                    dbContext.Tilaukset.AddOrUpdate(order);
                                    dbContext.SaveChanges();
                                    Clear_All();
                                    MessageBox.Show("Tilausrivi poistettu onnistuneesti.");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Virhe: " + ex.Message);
            }
            finally 
            {
                PopulateTilausrivitDataGrid();
            }
        }

        private void TuotteetDataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            try
            {
                DataGrid grid = (DataGrid)sender;
                if (grid.SelectedCells.Count > 0 && grid.CurrentItem != null)
                {
                    dynamic selectedRow = grid.CurrentItem;

                    if (TuotteetDataGrid.Items.Count > 0)
                    {
                        if (grid.SelectedCells[0].Column.DisplayIndex == 0)
                        {
                            TuoteID = selectedRow.TuoteID;
                            TuotenimiTextBox.Text = selectedRow.Nimi;
                            TuotehintaTextBox.Text = selectedRow.Ahinta.ToString();
                            TallennaTuote_Button.Content = "Päivitä tiedot";
                            isUpdate = true;
                        }
                        else if (grid.SelectedCells[0].Column.DisplayIndex == 1)
                        {
                            if (MessageBox.Show("Haluatko varmasti poistaa tuotteen?", "Information", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                TuoteID = selectedRow.TuoteID;
                                var productFromDatabase = dbContext.Tuotteet
                                    .FirstOrDefault(t => t.TuoteID == TuoteID);
                                var orderLinesFromDatabase = dbContext.Tilausrivit
                                    .ToList()
                                    .Where(r => r.TuoteID == TuoteID)
                                    .ToList();
                                if (productFromDatabase != null)
                                {
                                    if(orderLinesFromDatabase != null) 
                                    {
                                        foreach (var line in orderLinesFromDatabase) 
                                        {
                                            line.TuoteID = null;
                                            dbContext.Tilausrivit.AddOrUpdate(line);
                                        }
                                    }
                                    dbContext.Tuotteet.Remove(productFromDatabase);
                                    dbContext.SaveChanges();
                                    Clear_All();
                                    MessageBox.Show("Tuote poistettu onnistuneesti.");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {                
                MessageBox.Show("Virhe: " + ex.Message);
            }
            finally 
            {
                BindTuoteComboBox();
                PopulateTilausrivitDataGrid();
                PopulateTuotteetDataGrid();
            }
        }
        #endregion
    }
}
