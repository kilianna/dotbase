# DotBase — wskazówki dla agentów AI

## Cel i zasady zmian

DotBase jest używaną aplikacją biurową do obsługi pomiarów i kalibracji dozymetrów. Projekt ma pozostać na obecnym stosie technologicznym; nie ma planu migracji na nowszy .NET, inny interfejs ani inną bazę danych.

- Zachowuj istniejące zachowanie, formaty danych i sposób pracy użytkowników. Wprowadzaj możliwie małe, lokalne zmiany.
- Kod zawiera nadmiarowe warstwy i niewłaściwie zastosowane wzorce. Nie kopiuj ich automatycznie do nowego kodu, ale nie przeprojektowuj otoczenia tylko po to, by ujednolicić architekturę. Wybierz prostszy, poprawny kod, jeżeli zmiana pozostaje mała i nie łamie istniejących kontraktów.
- Obliczenia dozymetryczne, niepewności, zaokrąglenia, jednostki, identyfikatory, daty oraz treść świadectw są danymi operacyjnymi. Nie zmieniaj ich bez dokładnego prześledzenia przepływu i ręcznej weryfikacji wyników.
- Zachowuj polskie nazwy, formaty i lokalizację w istniejących modułach. Aplikacja ustawia kulturę `pl-PL` domyślnie i obsługuje również `en-US`.
- Nie wprowadzaj zmian ani migracji do .NET, WinForms, Access ani formatu raportów, jeśli zadanie tego wprost nie wymaga.

## Technologia i ograniczenia

- To klasyczna, nie-SDK-owa aplikacja Windows Forms w C#, projekt Visual Studio 2010 (`DotBase.sln`, format rozwiązania 11.00).
- `dotbase/DotBase.csproj` celuje w **.NET Framework 4.0 Client Profile**, konfigurację **x86**. Projekt nie jest projektem SDK-style.
- Traktuj **C# 4 / Visual Studio 2010** jako minimalny poziom zgodności. Nie używaj składni wprowadzonej później, np. interpolacji `$"..."`, `nameof`, `?.`, `??=`, wyrażeń `=>` dla metod, deklaracji `using var`, lokalnych funkcji, `async`/`await` ani nowszych konstrukcji. Nie zakładaj dostępności API z .NET 4.5+ ani pakietów nieobecnych w .NET Framework 4.0 Client Profile.
- Plik `.csproj` jawnie wymienia pliki `Compile`, `EmbeddedResource` i `Content`. Dodanie pliku źródłowego lub zasobu wymaga dodania odpowiedniego wpisu do projektu; samo utworzenie pliku nie włącza go do kompilacji.
- Projekt korzysta z COM `ADOX`, `ZedGraph.dll`, `System.Data.OleDb` i dostawcy Access ACE. Kompilacja wymaga pełnego MSBuild dla .NET Framework (obsługującego `ResolveComReference`), a uruchomienie wymaga zgodnego, 32-bitowego dostawcy **Microsoft ACE OLEDB 12.0** na komputerze użytkownika.
- Nie dodawaj zależności bez konieczności. `dotnet msbuild` używający MSBuild dla .NET (Core) nie obsługuje tu `ResolveComReference` i kończy się błędem MSB4803; używaj `MSBuild.exe` z .NET Framework/Visual Studio.

## Układ repozytorium

