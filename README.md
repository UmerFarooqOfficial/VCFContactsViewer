# VCF Contacts Viewer

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/download/dotnet/10.0)
![Platform: Windows](https://img.shields.io/badge/Platform-Windows-0078D4)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![CI](https://github.com/UmerFarooqOfficial/VCFContactsViewer/actions/workflows/ci.yml/badge.svg)](https://github.com/UmerFarooqOfficial/VCFContactsViewer/actions/workflows/ci.yml)

A lightweight, read-only viewer for `.vcf` (vCard) contact files on Windows.

Use it to see what is inside a contacts backup without importing it into your phone, email or any other account.

![VCF Contacts Viewer showing a list of contacts](docs/images/screenshot.png)

## Why use it

- **Private:** it works offline. Your contacts never leave your computer.
- **Safe:** it only reads the file and never changes it.
- **Simple:** open a file and read your contacts as plain text.

## Features

- Shows names, nicknames, phone numbers, emails, companies, job titles, addresses, birthdays, anniversaries, websites, social profiles, groups and notes
- Shows every phone number, email and website saved for a contact
- Lists contacts in letter groups, so you can view one contact or all of them
- Searches contacts by name as you type
- Reads files from old and new phones (vCard versions 2.1, 3.0 and 4.0)
- Handles contacts exported from Apple and older Android devices
- Displays names and notes in any language, including Urdu and Chinese
- Sorts contacts by full name and hides repeated phone numbers
- Shows the file name, file size and number of contacts

## Example output

```text
Contact:
  Name    : Sara Khan
  Phone   : +1 202-555-0101
  Email   : sara.khan@example.com
  Company : Example Studio
  Birthday: 15 May 1990
  Website : https://example.com/sara
  Notes   : Met at the conference.
            Prefers email, not calls.
```

## Download

1. Go to the [latest release](../../releases/latest).
2. Under **Assets**, download the `.exe` file.
3. Open it. You do not need to install anything.

It works on 64-bit Windows 10 and 11.

Windows may show a blue "Windows protected your PC" message, because the app is not digitally signed. Click **More info**, then **Run anyway**. If you prefer, you can build it from the source code below.

See [CHANGELOG.md](CHANGELOG.md) for what changed in each version.

## Build from source

You need Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
git clone https://github.com/UmerFarooqOfficial/VCFContactsViewer.git
cd VCFContactsViewer
dotnet run --project src/VcfContactsViewer
```
To run the tests:

```bash
dotnet test
```

You can also open `VcfContactsViewer.slnx` in Visual Studio 2026 and press `F5`.

## How to use

1. Click **Open File** and choose a `.vcf` file, or drop the file onto the window. Your contacts appear right away.
2. Click a name on the left to see only that contact, or **All contacts** to see everyone.
3. Type in the search box, or press `Ctrl+F`, to find a contact by name.
4. Click **Open Another File** to view a different file.

No `.vcf` file? Try the included [`sample-contacts.vcf`](samples/sample-contacts.vcf). It has 20 invented contacts that cover simple and unusual cases, such as long notes, birthdays without a year and names in different languages.

## Limitations

- Contacts cannot be edited or exported.
- Photos are not shown.

## Project structure

```text
src/VcfContactsViewer/
├── Assets/app.ico            App icon
├── Models/Contact.cs         Holds the details of one contact
├── Services/
│   ├── VcfParser.cs          Reads and decodes the .vcf file
│   └── ContactSearch.cs      Filters contacts by name
├── Views/MainForm.cs         Main window
├── GlobalUsings.cs
└── Program.cs                Starts the app

tests/VcfContactsViewer.Tests/
├── VcfParserTests.cs         File formats, fields and edge cases
├── ContactSearchTests.cs     Search rules
└── ContactTests.cs           List names and letter groups

samples/sample-contacts.vcf   20 invented contacts for testing


.github/workflows/
├── ci.yml                    Builds and tests every push
└── release.yml               Publishes a release for each version tag
```

The parser is written from scratch in C#. The app uses no external NuGet packages.

## License

Released under the [MIT License](LICENSE).

[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## Author

**Umer Farooq** | [Portfolio](https://umerfarooqofficial.com/)