# Portfolio

> Ich bin **Moritz Kreis**. Auf meiner Website zeige ich, welche Software ich entwickle, mit welchen Technologien ich arbeite und wie mein Weg in die Softwareentwicklung aussah.
>
> Du kannst durch die Seite scrollen, mein Portfolio mit Terminalbefehlen erkunden oder meinem **KI-Assistenten** direkt eine Frage stellen. Alle drei Möglichkeiten stehen auf Deutsch und Englisch zur Verfügung.

🌐 **[Mein Portfolio besuchen](https://moritz-kreis.de)**

---

## ✨ Features

Mein Portfolio bietet folgende Funktionen:

- Responsive Portfolio-Ansicht mit den Bereichen Über mich, Erfahrung, Projekte und Kontakt
- Interaktives Terminal mit Unix-ähnlichen Befehlen und Befehlshistorie
- KI-Chat mit Folgefragen und Quellenlinks
- Virtuelles Dateisystem zum Erkunden der Portfolio-Inhalte
- Umschaltung zwischen Deutsch und Englisch
- Download meines Lebenslaufs als deutsche oder englische PDF
- Zufällige Fun Facts über eine externe API
- Automatisches Deployment über GitHub Actions

### KI-Assistent

Über **„Frag Moritz’ KI“** unten rechts öffnest du den Chat. Wenn du zum Beispiel wissen möchtest, wie ich C# einsetze, kannst du direkt nachfragen:

- „Welche Projekte hat Moritz mit C# entwickelt?“
- „Welches davon nutzt eine Datenbank?“
- „Wo finde ich den Quellcode?“

Als Wissensbasis habe ich Informationen über meine Ausbildung, meine Berufserfahrung und meine Projekte in einer JSON-Datei zusammengestellt. Der Assistent soll offen sagen, wenn ihm eine Information fehlt. Je nach Frage verlinkt er passende Abschnitte im Portfolio, GitHub-Projekte oder meinen Lebenslauf.

### Terminal-Befehle

Über das integrierte Terminal können Besucher meine Website mit folgenden Befehlen erkunden:

| Befehl | Beschreibung |
|---|---|
| `help [befehl]` | Verfügbare Befehle oder Details zu einem Befehl anzeigen |
| `cd <bereich>` | Zu `about`, `experience`, `projects`, `contact` oder `home` navigieren |
| `ls` | Bereiche beziehungsweise Dateien im aktuellen Bereich auflisten |
| `cat <datei>` | Inhalt einer virtuellen Datei anzeigen |
| `pwd` | Aktuellen Bereichspfad ausgeben |
| `home` | Zur Startseite zurückkehren |
| `cv` | Meinen Lebenslauf in der aktiven Sprache herunterladen |
| `whoami` | Informationen über mich anzeigen |
| `date` | Aktuelles Datum und aktuelle Uhrzeit anzeigen |
| `funfact` | Zufälligen Fun Fact abrufen |
| `clear` | Terminalausgabe leeren |

---

## 🛠 Tech Stack

Für die Entwicklung meines Portfolios verwende ich folgende Technologien:

| Kategorie | Technologie |
|---|---|
| Framework | Blazor WebAssembly auf .NET 10 |
| Sprachen | C# im Frontend, Python im Backend |
| KI-Assistent | FastAPI, OpenAI API und JSON-Wissensbasis |
| UI | Razor Components, HTML5 und CSS3 |
| Browser-Integration | JavaScript Interop |
| Tests | xUnit und NSubstitute |
| Hosting | GitHub Pages für die Website, Render für die Chat-API |
| CI/CD | GitHub Actions |

---

## 🏗 Architektur

Das Frontend läuft mit **Blazor WebAssembly und .NET 10** direkt im Browser. Für den Chat habe ich ein separates [FastAPI-Backend](https://github.com/PilliPalli/portfolio-ai-backend) entwickelt.

Die Benutzeroberfläche besteht aus Razor Components. Für die Verwaltung der Navigation, der Spracheinstellungen und des Terminalzustands verwende ich separate Services.

Die Terminalbefehle habe ich über ein gemeinsames Command-Modell umgesetzt. Um die Navigation innerhalb des Terminals zu ermöglichen, verwende ich außerdem ein virtuelles Dateisystem.

Beim Absenden übermittelt `ChatService` die Frage, die gewählte Sprache und bis zu drei vorherige Frage-Antwort-Paare an mein Backend. So kann der Assistent Folgefragen verstehen. Das Backend prüft die Eingabe, begrenzt die Anfragen und ruft die OpenAI API mit den Portfolio-Informationen auf. Es ergänzt die Antwort um die passenden Links aus meiner Wissensbasis. Der API-Schlüssel bleibt auf dem Server.

Browserfunktionen wie das Herunterladen meines Lebenslaufs binde ich über JavaScript Interop ein.

```text
Razor Components
├── Sections und Navigation
├── ChatWidget → ChatService → POST /api/chat
└── Terminal
    ├── CommandService
    ├── Commands
    ├── NavigationService
    ├── LanguageService
    └── VirtualFileSystem
```

---

## 📂 Projektstruktur

```text
Portfolio/
├── Portfolio/
│   ├── Components/              # Navigation, Portfolio-Bereiche und ChatWidget
│   ├── Configuration/           # FeatureFlag für den KI-Assistenten
│   ├── Layout/                  # Gemeinsames Seitenlayout
│   ├── Models/
│   │   └── Commands/            # Implementierungen der Terminalbefehle
│   ├── Pages/                   # Startseite, Datenschutz und Fehlerseite
│   ├── Services/                # Navigation, Sprache, Terminal und ChatService
│   ├── wwwroot/
│   │   ├── css/                 # Globales Styling
│   │   ├── cv/                  # Lebensläufe auf Deutsch und Englisch
│   │   ├── images/              # Icons und Bilddateien
│   │   └── js/                  # JavaScript Interop
│   ├── Portfolio.csproj
│   └── Program.cs
├── Portfolio.Tests/             # Unit-Tests
└── Portfolio.sln
```

---

## 🚀 Installation

### Voraussetzungen

Um mein Portfolio lokal auszuführen, werden folgende Werkzeuge benötigt:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git

### Repository klonen

```bash
git clone https://github.com/PilliPalli/portfolio.git
cd portfolio
```

### Anwendung starten

```bash
dotnet run --project Portfolio/Portfolio/Portfolio.csproj
```

Anschließend ist die Anwendung standardmäßig unter `http://localhost:5143` erreichbar.

### Build und Tests

```bash
dotnet build Portfolio/Portfolio.sln
dotnet test Portfolio/Portfolio.sln
```

---

## ⚙ Konfiguration

Für den lokalen Start meines Portfolios ist keine zusätzliche Konfiguration notwendig.

In `Portfolio/Portfolio/wwwroot/appsettings.json` ist standardmäßig die gehostete Chat-API eingetragen. Wenn du das Portfolio lokal ausprobierst, werden Chatfragen also ebenfalls an diesen Dienst gesendet.

- Mit `Chat:Enabled` auf `false` kannst du den Chat ausblenden.
- Über `Chat:ApiBaseUrl` kannst du ein eigenes Backend anbinden. Trage dafür die Basisadresse ohne `/api/chat` ein und erlaube im Backend die Adresse des Frontends als Origin.

Wie du das Backend lokal startest und auf Render bereitstellst, beschreibe ich in der [Backend-README](https://github.com/PilliPalli/portfolio-ai-backend#readme).

### Deployment

Für das Deployment der [öffentlichen Portfolio-Website](https://github.com/PilliPalli/portfolio) verwende ich **GitHub Actions**.

Bei einem Push auf den Branch `main` wird mein Deployment-Workflow gestartet. Dieser erstellt die Anwendung mit .NET 10 und veröffentlicht den Inhalt von `dist/wwwroot` auf dem Branch `gh-pages`.

Alternativ kann ich das Deployment über `workflow_dispatch` manuell auslösen.

Meine Website ist anschließend über meine eigene Domain erreichbar:

🌐 **https://moritz-kreis.de**

---

## 📸 Screenshots

![Meine Startseite mit interaktivem Terminal und der Schaltfläche „Frag Moritz’ KI“ unten rechts](docs/images/portfolio-ai-assistant.png)