- `DotBase.sln`, `dotbase/DotBase.csproj` — rozwiązanie i projekt aplikacji.
- `GenerateVersion.bat` — skrypt pre-build aktualizujący informację o wersji z Git; jest wywoływany z projektu.
- `GeneratePackage.bat` — buduje Release i tworzy archiwum instalacyjne w `dist` (szczegóły niżej).
- `dotbase/` — kod, zasoby i pliki wdrożeniowe aplikacji.
  - Główne formularze i pliki domenowe (`Zlecenie*`, `KartaPrzyjecia*`, `Wzorcowanie*`, `Protokol*`, `Przyrzad*`, `Sonda*`, statystyki i historia) obsługują rejestr zleceń, przyjęcia przyrządów, kalibracje, dokumenty oraz wyszukiwanie.
  - `Baza/` — blokada pliku bazy, zarządzanie połączeniem i formularze oczekiwania/błędów.
  - `Login/` — użytkownicy oraz format powiązanego pliku `.usr`.
  - `Logging/` — logi aplikacji, log bazy i log diagnostyczny.
  - `Szablony/` — przejściowe rozwiązanie DOCX, modele danych szablonów, okna podglądu/obsługi i dołączony `xml2docx-win.exe`.
  - `Controls/` — kontrolki UI, w tym kontrolka używana przez rozwiązanie HTML.
  - `Test/` — aplikacyjny, interaktywny/testowy formularz i narzędzia pomocnicze, nie osobny projekt testów automatycznych.
  - `bin/szablony/` — starsze szablony HTML.
  - `bin/wyniki/` — zasoby i pliki wynikowe; część plików dokumentów jest ignorowana przez Git, ale zasoby takie jak CSS/obrazy mogą być śledzone. Nie czyść ani nie nadpisuj tego katalogu bez potrzeby.
- `dotbase/SzablonBazy.txt` — tekstowy opis schematu Access.
- `dotbase/Szablon.cs`, `dotbase/Szablon.Generated.cs` — typowany pomocniczy dostęp do tabel.
- `dotbase/PathConfig.xml` — mapowanie typów szablonów i katalogów wynikowych na ścieżki.
- `manual/` — źródła instrukcji LaTeX i ilustracje.
- `docx-compare/` — niezależne narzędzie deweloperskie Node.js/TypeScript do porównywania starych i nowych dokumentów; nie jest częścią aplikacji ani jej builda.
- `.github/workflows/main.yml` — CI Windows kompiluje i pakuje aplikację, a następnie osobny job składa instrukcję LaTeX. Na runnerze CI instalowane są referencje .NET Framework 4.0.

## Uruchomienie i przepływy aplikacji

1. `Program.Main` ustawia kulturę, rejestruje obsługę wyjątków/logowania i uruchamia `LogowanieForm`.
2. Użytkownik wybiera bazę `.accdb`. Obok niej musi znajdować się plik użytkowników o tej samej nazwie i rozszerzeniu `.usr` (ścieżka wyznaczana przez `Path.ChangeExtension`). Logowanie użytkownika odszyfrowuje hasło do bazy; połączenie otwierane jest dopiero po poprawnym uwierzytelnieniu.
3. Po zalogowaniu dostępne są główne obszary: biuro (zlecenia, karty przyjęcia, cennik, rejestr), wzorcowanie (pomiary i protokoły różnych metod), wyszukiwanie/historia/statystyki oraz ustawienia i administracja.
4. Dane są zapisywane w Access. Aplikacja tworzy również miesięczny plik logu Access obok bazy; logi diagnostyczne trafiają do katalogu `Diagnostics` obok programu.

Pliki `.accdb`, `.usr`, logi, generowane raporty i zrzuty diagnostyczne mogą zawierać dane poufne lub osobowe. Nie otwieraj ani nie kopiuj produkcyjnych danych na potrzeby analizy, testów, logów lub przykładów. Do testów używaj wyłącznie zatwierdzonej, odizolowanej kopii testowej. Zmianę hasła/użytkowników wykonuj tylko z kopią zapasową **obu** plików: `.accdb` i `.usr`.

## Baza danych i współbieżność

- Baza Access jest współdzielona przez użytkowników, często przez dysk sieciowy. Nie omijaj mechanizmu synchronizacji aplikacji przez tworzenie zwykłych, niezależnych połączeń OleDb.
- `BazaDanychWrapper` jest fasadą używaną przez formularze, ale jej `ConnectionManager` jest statyczny/globalny. `ConnectionManager` zarządza połączeniem, transakcją, logiem i czasem bezczynności; `AccessLocker` koordynuje dostęp do pliku przez plik blokady o nazwie odpowiadającej bazie. `DatabaseConnection` używa ACE/OleDb i transakcji. Zachowuj ten przepływ oraz obsługę rollbacku przy błędzie.
- Połączenie jest zamykane po bezczynności; normalne zamknięcie zatwierdza transakcję, a ścieżka błędu aplikacji oznacza ją do wycofania. Nie dodawaj zapisów omijających wrapper ani nie zmieniaj zasad commit/rollback bez prześledzenia skutków dla wszystkich formularzy.
- Istnieją dwa style dostępu do danych:
  - starszy: SQL przekazywany do `BazaDanychWrapper.TworzTabeleDanych` lub `UtworzProstePolecenie`;
  - nowszy, preferowany przy małych zmianach: `Szablon.Generated.cs` wraz z bazową implementacją w `Szablon.cs` (np. `baza.Tabela.SELECT()/WHERE()/GET()` i parametryzowane `INSERT/UPDATE`).
