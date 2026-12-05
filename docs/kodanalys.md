# Kodanalys av CityBike.Core

## Före
Antal varningar: 22 (11 unika varningsinstanser i bygget)

## Prioritering

Regel-id: CS8602
Var: src/CityBike.Core/TripLogger.cs (Describe)
Vad det betyder: Möjlig dereferens av en null-referens när customerName.Trim() anropas utan null-kontroll.
Beslut (åtgärda, planera eller undertrycka): Åtgärda nu
Skäl: Orsakar en krasch (NullReferenceException) i runtime om metoden anropas med null.

Regel-id: CA1031
Var: src/CityBike.Core/TripLogger.cs (ParseSeconds)
Vad det betyder: Fångar alla undantag med generell catch (Exception), vilket kan dölja allvarliga systemfel.
Beslut (åtgärda, planera eller undertrycka): Åtgärda nu
Skäl: Bättre och säkrare att använda int.TryParse i stället för att svälja godtyckliga undantag.

Regel-id: CA2201
Var: src/CityBike.Core/TripLogger.cs (Fail)
Vad det betyder: Kastar bastypen Exception i stället för en mer specifik undantagstyp.
Beslut (åtgärda, planera eller undertrycka): Åtgärda nu
Skäl: Gör det svårt för anropande kod att fånga rätt feltyp; ändrades till InvalidOperationException.

Regel-id: CA1051
Var: src/CityBike.Core/TripLogger.cs (LastMessage)
Vad det betyder: Synligt instansfält (public string LastMessage) bryter mot inkapsling.
Beslut (åtgärda, planera eller undertrycka): Åtgärda nu
Skäl: Ändrades till en egenskap med { get; private set; } så att värdet bara kan ändras inifrån klassen.

Regel-id: CS0219
Var: src/CityBike.Core/TripLogger.cs (Describe)
Vad det betyder: Lokal variabel (unused) tilldelas ett värde men används aldrig.
Beslut (åtgärda, planera eller undertrycka): Åtgärda nu
Skäl: Död kod som skapar brus och försämrar läsbarheten; togs bort direkt.

Regel-id: CA1822
Var: src/CityBike.Core (PriceCalculator, AgeValidator, EmailValidator, TripLogger)
Vad det betyder: Medlemmen använder ingen instansdata och kan markeras som static.
Beslut (åtgärda, planera eller undertrycka): Undertrycka (sänkt till suggestion i .editorconfig)
Skäl: Att ändra befintliga publika instansmetoder till static skulle bryta anropen i de befintliga enhetstesterna.

Regel-id: CA1305 / CA1307
Var: src/CityBike.Core/ReceiptHelper.cs och src/CityBike.Core/EmailValidator.cs
Vad det betyder: Kulturberoende strängformatering och strängjämförelse utan explicit IFormatProvider eller StringComparison.
Beslut (åtgärda, planera eller undertrycka): Planera
Skäl: Kod som redan har gröna tester och fungerar i nuvarande miljö, men bör ses över vid framtida internationalisering.

## Efter
Antal varningar: 14 (7 unika varningsinstanser efter åtgärder i TripLogger och justering av CA1822 i .editorconfig; 0 varningar för CS8602, CA1031, CA2201, CA1051 och CS0219)

## Kodtäckning
Före: Line coverage 83,1 % (Branch coverage 95,4 %) — lägst täckning: CityBike.Core.TripLogger (0 %) och CityBike.Core.PriceCalculator (72,7 %)
Efter: Line coverage 94,3 % (Branch coverage 100 %) — CityBike.Core.TripLogger ökade till 100 %

## Reflektion
Den viktigaste varningen att åtgärda var CS8602 i TripLogger.Describe eftersom en null-referens direkt orsakar en krasch i körning, till skillnad från ren stilkritik. Även CA1031 (att fånga generell Exception) var viktig eftersom den döljer oväntade fel i stället för att hantera ogiltig inmatning med TryParse. Den minst användbara varningen i detta läge var CA1822 (att göra metoder statiska), eftersom en ändring till static skulle bryta befintliga tester utan att förbättra programmets beteende eller säkerhet. Täckningssiffran visade tydligt vilka delar av kodbasen som saknade tester helt, som TripLogger på 0 procent, och bekräftade att våra nya tester kör igenom samtliga grenar. Samtidigt säger en hög täckningssiffra ingenting om kvaliteten på våra Assert-satser eller om vi har testat rätt gränsvärden och affärsregler. I ett skarpt projekt vill jag att statisk kodanalys körs automatiskt vid varje bygge lokalt samt i CI-flödet vid varje pull request innan kod får slås ihop med main.