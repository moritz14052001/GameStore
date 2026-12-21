GameStore

Eine Full-Stack-Webanwendung zur Verwaltung von Videospielen, entwickelt mit C#, ASP.NET Core Web API und Blazor.

Projektbeschreibung

GameStore ist eine Webanwendung, mit der Videospiele verwaltet werden können. Das Projekt besteht aus einer ASP.NET Core Web API und einem separaten Blazor-Frontend.

Ziel des Projekts war es, praktische Erfahrungen in der Entwicklung von Webanwendungen mit C# und .NET zu sammeln und die Kommunikation zwischen Frontend und Backend umzusetzen.

Verwendete Technologien

- C#
- ASP.NET Core Web API
- Blazor
- .NET
- SQLite
- HTML
- CSS
- Visual Studio Code
- Git & GitHub

Funktionen

- Anzeige von Videospielen
- Verwaltung von Spieledaten
- Hinzufügen und Bearbeiten von Spielen
- Löschen von Spielen
- Kommunikation zwischen Frontend und Backend über HTTP
- Datenverwaltung über eine SQLite-Datenbank

Projektstruktur

GameStore/
│
├── GAMESTORE.API/
│   ├── Properties/
│   ├── images/
│   ├── Program.cs
│   └── GameStore.Api.csproj
│
├── GameStore.Frontend/
│   ├── Clients/
│   ├── Components/
│   ├── Converters/
│   ├── Helpers/
│   ├── Models/
│   ├── wwwroot/
│   └── Program.cs
│
├── GameStore.sln
└── README.md

Installation und Ausführung

Voraussetzungen:

- .NET SDK
- Visual Studio oder Visual Studio Code

Projekt starten:

1. Repository klonen:

git clone https://github.com/moritz14052001/GameStore.git

2. In den Projektordner wechseln:

cd GameStore

3. API starten:

cd GAMESTORE.API
dotnet run

4. Frontend in einem zweiten Terminal starten:

cd GameStore.Frontend
dotnet run

5. Die angezeigte lokale Adresse im Browser öffnen.

Hinweis: Die erforderliche SQLite-Datenbank muss entsprechend der Projektkonfiguration eingerichtet werden.

Was ich bei diesem Projekt gelernt habe

* Entwicklung einer REST-API mit ASP.NET Core
* Grundlagen der objektorientierten Programmierung mit C#
* Aufbau einer Blazor-Anwendung
* Kommunikation zwischen Frontend und Backend
* Arbeit mit einer SQLite-Datenbank
* Strukturierung eines Softwareprojekts
* Versionsverwaltung mit Git und GitHub

Entwickler

Moritz Schwoch

GitHub: https://github.com/moritz14052001