- Jeśli używasz OleDb parametrów, pamiętaj, że parametry `?` są **pozycyjne** — kolejność dodania musi odpowiadać kolejności znaków `?` w SQL. Wartości filtrów przekazuj jako parametry, a nie przez sklejanie tekstu SQL. Nie przenoś jednak masowo starych zapytań w ramach niezwiązanego zadania.
- `SzablonBazy.txt` opisuje tabele, m.in. `Dozymetry`, `Sondy`, `Karta_przyjecia`, `Zlecenia`, `Zleceniodawca`, tabele pomiarowe/wzorcowań, `Swiadectwo`, `Stale`, `Cennik` i `Slownik`. To opis aktualnego schematu, nie skrypt migracyjny.
- `BazaDanychWrapper.TworzSzablon()` jest dostępne w kompilacji DEBUG i podczas logowania DEBUG jest uruchamiane po połączeniu z bazą. Odczytuje rzeczywisty schemat Access i może zaktualizować `Szablon.Generated.cs` oraz `SzablonBazy.txt` w drzewie źródeł. **Nie loguj kompilacją DEBUG do bazy produkcyjnej ani do bazy, której schemat nie powinien zmieniać tych plików.** Przy celowej zmianie schematu użyj zatwierdzonej kopii testowej, sprawdź oba wygenerowane pliki w diffie i uzgodnij migrację danych osobno.
- Wyjątki w starej warstwie nie zawsze propagują się wprost (np. `TworzTabeleDanych` zwraca `null` po błędzie odczytu). Uwzględnij istniejące zachowanie wywołującego, a przy nowym kodzie nie dodawaj cichych fallbacków.

## Dokumenty i ścieżki plików

W repozytorium nadal współistnieją dwie ścieżki generowania dokumentów. Nie zakładaj, że stary HTML można usunąć, gdyż część funkcji nadal z niego korzysta.

### Starsze HTML

- Szablony są w `dotbase/bin/szablony/`; ich ścieżki oraz katalogi wyjściowe mapuje `dotbase/PathConfig.xml`.
- `DocumentationPathsLoader`, `DocumentsTemplatesFactory`, `Wydruki*`, `Protokol*` i formularze przygotowują/uzupełniają HTML.
- Przy zmianie starego wydruku aktualizuj właściwy HTML i wymagane obrazy/CSS, a następnie sprawdź realny wynik w przeglądarce/drukowaniu.

### DOCX

