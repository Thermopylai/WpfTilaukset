# Harjoitus 4-2: WPF Tilaukset (WpfTilaukset)

Kurssityö/harjoitus kurssilta **“Tietokantasovellusten kehittäminen Visual Studiolla”**.  
Tässä projektissa rakennetaan **WPF-ympäristössä** toimiva tietokantasovellus, jolla hallitaan yksinkertaista **tilausten, asiakkaiden ja tuotteiden** kokonaisuutta ennen siirtymistä **ASP.NET MVC 5** -kehikon opiskeluun.

## Mitä sovellus tekee?

Sovellus on Windows-työpöytäsovellus, joka käyttää SQL Server -tietokantaa ja tarjoaa CRUD-toiminnot (luonti, luku, muokkaus, poisto) seuraaville kokonaisuuksille:

- `Asiakkaat` (asiakastiedot + luottoraja + vastuuhenkilö)
- `Henkilot` (myyjät/vastuuhenkilöt)
- `Postitoimipaikat` (postinumero + postitoimipaikka; voidaan tuoda tiedostosta)
- `Tilaukset` (tilauspvm, toimituspvm, toimitusosoite, maksettu, loppusumma)
- `Tilausrivit` (tuote, määrä, summa)
- `Tuotteet` (nimi, á-hinta; skeemassa myös `Kuva`-sarake)

Lisäksi mukana on muutama “liiketoimintasääntö”:
- Luottorajatarkistus: uusia tilauksia/tilausrivejä ei saa lisätä, jos **maksamattomien laskujen** yhteissumma ylittää asiakkaan luottorajan.
- Laskun maksutilan vaihto: tilauksen `Maksettu`-kenttää voi vaihtaa (Ei maksettu ↔ Maksettu).
- Postitoimipaikat voidaan tuoda **PCF_*.dat**-muotoisesta tiedostosta (tyhjentää ja lataa uudelleen taulun sisällön).

## Teknologiat ja toteutus

- **.NET Framework 4.8.1**
- **WPF (XAML)** käyttöliittymä: `DataGrid`, `ComboBox`, `TextBox`, tapahtumakäsittelijät
- **Entity Framework 6 (Database First)**  
  - DbContext: `TilausDBEntities`
  - Paketti: `EntityFramework 6.5.1` (ks. `packages.config`)
- **SQL Server** (yhteys määritellään `App.config`-tiedostossa)

## Projektin rakenne (olennaiset tiedostot)

- `MainWindow.xaml` / `MainWindow.xaml.cs` – käyttöliittymä ja suurin osa sovelluslogiikasta
- `App.config` – yhteysmerkkijono (connection string)
- `TilausDB.edmx` – EF Database First -malli
- `TilausDB.edmx.sql` – tietokannan taulujen/avainten luontiskripti

## Käyttöönotto (kehitysympäristö)

### 1) Esivaatimukset
- Visual Studio (esim. Community)
- .NET Framework 4.8.1 -kehityskomponentit
- SQL Server / SQL Server Express (tai muu instanssi, johon saat luotua tietokannan)

### 2) Tietokannan luonti
1. Luo tietokanta nimellä `TilausDB` (tai käytä omaa nimeä ja päivitä yhteysmerkkijono).
2. Aja skripti `TilausDB.edmx.sql` SQL Serverissä (esim. SSMS:llä).  
   Skripti luo taulut ja relaatiot.

### 3) Yhteysmerkkijonon päivittäminen
Avaa `App.config` ja muokkaa `TilausDBEntities`-yhteys omaan SQL Server -instanssiisi sopivaksi.

- Tiedosto: `App.config`
- Kohta: `<connectionStrings> ... name="TilausDBEntities" ...`

Huom:
- Projekti on oletuksena tehty **Windows Integrated Security** -kirjautumisella.
- Jos käytät eri instanssia / eri tietokannan nimeä, päivitä `data source=` ja `initial catalog=`.

### 4) Aja sovellus
- Avaa projekti Visual Studiolla ja käynnistä (F5).

## Postitoimipaikkojen tuonti (PCF_*.dat)

Sovelluksessa on toiminto, jolla `Postitoimipaikat`-taulu täytetään tiedostosta:
- Valitse `PCF_*.dat`-tiedosto (sovellus lukee rivikohtaisesti postinumeron ja paikkakunnan).
- Nykyiset postitoimipaikat poistetaan ja tiedot tuodaan uudelleen.

## Oppimistavoitteet (miksi tämä projekti tehtiin?)

Tämän harjoituksen tavoitteena oli harjoitella erityisesti:

- WPF-käyttöliittymän rakentamista (XAML + code-behind)
- Tietojen näyttämistä ja valintaa (`DataGrid`, `ComboBox`) sekä käyttöliittymätapahtumia
- Entity Frameworkin käyttöä **Database First** -mallilla (`.edmx`)
- LINQ-kyselyitä, join/group join -rakenteita ja perusvalidointeja
- Tietokantasovelluksen peruslogiikkaa: CRUD + yksinkertaiset liiketoimintasäännöt (luottoraja, maksettu-tila)
- Tiedoston lukemista ja datan tuontia tietokantaan (postitoimipaikat)
- Kulttuurikohtaista lukujen käsittelyä (`fi-FI`, pilkku/desimaalit)

Samalla projekti toimii “siltana” kohti seuraavaa vaihetta: vastaavien toiminnallisuuksien toteuttamista web-sovelluksena **ASP.NET MVC 5** -ympäristössä.

## Tulevaisuuden kehitysideoita

Mahdollisia jatkokehityskohtia (sekä teknisiä että oppimisen kannalta hyödyllisiä):

- Siirtyminen selkeämpään arkkitehtuuriin: **MVVM** (ViewModelit, Commands, DataBinding) code-behindin sijaan
- Validointien parantaminen (esim. `IDataErrorInfo`/`INotifyDataErrorInfo`, selkeämmät virheilmoitukset UI:ssa)
- Suorituskyky ja käytettävyys:
  - vähemmän `.ToList()` + `Where()` -ketjutusta (enemmän suoraan EF-kyselyinä)
  - hakutoiminnot ja suodattimet DataGrid-näkymiin
- Tuotteiden `Kuva`-kentän käyttöönotto (kuvan tallennus ja näyttö)
- Poistojen kehittäminen:
  - “soft delete” (esim. `IsDeleted`) ja roskakori
- Testattavuus:
  - yksikkötestit liiketoimintasäännöille (luottoraja, loppusumman laskenta)
- Porttaus webiin:
  - sama tietomalli/CRUD toteutettuna **ASP.NET MVC 5** -sovelluksena

## Lisenssi / huomioita

Tämä on opiskeluprojekti/kurssiharjoitus. Voit käyttää tätä omana harjoitusalustanasi ja jatkokehittää vapaasti (tarvittaessa lisää projektiin erillinen lisenssitiedosto, jos haluat määritellä käyttöehdot selkeästi).