Marrakech Street Food – Digitalt ordresystem
Projektbeskrivelse
Dette projekt er udviklet som en del af datamatikeruddannelsen på UCL Erhvervsakademi og Professionshøjskole.

Projektet tager udgangspunkt i Marrakech Street Food, hvor manuel registrering af kundeordrer kan medføre misforståelser mellem kasse- og køkkenpersonalet.

Formålet er at udvikle et digitalt ordresystem, der understøtter en mere struktureret og ensartet registrering og håndtering af kundeordrer.

Funktionalitet
Systemet er udviklet med udgangspunkt i fire use cases:

UC01 – Opret ordre
Oprette en ny kundeordre.
Generere et unikt ordrenummer ved lagring.
Beregne og vise ordrens samlede pris.
Gemme ordren i SQL Server.
UC02 – Registrer produkter og tilpas ordre
Tilføje flere produkter til samme ordre.
Vælge protein og smørelse.
Fravælge ingredienser.
Fjerne produkter fra en endnu ikke gemt ordre.
Gemme produkternes tilpasninger på de enkelte ordrelinjer.
UC03 – Annuller ordre
Fremsøge en eksisterende ordre.
Kontrollere ordrens status.
Bekræfte annulleringen.
Ændre status til Cancelled.
Forhindre annullering af afsluttede og allerede annullerede ordrer.
UC04 – Søg ordre
Søge efter en ordre via ordrenummer.
Vise ordreoplysninger og tilhørende ordrelinjer.
Vise produkt- og tilpasnings-ID'er.
Håndtere ugyldige og ikke-eksisterende ordrenumre.
UC03 og UC04 er samlet i samme brugergrænseflade.

Anvendte teknologier
C#
.NET
Windows Presentation Foundation (WPF)
XAML
MVVM (Model-View-ViewModel)
ADO.NET
Microsoft SQL Server
SQL Server Management Studio (SSMS)
Git og GitHub
Projektstruktur
Solution indeholder blandt andet følgende projekter:

MSF
Class Library med systemets centrale funktionalitet.

Models: Domæneklasser som Order, OrderLine og Product.
Services: Forretningslogik og validering.
Repositories: Databaseadgang gennem ADO.NET.
Data: Håndtering af databaseforbindelsen.
Enums: Enumeration-typer.
MSF.UI
WPF-applikation med brugergrænsefladen.

Views: CreateOrderView og SearchOrderView.
ViewModels: CreateOrderViewModel og SearchOrderViewModel.
MainWindow: Navigation mellem systemets funktioner.

Installation og opsætning

Forudsætninger

Følgende software skal være installeret:

Visual Studio med understøttelse af .NET desktop development.
Microsoft SQL Server.
SQL Server Management Studio (SSMS).
1. Hent projektet
Klon GitHub-repositoriet:

https://github.com/NatasjaBri/Eksamen

Åbn derefter projektets solution-fil i Visual Studio.

2. Opret databasen
Åbn SQL Server Management Studio, og opret forbindelse til din lokale SQL Server-instans.

Kør projektets SQL-scripts i følgende rækkefølge:

1. Opdateret-MSF-database.sql
2. Opdateret-MSF-stanmdata.sql

Databasen hedder:

MarrakechStreetFoodDB_V2


3. Indsæt eventuelle testdata

Opdatreret-MSF-kontroldata-600-ordrer

Projektet indeholder et SQL-script til oprettelse af 600 fiktive testordrer.

Disse data kan anvendes til test af søgning og annullering.

Testdata er ikke nødvendige for at starte applikationen.

Scriptet må ikke køres flere gange på samme database, da det opretter yderligere ordrer.

4. Konfigurer databaseforbindelsen
Åbn filen:

MSF/Data/DatabaseConnection.cs

Tilpas connection string, så den peger på den lokale SQL Server-instans og databasen MarrakechStreetFoodDB_V2.

Eksempel med Windows Authentication:

Server=localhost;Database=MarrakechStreetFoodDB_V2;Trusted_Connection=True;TrustServerCertificate=True;

Connection string skal tilpasses den konkrete installation.

5. Start applikationen
Åbn solution i Visual Studio.
Højreklik på projektet MSF.UI.
Vælg Set as Startup Project.
Vælg Build Solution.
Start applikationen med F5.
Applikationen åbner nu hovedvinduet med navigation til ordreoprettelse, produktregistrering, søgning og annullering.

Test
Systemets centrale funktioner er afprøvet gennem manuelle funktionstests og integrationstests.

Der er blandt andet testet:

Oprettelse og lagring af en ordre.
Registrering af produkter og tilpasninger.
Søgning efter eksisterende ordrer.
Håndtering af ugyldige ordrenumre.
Håndtering af ordrer, der ikke findes.
Annullering af eksisterende ordrer.
Afvisning af annullering af Completed-ordrer.
Afvisning af annullering af Cancelled-ordrer.
Lagring og statusændringer er kontrolleret direkte i SQL Server Management Studio.

Yderligere dokumentation findes i projektets eksamensrapport.

Projektafgrænsning
Den nuværende version understøtter bestilling af enkeltprodukter med proteinvalg, smørelsesvalg og fravalg af ingredienser.

Følgende funktioner indgår ikke i den aktuelle version:

Medarbejderlogin og medarbejderadministration.
Menubestillinger.
Betalte ekstra tilvalg.
Betalingshåndtering.
Onlinebestilling.
Lagerstyring.
Selvstændig køkkenfunktionalitet.
Kendte begrænsninger
Ordreoprettelsen anvender separate databaseforbindelser til oprettelse af ordren og dens ordrelinjer.

Der anvendes derfor ikke én samlet databasetransaktion for hele ordreoprettelsen.

Hvis en ordrelinje fejler under lagring, kan dele af ordren allerede være gemt i databasen.

En fremtidig forbedring vil være at samle lagringen i én transaktion med mulighed for rollback.

Projektgruppe
Udviklet som eksamensprojekt på datamatikeruddannelsen ved UCL.

Gruppemedlemmer:

Natasja
Amal
Martin