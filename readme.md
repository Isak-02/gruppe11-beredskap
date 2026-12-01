# KartKrise – Ressurs- og behovsportal

## Om prosjektet

Dette prosjektet utvikles som en del av IS-20X Case 2026.

KartKrise er en webløsning for kriseberedskap i Totalforsvaret. Offentlige aktører kan registrere behov for hjelp, og privatpersoner, organisasjoner og bedrifter kan registrere ressurser de har tilgjengelig. Behov og ressurser vises i kart, og en koordinator kan koble dem sammen og følge dem til de er løst.

## Funksjonalitet

**Brukere og innlogging**
- Registrering av ny bruker (navn, e-post, telefon og passord). Telefon er påkrevd. Brukeren lagres i tabellen `AspNetUsers` i MariaDB.
- Innlogging og utlogging med ASP.NET Core Identity
- Glemt passord og tilbakestilling av passord med engangskode
- Tre roller med ulik tilgang (se [Roller og tilgang](#roller-og-tilgang))
- Profilmeny (☰) med Innstillinger for innlogget bruker
- Menyen viser bare det rollen har tilgang til

**Behov og ressurser**
- Registrering av behov og ressurser i et skjema med flere steg (veiviser), med oppsummering før lagring
- Nedtrekkslistene kan søkes i, og tabellene kan sorteres ved å klikke på kolonnetittelen
- Listene viser når behovet eller ressursen ble opprettet. Tidsfrist er tatt bort
- Grense på lastekapasitet, radius og feltet for annen type
- Endring, sletting og pausing av egne ressurser
- Kontaktpunkt fylles automatisk med opplysninger fra den innloggede brukeren
- *Mine behov* og *Mine ressurser* viser det brukeren selv har registrert
- *Alle behov* og *Alle ressurser* for koordinator
- Validering av påkrevde felt med norske feilmeldinger, både i nettleseren og på serveren

**Kart**
- Kart med Leaflet og OpenStreetMap
- Posisjon settes med markør i kartet (Leaflet.Draw), og for behov også med sirkel (radius)
- Norske tekster i verktøylinjen
- Adressesøk via Kartverkets adresse-API ved registrering av behov og ressurser
- Ressurser vises med egen ressursmarkør på koblingskartet
- Zoom med musehjulet krever Ctrl eller Cmd, så siden ikke zoomer når hensikten er å bla ned
- Markører som ligger på samme sted samles i en klynge med antall.

**Kobling (`/Kobling`)**
- Kart og lister over åpne behov og ledige ressurser
- Behov vises med fargekode etter prioritet: rød (høy), oransje (middels) og gul (lav)
- Fullskjerm og tegnforklaring på kartet
- Velg ett eller flere fylker i listen eller kartet; knappene *Begge*, *Bare behov* og *Bare ressurser* styrer kartvisningen
- *Finn match* viser ressurser som kan passe til et behov. Flere ressurser kan kobles til samme behov, også senere.
- *Skriv ut ressurser* skriver ut ressurslisten for valgte fylker
- Statusflyt for behov: **Ny → Tildelt → Løst**. Ressursen blir *Tildelt* når den kobles, og *Tilgjengelig* igjen når behovet er løst.

## Roller og tilgang

| Rolle | Hvem | Kan |
|---|---|---|
| KriseInnmelder | Offentlig aktør (kommune, politi, brannvesen, helse, Forsvaret o.l.) | Registrere behov og se egne behov |
| RessursInnmelder | Privatperson, bedrift, frivillig organisasjon | Registrere, endre, slette og sette egne ressurser på pause |
| Koordinator | Kriseledelsen | Alt over, i tillegg til *Alle behov*, *Alle ressurser* og `/Kobling` |

Ved registrering får man alltid rollen RessursInnmelder. KriseInnmelder og Koordinator opprettes av oss, slik at fremmede ikke kan gi seg selv tilgang til behov og koblinger.

## Testbrukere

Når appen kjører i Development (både med Rider og med Docker Compose), opprettes det automatisk én testbruker per rolle:

| Rolle | E-post | Passord |
|---|---|---|
| Koordinator | `koordinator@kartkrise.local` | `Kartkrise123!` |
| KriseInnmelder | `krise@kartkrise.local` | `Kartkrise123!` |
| RessursInnmelder | `ressurs@kartkrise.local` | `Kartkrise123!` |

Passordet ligger i `appsettings.Development.json` under `Testbrukere:Passord`. Testbrukerne opprettes ikke i produksjon.

### Slik logger du inn

1. Trykk **Logg inn** øverst til høyre.
2. Skriv inn e-post og passord, og trykk **Logg inn**.
3. Profilmenyen (☰) øverst til høyre viser navn og rolle, og har lenker til *Mine behov* / *Mine ressurser* og **Logg ut**. På mobil vises profilvalgene i navigasjonsmenyen.
4. Ny bruker: trykk **Opprett bruker** i innloggingsboksen og fyll ut skjemaet.
5. Glemt passord: trykk **Glemt passord?**. Lenken for nytt passord skrives i loggen (se [Drift](#drift)).

## Slik bruker du appen

Logg inn med testbrukeren for rollen (se [Testbrukere](#testbrukere)). Menyen øverst viser bare det rollen har tilgang til.

**KriseInnmelder** (`krise@kartkrise.local`)
1. Trykk **Registrer behov** i menyen.
2. Fyll ut stegene i veiviseren og trykk **Neste** mellom stegene. Sett posisjon med markør eller sirkel i kartet, eller søk opp en adresse.
3. Se over oppsummeringen og trykk **Registrer behov**.
4. Behovet vises under **Mine behov** i profilmenyen (☰).

**RessursInnmelder** (`ressurs@kartkrise.local`)
1. Trykk **Registrer ressurs** i menyen.
2. Fyll ut stegene, sett markør i kartet og trykk **Registrer ressurs** til slutt.
3. Åpne **Mine ressurser** i profilmenyen (☰).
4. Bruk **Endre**, **Pause** (og **Gjenoppta**) eller **Slett** på ressursen.

**Koordinator** (`koordinator@kartkrise.local`)
1. Trykk **Kobling** i menyen.
2. Velg ett eller flere fylker i listen eller ved å klikke i kartet.
3. Trykk **Finn match** på et behov for å se ressurser som kan passe.
4. Huk av én eller flere ressurser og trykk **Koble valgt behov og ressurser**. Behovet og ressursene blir *Tildelt*.
5. Når behovet er løst, trykk **Løst** under *Aktive koblinger*. Ressursene blir *Tilgjengelig* igjen.
6. Trykk **Skriv ut ressurser** for å skrive ut ressurslisten for valgte fylker.

Koordinator kan også se alt som er registrert under **Alle behov** og **Alle ressurser** i profilmenyen (☰).

## Teknologistack

- ASP.NET Core MVC (.NET 10) og C#
- Razor Views
- ASP.NET Core Identity
- Entity Framework Core 9 (Pomelo MySQL-provider)
- MariaDB 11
- Docker og Docker Compose
- Leaflet, Leaflet.Draw, Leaflet.markercluster og OpenStreetMap
- Kartverkets adresse-API
- Bootstrap
- xUnit
- JetBrains Rider, GitHub og GitHub Actions

## Prosjektstruktur

```text
gruppe11-beredskap/
├── Properties/                    launchSettings.json (kjøreprofiler for Rider)
├── wwwroot/                       css, js, bilder og data/fylker.json
├── Controllers/                   AccountController, BehovController, RessursController, MatchingController, HomeController
├── DataAccess/                    ApplicationDbContext
│   └── Repositories/              BehovRepository, RessursRepository, MatchingRepository (med interface)
├── Migrations/                    EF Core-migrasjoner
├── Models/                        View-modeller (Behov, Ressurs, Matching, Account) og statusnavn
│   ├── Authorization/             RoleNames: KriseInnmelder, RessursInnmelder og Koordinator
│   └── Entities/                  Behov, Ressurs, Matching, Bruker (tabellene i databasen)
├── Services/                      IdentitySeeder, ConsoleEmailSender, NorskIdentityErrorDescriber, Kontaktinfo, BehovRessursTreff, RelativTid
├── Views/                         Account, Behov, Ressurs, Matching, Home, Shared
├── appsettings.json
├── appsettings.Development.json
├── Dockerfile
└── Program.cs

gruppe11-beredskap.Tests/          xUnit-tester

.github/workflows/bygg-og-test.yml  GitHub Actions-arbeidsflyt
compose.yaml                       Docker Compose (app + MariaDB), ligger i rotmappen
.env.example                       Eksempel på passord og navn til databasen
```

## Installasjon og kjøring

### Krav

- Docker Desktop
- .NET 10 SDK (bare for å kjøre i Rider eller kjøre testene)

### Kloning av repositoriet vårt

```bash
git clone https://github.com/Isak-02/gruppe11-beredskap
cd gruppe11-beredskap
```

### Alternativ 1: Docker Compose (app og database i Docker)

```bash
docker compose up -d --build
```

Åpne http://localhost:8080 i nettleseren og logg inn med en av [testbrukerne](#testbrukere).

### Alternativ 2: Run-knappen i JetBrains Rider

1. Start bare databasen: `docker compose up -d db`
2. Åpne `gruppe11-beredskap.sln` i Rider
3. Trykk på **Run** (▶). Appen åpnes på http://localhost:5178 (eller https://localhost:7287)

Tabellene, rollene og testbrukerne opprettes automatisk når appen starter.

## Drift

| Hva | Kommando |
|---|---|
| Starte app og database | `docker compose up -d --build` |
| Se om containerne kjører | `docker compose ps` |
| Se loggen til appen | `docker compose logs -f gruppe11-beredskap` |
| Stoppe (data beholdes) | `docker compose down` |
| Stoppe og slette all data | `docker compose down -v` |

- **Porter:** appen bruker 8080 og databasen 3306. Er 3306 opptatt (for eksempel av en lokal MySQL), må den stoppes først.
- **Data** lagres i Docker-volumet `db_data`, så den blir liggende når containerne stoppes.
- **Migrasjoner** kjøres automatisk ved oppstart (`Database.Migrate()` i `Program.cs`). Ny migrasjon lages med `dotnet ef migrations add NavnPaaMigrasjon --project gruppe11-beredskap`.
- **Passord og databasenavn** har standardverdier i `compose.yaml`. De kan overstyres ved å kopiere `.env.example` til `.env` og endre verdiene.
- **Glemt passord:** appen sender ikke ekte e-post. Lenken for å tilbakestille passordet skrives i loggen (`docker compose logs gruppe11-beredskap` eller Run-vinduet i Rider).

### Innlogging til databasen

Standardverdiene fra `compose.yaml`, for å koble til databasen med for eksempel Rider (Database-vinduet), DBeaver eller HeidiSQL:

| Felt | Verdi |
|---|---|
| Server | `localhost` |
| Port | `3306` |
| Database | `beredskapdb` |
| Bruker | `beredskap` |
| Passord | `gruppe11` |
| Root-passord | `gruppe11` |

Inne i Docker kobler appen seg til med servernavnet `db` i stedet for `localhost`. Er verdiene overstyrt i en `.env`-fil, gjelder de i stedet.

## Systemarkitektur

```text
Nettleser (Razor-sider, Leaflet-kart)
    │  GET / POST (med antiforgery-token)
    ▼
Controllers  ──  [Authorize(Roles = ...)] sjekker innlogging og rolle
    │  view-modeller med validering
    ▼
Repositories (DataAccess/Repositories)
    │
    ▼
ApplicationDbContext (EF Core + Identity)
    │
    ▼
MariaDB i Docker
```

- **MVC:** Nettleseren sender GET og POST til en controller. Controlleren validerer view-modellen, bruker et repository til å lese eller lagre, og sender data til et Razor-view.
- **Kart:** Når man tegner på kartet, lagres posisjon (og eventuell radius) i skjulte felt som sendes med skjemaet. På koblingssiden sendes behov og ressurser til kartet som JSON.
- **Kobling:** Posisjonene brukes til å finne hvilke fylker behov og ressurser ligger i, ved hjelp av `wwwroot/data/fylker.json`.
- **Tjenester:** `KontaktinfoTjeneste` henter brukerens kontaktopplysninger, `BehovRessursTreff` beskriver treff mellom behovs- og ressurstyper, og `RelativTid` formaterer tidspunkt.
- **Repositories:** Controllerne snakker med interface (`IBehovRepository`, `IRessursRepository`, `IMatchingRepository`), ikke direkte med databasen. Det gjør at testene kan bruke falske repositories.
- **Identity:** `ApplicationDbContext` arver fra `IdentityDbContext<Bruker>`, slik at brukere og roller lagres i den samme databasen som behov og ressurser. `Bruker` arver fra `IdentityUser` og har i tillegg `Navn`.
- **Eierskap:** Behov og ressurser lagrer hvem som opprettet dem (`OpprettetAvId`). Det brukes til *Mine*-sidene. Ressurser kan bare endres og slettes av eieren eller en koordinator.
- **Database:** Tabellene `Behov`, `Ressurser` og `Matchinger`, i tillegg til Identity-tabellene (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles` m.fl.).

## Sikkerhet

| Tiltak | Hvordan |
|---|---|
| Hashede passord | Identity lagrer bare en hash (PBKDF2 med HMAC-SHA512, 100 000 runder og unikt salt) i `AspNetUsers.PasswordHash` |
| Passordkrav | Minst 6 tegn med stor og liten bokstav, tall og spesialtegn |
| Låsing av konto | Kontoen låses etter 10 feil innloggingsforsøk |
| Roller og tilgang | `[Authorize(Roles = ...)]` på controllerne. Uten riktig rolle får man *Ingen tilgang*. |
| Eiersjekk | Ressurser kan bare endres og slettes av eieren eller en koordinator |
| Ingen selvvalgt rolle | Registrering gir alltid RessursInnmelder |
| Kontaktpunkt | Ved registrering hentes kontaktopplysningene på serveren fra den innloggede brukeren, ikke fra innsendte skjemadata |
| CSRF-beskyttelse | `[ValidateAntiForgeryToken]` på alle POST-handlinger |
| XSS-beskyttelse | Razor gjør om tekst før den vises. I kartet brukes `textContent` i stedet for HTML. |
| SQL-injeksjon | EF Core bruker parametre i alle spørringer |
| Trygge videresendinger | Etter innlogging sendes man bare videre til adresser på egen side (`Url.IsLocalUrl`) |
| HTTPS | `UseHttpsRedirection`, og HSTS utenfor Development |

## Testing

Vi har gjennomført enhetstester, systemtester, sikkerhetstester og brukervennlighetstester. Resultatene står i tabellene under.

### Enhetstester

Enhetstester med xUnit ligger i `gruppe11-beredskap.Tests`. Testene bruker falske repositories, så de trenger ingen database. Kjør dem i Rider eller med `dotnet test`.

| Testklasse | Hva den sjekker | Testmetoder | Testtilfeller |
|---|---|---:|---:|
| `AccountViewModelTests` | Validering av innlogging, glemt passord og tilbakestilling av passord | 5 | 5 |
| `BehovControllerTests` | Registrering, validering, kontaktpunkt og egne behov | 16 | 16 |
| `BehovRessursTreffTests` | Treff mellom behovs- og ressurstyper | 7 | 7 |
| `BehovViewModelTests` | Validering av radius, posisjon og beskrivelse | 7 | 9 |
| `HomeControllerTests` | Forside og videresending etter rolle | 2 | 4 |
| `MatchingControllerTests` | Visning, kobling av flere ressurser og løsning av behov | 9 | 9 |
| `RegistrerBrukerViewModelTests` | Validering av brukerdata og telefon | 3 | 4 |
| `RelativTidTests` | Relativ og absolutt tidsvisning | 8 | 8 |
| `RessursControllerTests` | Registrering, endring, sletting, pause, kontaktpunkt og eierskap | 18 | 18 |
| `RessursViewModelTests` | Validering av lastekapasitet og annen type | 4 | 6 |
| `TilgangTests` | Rollekrav og tilgang til handlinger | 9 | 9 |
| **Totalt** | | **88** | **95** |

De 88 testmetodene gir 95 testtilfeller fordi `[Theory]`-tester kjøres med flere datasett. GitHub Actions (`.github/workflows/bygg-og-test.yml`) gjenoppretter pakker, bygger og kjører testene ved push til `main` og pull requests mot `main`.

### Systemtest

Testene er gjennomført manuelt.

| # | Scenario | Forventet resultat | Resultat |
|---|---|---|---|
| S1 | Registrer ny bruker fra innloggingssiden | Brukeren logges inn og finnes i `AspNetUsers` med rollen RessursInnmelder | Godkjent |
| S2 | Logg inn og ut med hver testbruker | Menyen viser riktige valg for rollen | Godkjent |
| S3 | Registrer ressurs med markør i kartet | Ressursen vises under *Mine ressurser* | Godkjent |
| S4 | Endre og slett ressursen | Endringen lagres, og ressursen forsvinner etter sletting | Godkjent |
| S5 | Registrer behov som KriseInnmelder | Behovet vises under *Mine behov* og på `/Kobling` | Godkjent |
| S6 | Koble behov og ressurs, og marker som løst | Status går Ny → Tildelt → Løst, og ressursen blir ledig igjen | Godkjent |
| S7 | Glemt passord | Lenken skrives i loggen, og nytt passord virker | Godkjent |
| S8 | Åpne den gamle adressen `/Ressurs/PerFylke` som koordinator | Sendes videre til `/Kobling`, der fylkesvalg og utskrift nå ligger | Godkjent |
| S9 | Velg fylker på koblingssiden | Behov og ressurser i valgte fylker vises | Godkjent |
| S10 | Bruk *Finn match* på et behov | Ressurser som kan passe til behovet vises | Godkjent |
| S11 | Koble flere ressurser til et behov | Ressursene blir tildelt behovet | Godkjent |
| S12 | Sett en ressurs på pause og gjenoppta den | Ressursen blir pauset og deretter tilgjengelig igjen | Godkjent |
| S13 | Søk etter adresse ved registrering | Valgt adresse setter markøren på kartet | Godkjent |

### Sikkerhetstest

| # | Scenario | Forventet resultat | Resultat |
|---|---|---|---|
| T1 | Åpne `/Ressurs/Registrer` uten å være logget inn | Sendes til innlogging | Godkjent |
| T2 | Åpne `/Kobling` som RessursInnmelder eller KriseInnmelder | *Ingen tilgang* | Godkjent |
| T3 | Åpne `/Ressurs/Endre/{id}` for en ressurs en annen bruker eier | *Ingen tilgang* | Godkjent |
| T4 | Se på `PasswordHash` i `AspNetUsers` | En lang hash, ikke passordet | Godkjent |
| T5 | Logg inn med feil passord 10 ganger | Kontoen låses en periode | Godkjent |
| T6 | Skriv `<script>alert(1)</script>` i beskrivelsen | Teksten vises som tekst, skriptet kjøres ikke | Godkjent |

### Brukervennlighetstest

Gjennomført med personer utenfor gruppa, og med mobilvisning i nettleseren (F12 → mobilikonet).

| # | Oppgave | Hva vi så etter | Resultat |
|---|---|---|---|
| B1 | Registrer en ressurs på smal skjerm | Om skjemaet og kartet er lett å bruke på mobil | Godkjent |
| B2 | Sett markør i kartet | Om det er tydelig hvordan man velger posisjon | Godkjent |
| B3 | Finn igjen ressursen du registrerte | Om *Mine ressurser* er lett å finne | Godkjent |
| B4 | Les oversikten og koblingssiden | Om fargene og tegnforklaringen er forståelige | Godkjent |

B1 (6. november 2026, 390 px bredde): veiviseren og kartverktøyet fikk plass uten vannrett scrolling. En ressurs (Lokaler) ble lagret med markør og vises under *Mine ressurser*.

## Bruk av KI

KI ble brukt som hjelp fra idé til koding. All kode er lest og tilpasset av gruppa.

### Bruksområder

- Forklare MVC-flyten mellom controller, view-modell og view
- Foreslå skjema, validering og hvordan kartklikk kan fylle skjulte felt
- Hjelp med Leaflet.Draw, Identity og roller, database og migrasjoner
- Skrive og forbedre enhetstester
- Hjelp med Git (grener, konflikter, commits og pull requests)
- Hjelp med dokumentasjon
- Finne mangler i prosjektet og få tilbakemeldinger
- Hjelp med å samle markører som ligger oppå hverandre i klynger
- Lage klasser
- Oppsett av database
- Veiledning ved merge conflict
- Feilsøking: git, Docker, byggefeil og databasefeil.

### Verktøy

- JetBrains Rider med AI Assistant, Cursor med AI Assistant, Claude, ChatGPT, Copilot.

### Eksempler på prompt-kommandoer

- «Hvordan kan vi løse dette?: Når man velger posisjon i kart, og velger en ny posisjon skal forrige posisjon bli slettet»
- «Hvorfor får jeg ikke til å pushe til branch? Her er feilmeldingene: X»
- «Gi en tilbakemelding på filstruktur, og kom med forslag til hvordan den kan forbedres.»
- «Vurder prosjektet vårt opp mot oppgavebeskrivelsen på innleveringen.»
- «Markører som ligger på samme sted på koblingskartet dekker hverandre. Hvordan kan de samles i klynger som viser antallet?»
- «Hvordan legge til slik at ressurser registreres»
- «Kan du ta meg gjennom oppsettet av database»
- «Hvordan ville du lagd [X] klassen?»
- «Kan du gi tilbakemelding på design?»
- «Hva kan være passende enhetstester for denne funksjonen?»

## Kjente begrensninger

- KriseInnmelder ser bare egne behov, ikke ledige ressurser.
- Behov kan registreres, men ikke endres eller slettes.
- Sletting av konto er ikke implementert.
- Appen sender ikke ekte e-post. Lenker skrives i loggen.
- Adressesøket krever internett.
- Tofaktorautentisering er ikke implementert.
- Språkvalg i Innstillinger er ikke implementert.

## Team

Gruppe 11

| GitHub-bruker | Fullt navn |
|---|---|
| Isak-02| Isak Øgreid Næss |
| FilipMyhrenOrmestad | Filip Myhren Ormestad |
| vetlewnygaard | Vetle Mikael With Nygaard |
| Emal-Mir | Emal Mir |
| noahfalkum04 | Noah Falkum |
| MADSKNUTSEN / madsknutsen | Mads André Skjervik Knutsen |

## Status

- **Innlevering 1 (IS-202):** MVC-app i Docker med skjema, GET/POST og kart. Data ble lagret i minnet.
- **Innlevering 2:** Lagring i MariaDB, app og database i Docker Compose, innlogging og registrering med Identity, tre roller, endring og sletting av ressurser, kart med verktøylinje og radius, ressurser per fylke, koblingsside med statusflyt, nytt design og 45 enhetstester.
- **Etter innlevering 2:** Koblingssiden har fått fylkesvalg, trefforslag og støtte for flere ressurser, i tillegg til pause, adressesøk og automatisk kontaktpunkt.

GitHub-lenke: https://github.com/Isak-02/gruppe11-beredskap

## Lisens

Se LICENSE-filen for mer informasjon.