# Uppfinnaren

Detta är ett projekt skapat utifrån uppgiften "Uppfinnaren 1.0"


## Uppgiftsbeskrivning

Uppgiften var att skapa en dynamisk webbapplikation med ASP.NET och designmönstret MVC.

Denna webbapplikation skulle vara en sida åt en träslöjdslärare och uppfinnare som ville visa upp sina skapelser (alster) för allmänheten och, vid ett senare tillfälle, även utveckla applikationen så att det finns stöd för att kunna beställa.

Själva skapelserna skulle vara hårdkodade men det skulle vara byggt så att man lätt i framtiden skulle kunna ändra dessa och även kunna byta system.

Det skulle även finnas med en kontaktsida till kunden i fråga med statisk information.


### Kravlista

Här nedan ser du kravlistan över uppgiften. De punkter jag anser mig har uppfylt är markerade med ett "@" i början:

G Krav

@ Lösningen ska bestå av en applikation skriven i C# som är körbar med .NET Core

@ Applikationen använder ASP.NET för att starta en webbserver

@ Applikationen ska vara vara strukturerad med designmönstret "Model, View, Controller" (MVC)

@ En sida som går att besöka från webbservern visar uppfinnarens kontaktuppgifter.

@ En sida som går att besöka från webbservern listar de skapelser (alster) som uppfinnaren vill visa upp (För betyget G kan denna sida vara hårdkokad).


VG Krav

@ Repot innehåller en tydlig README.md fil som beskriver ditt projekt samt hur det skall installeras och startas.

@ Dom tillgängliga alstren är skapade med en lämplig datastruktur och används från en lämplig plats för att senare uppdatera programmet. Motivering och beskrivning för detta finns i README.md filen

@ Tillsammans med projektet så skall du bifoga en skriftlig reflektion där du beskriver de val du har tagit under ditt arbete för att förbereda applikationen för vidare utveckling. Vilka problem du stött på och varför du har tagit de beslut du har tagit. 


#### Motivering uppfyllda krav

Jag anser att jag har löst alla G-krav och det tycker jag motiveras tydligt när man går igenom projektet och läser koden. Den innehåller allt för MVC, är skriven i C# och använder ASP.NET för att köra applikationen.

Även sidorna för kontakt och skapelser (eller produkter i mitt fall eftersom det inte var specat i kravlistan) finns och är tillgängliga genom navbaren som finns på alla sidor tack vare att den ligger i Shared mappen och implementeras med partial i _Layout som används som layout på samtliga sidor.

Det första VG-kravet anser jag att jag uppfyller genom denna fil med all beskrivning.

Det andra VG-kravet anser jag också är uppfyllt eftersom jag använder mig av en klass för produkterna/alstrerna innehållande de egenskaperna som jag anser krävs för att visa upp en tillräcklig beskrivning av varje produkt. Jag använder mig också av ett produktrepository som är en interface för vad som ska innehållas i modellen som sköter hanteringen av produkterna. I detta interface finns en IEnumerable som är ett interface för en samling med produkterna i detta fall, samt en metod för att kunna hitta specifika produkter i samlingen. Detta gör att det är förberett för att koppla upp mot till exemepel en databas eller liknande. Men för att sidan ska fungera nu har jag skapat en MockProductRepository som skapar hårdkodade produkter. Denna modell implementerar produktrepository som interface och innehåller de delarna som interface innehåller med en IEnumerable en metod för att få fram rätt produkt genom att matcha produktId mot inmatningen i metoden. Dessutom skapar MockProductRepository alla objekt/produkter och lägger till dem i en lista som kopplas till IEnumerable och dessa produkter kommer senare att synas på sidan tack vare att mock injectas mot IProductRepository i Program.cs. Det menas att varje gång programmet frågar efter IProductRepository så skickas mock in. På så sätt kommer de hårdkodade produkterna in på sidan utan att vara helt hårdkodade i applikationen utan kan enkelt bytas ut senare mot ett annat system.

Det tredje VG-kravet anser jag uppfylls dels genom avsnittet "####Motivering uppfyllda krav" och dels genom avsnittet "##Reflektion".


## Reflektion

Jag tycker att det har varit roligt att göra denna uppgift och ser fram emot att fortsätta jobba på den nästa vecka.

Det har gått ganska så smidigt och relativt snabbt att skriva koden och få allt att fungera, detta gjorde att jag fick tid över att repetera lite CSS. En anledning till att det gick så pass snabbt och smidigt var för att jag skrev koden samtidigt som jag kollade på Jannes videor och jag upptäckte snabbt att jag kunde implementera ganska mycket av det han skrev till min egen kod.

Jag kollade och skrev av Jannes kod under videornas gång fast i ett annat projekt (alltså inte i detta projekt). Sedan startade jag upp detta projekt och använde den andra koden som lite lathund och hjälpmedel för att skriva denna kod. På så sätt fick jag skriva snarlik kod två gånger och fick tänka igenom koden flera gånger istället för att jag skulle skrivit den själv direkt på en gång. Jag tycker att detta sättet var väldigt bra och gjorde det lätt för mig att slutföra uppgiften.

Jag stötte på ett problem med att jag inte fick in produkterna på sidan och det berodde på att jag inte hade lagt in en ny dependency injection i Program.cs för mockrepositoryt så de hårdkodade produkterna nådde aldrig ProductController som sköter vad som visas på sidan.
Förutom det stötte jag inte på några särskilda problem mer än felstavningar osv.

Jag känner att jag har förstått helheten en del och jag tyckte det var väldigt smidigt och lätt att förstå till exemepel View-delen. Jag hade lite problem ett tag med att förstå kopplingen med mock och productrepositoryt men jag fick googla lite och kolla igenom Jannes video så tillslut förstod jag. Samma sak var det med interface för productrepositoryt då jag inte jobbat något speciellt med interface.
Controller-delen känner jag mig också relativt säker på med det jag jobbat med dem.

## Installera och starta projektet

Här nedan kommer beskrivning för dels hur du installerar men också hur du startar projektet på din dator.


### Installera projektet

För att installera projektet hämtar du ner mappen innehållandes alla filer från GitHub. Detta gör du genom att klicka på den gröna "Code" knappen uppe till höger och sedan på "Download ZIP" längst ner i listan.
Efter det extraherar du allt innehåll från den nedladdade ZIP-filen. Därefter kan du antingen öppna filen med din kodredigerare och starta upp applikationen därifrån, eller lokalisera via din dators terminal till projektets rot-mapp.

OBS, för att kunna köra programmet krävs ASP.NET Core Runtime 11

### Starta projektet
För att starta projektet lokaliserar du så att du står i projektets rotmapp. Sedan anger du dotnet run eller watch för att starta projektet. Run används för att starta upp och använda det och watch för att automatiskt uppdatera din lokala server vid varje förändring som sparas i projektet.

För att starta
```bash
dotnet run
```

För att starta med automatisk uppdatering
```bash
dotnet watch
```

För att avsluta programmets körning
```bash
Ctrl + C
```