- Szablony XML i kod danych są w `dotbase/Szablony/`: m.in. `swiad_wzor.cs` + `swiad_wzor.xml`, `pismo_wzor.cs` + `pismo_wzor.xml`, `meldunek_wzor.cs` + `meldunek_wzor.xml` oraz `wzorcowanie_wzor.cs` i warianty XML protokołów.
- `DocxData` przygotowuje dane i wybiera XML, `DocxGenerator` serializuje dane do JSON i uruchamia proces `xml2docx`, a `DocxWindow` obsługuje wynik, komunikaty oraz warianty istniejącego dokumentu. Program szuka `xml2docx.exe`, a potem `xml2docx-win.exe` w `Szablony` obok pliku wykonywalnego.
- Serializator JSON jest własną implementacją, nie nowoczesną biblioteką. Uwzględnia określone typy (m.in. publiczne pola, tablice/listy, słowniki i wybrane typy DataTable/WinForms); nowe typy danych sprawdź względem `DocxGenerator.jsonStringify`.
- Przy zmianie szablonu XML zachowaj zgodność nazw/pól/struktur danych przekazywanych przez powiązaną klasę C#. Weryfikuj wyrenderowany DOCX w Wordzie, w tym układ tabel, polskie znaki, liczby, daty, wykresy/obrazy i warianty językowe.
- W konfiguracji DEBUG XML jest szukany w źródłowym `Szablony` (względem `bin/Debug`), a w Release — w `Szablony` obok programu. Projekt kopiuje wybrane XML i zasoby do katalogu wyjściowego; nowy plik wymagający wdrożenia musi być wpisany jako `Content` z odpowiednim `CopyToOutputDirectory` w `.csproj`.
- Wyniki są zapisywane według `FileName` klas dokumentów, zwykle do `..\wyniki\...` względem katalogu programu. Nie testuj nad istniejącym dokumentem produkcyjnym.
- Opis składni `xml2docx`: [dokumentacja xml2docx](https://kildom.github.io/xml2docx/docs.html).

`dotbase/PathConfig.xml` opisuje ścieżki jako względne do pliku EXE, lecz aktualny `DocumentationPathsLoader` ustala bazę przez `Directory.GetCurrentDirectory()`. Uruchamiaj aplikację z katalogiem roboczym ustawionym na katalog EXE, zgodnie z układem dystrybucji, i nie zmieniaj tej semantyki bez sprawdzenia obu konfiguracji Debug/Release.

### Porównywanie wersji dokumentów

`docx-compare/README.md` opisuje pomocnicze porównanie starego HTML z nowym XML/DOCX. Wymaga Node.js i Git; po przygotowaniu zależności uruchom w katalogu `docx-compare`:

```powershell
npm run compare
```

Wynikiem jest lokalny `result.html` (ignorowany przez Git). To narzędzie pomocnicze, nie test aplikacji ani jej zależność runtime.

## Budowanie

Buduj sam projekt/rozwiązanie — nie trzeba generować archiwum instalacyjnego.

Z katalogu głównego repozytorium uruchom **pełny MSBuild dla .NET Framework**:

```powershell
msbuild DotBase.sln /p:Configuration=Release /p:Platform=x86 /verbosity:minimal
```

Jeżeli w `PATH` nie ma odpowiedniego `msbuild`, użyj `MSBuild.exe` dostarczonego z .NET Framework lub Visual Studio. W tym środowisku potwierdzona komenda to:

```powershell
& 'C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe' 'DotBase.sln' /p:Configuration=Release /p:Platform=x86 /verbosity:minimal
```

Build Release został sprawdzony i zakończył się sukcesem; wynik to `dotbase/bin/Release/DotBase.exe`. Kompilacja potrzebuje Git, ponieważ projekt uruchamia `GenerateVersion.bat` jako pre-build. Na czystym runnerze mogą być potrzebne referencje .NET Framework 4.0; CI pobiera `Microsoft.NETFramework.ReferenceAssemblies.net40`.

Jeśli checkout znajduje się pod ścieżką UNC, uruchom build z mapowanego dysku lub lokalnego checkoutu. Pre-build wywołuje `cmd`, które nie obsługuje UNC jako bieżącego katalogu. `GenerateVersion.bat` aktualizuje `dotbase/Resources/GitVersion.txt` i ustawia dla niego znacznik `skip-worktree` w lokalnym indeksie Git — miej to na uwadze przy kontroli stanu repozytorium.

Build zapisuje pliki do `dotbase/bin/Release` i `dotbase/obj` (ignorowane przez Git). `dotnet msbuild` nie jest zamiennikiem pełnego MSBuild w tym projekcie z powodu referencji COM ADOX.

`GeneratePackage.bat` oprócz kompilacji tworzy archiwum przez 7-Zip i **usuwa, a następnie odtwarza katalog `dist`**. `dist` jest ignorowany w `.gitignore`. Nie uruchamiaj tego skryptu do zwykłego sprawdzenia kompilacji; użyj go wyłącznie, gdy zadanie wymaga paczki i istniejące dane w `dist` można usunąć.

## Testowanie ręczne

- Repozytorium nie ma osobnego projektu testów automatycznych ani standardowego test runnera. Formularze w `dotbase/Test/` są narzędziami uruchamianymi z aplikacji (głównie w DEBUG), a nie automatycznym zestawem testów.
- Po zmianie logiki kompiluj odpowiednią konfigurację, a następnie testuj ręcznie na odizolowanej kopii bazy `.accdb` i pasującym `.usr`. Sprawdź ścieżkę UI, odczyt/zapis, zachowanie błędów oraz ponowne otwarcie rekordu.
- Po zmianie obliczeń porównaj wartości pośrednie, jednostki, zaokrąglenia i końcowy dokument z zaakceptowanym przykładem. Po zmianie raportu wygeneruj każdy dotknięty wariant językowy/rodzaj dokumentu i sprawdź DOCX/HTML wizualnie.
- Przy zmianach współbieżności sprawdź blokadę i zachowanie przy błędzie na testowym współdzielonym pliku; nie symuluj tego na bazie produkcyjnej.
- Po buildzie sprawdź `git status` i diff. Nie dodawaj wyników, lokalnych baz, plików użytkowników, raportów, zrzutów, logów, plików JSON generowanych w DEBUG ani zawartości `dist` do commita.

### Testy UI sterowane przez agenta

- Testowanie UI przez Computer Use wymaga interaktywnej sesji Windows i jest powolne. Wykonuj je **wyłącznie wtedy, gdy użytkownik wyraźnie o to poprosi**; w pozostałych przypadkach wystarczy build i dostępne testy automatyczne.
- Uruchamiaj testy tylko na zatwierdzonej, odizolowanej kopii `.accdb` wraz z pasującym `.usr`, z wymaganym 32-bitowym dostawcą ACE. Nie loguj się do bazy produkcyjnej. Nie zapisuj podanych przez użytkownika danych logowania.
- Dla testu UI uruchamiaj `dotbase/bin/Debug/DotBase.exe` z katalogiem roboczym ustawionym na `dotbase/bin/Debug`. `DocumentationPathsLoader` szuka `PathConfig.xml` względem `Directory.GetCurrentDirectory()`, a nie katalogu EXE. Uruchomienie EXE bez ustawienia katalogu roboczego może więc szukać pliku w katalogu agenta i zgłosić, że go nie ma. W tej konfiguracji sprawdzonym sposobem jest otworzenie folderu `dotbase/bin/Debug` w Eksploratorze i uruchomienie z niego `DotBase.exe`; skrót powinien mieć pole „Rozpocznij w” ustawione na ten folder.
- Wykonuj tylko scenariusz wskazany przez użytkownika. Weryfikuj rezultat w interfejsie i w wygenerowanym dokumencie, jeśli dotyczy; nie zapisuj zmian biznesowych, chyba że scenariusz tego wymaga. Jeśli pojawi się pytanie o nadpisanie istniejącego pliku, nie potwierdzaj go bez wyraźnej zgody użytkownika. Jeśli aplikacja informuje, że wygenerowany dokument jest identyczny z istniejącym i proponuje otwarcie poprzedniego, zgłoś to użytkownikowi i nie traktuj tego jako nadpisania.

## Zasady edycji

- Edytuj logikę formularzy w plikach `*.cs`; pliki `*.Designer.cs` i `.resx` są powiązane z WinForms Designerem i zmieniaj je tylko wtedy, gdy zadanie dotyczy interfejsu.
- Zmieniaj `Szablon.Generated.cs` tylko jako wygenerowany skutek uzgodnionej zmiany schematu. Nie ręcznie poprawiaj kodu wygenerowanego, jeśli poprawka powinna trafić do `Szablon.cs`, schematu lub generatora.
- Zmiany zasobów/plików potrzebnych w runtime muszą uwzględniać jawne wpisy w `DotBase.csproj` oraz różnice ścieżek Debug/Release.
- Nie zapisuj haseł, rzeczywistych ścieżek do baz, danych klientów ani wyników pomiarów w kodzie, dokumentacji, testach, logach lub przykładach.
- Nie usuwaj istniejących raportów ani zasobów z `dotbase/bin/wyniki`; część jest lokalnie ignorowana, ale może być ważna dla użytkownika.
