# Changelog

All notable changes to this project are listed here.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow [Semantic Versioning](https://semver.org/).

## [1.2.0] - 2026-12-25

### Added

- Contact list grouped by first letter, with **#** first for names that start with a number or symbol, and for contacts with no name
- Search by name as you type. `Ctrl+F` jumps to the search box and `Esc` clears it.
- New fields: nickname, department, job title, role, addresses, anniversary, messaging, social profiles, related people and groups

### Changed

- Contacts are sorted by full name, word by word, instead of by first name only
- Repeated phone numbers are shown once, even when written with different spaces or brackets
- A business with no person's name shows its name once, without a separate Company line

### Internal

- Project moved to a `src` and `tests` layout and renamed to `VcfContactsViewer`
- Nullable reference types turned on, and code style rules added in `.editorconfig`
- Unit tests for the parser, search and contact list rules
- GitHub Actions build and test every push, and publish each release

## [1.1.0] - 2026-12-21

First public release.

### Added

- Open a `.vcf` file with a button or by dropping it onto the window
- Contacts appear right away, with a list to view one contact or all of them
- Shows names, phone numbers, emails, companies, birthdays, websites and notes
- Shows every phone number, email and website saved for a contact
- Reads vCard versions 2.1, 3.0 and 4.0, including Apple and older Android exports
- Single `.exe` download that runs without installing anything

[1.2.0]: ../../compare/v1.1.0...v1.2.0
[1.1.0]: ../../releases/tag/v1.1.0