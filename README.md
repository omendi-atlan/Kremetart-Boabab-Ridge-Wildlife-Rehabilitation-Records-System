# Kremetart Ridge Wildlife Rehabilitation Records System

A Windows Forms desktop application for viewing and maintaining wildlife rehabilitation records.

## Visual evidence

The screenshot is captured from the actual compiled Windows Forms application running on a Windows CI desktop. The capture workflow builds the .NET Framework application, runs the classification boundary checks, launches the executable and captures its visible window.

![Wildlife Records Windows Forms application](assets/screenshots/wildlife-records-desktop.png)

See [visual evidence provenance and limitations](docs/VISUAL_EVIDENCE.md).

## Current capabilities

- Load animal records from a pipe-delimited `animals.txt` data file.
- Display animal ID, name, species, age, recovery score, status and housing unit.
- Add a new animal with an automatically generated unique `WR-####` identifier.
- Search for a record by its animal ID.
- Update an existing record with field validation.
- Delete a selected record after an explicit confirmation.
- Classify recovery scores into the project's five care categories.

## Recovery classification

| Score | Status | Housing unit |
|---:|---|---|
| 0–19 | Critical | Intensive Care Unit |
| 20–39 | Serious | High-Dependency Ward |
| 40–59 | Stable | Recovery Ward |
| 60–79 | Recovering | Outdoor Enclosure |
| 80–100 | Release-Ready | Pre-Release Camp |

Scores outside 0–100 are rejected by the classification helper.

## Requirements

- Windows 10 or later
- Visual Studio 2022 with the .NET Framework 4.7.2 developer/targeting pack
- MSBuild

## Build and run

1. Open `Kremetart Ridge WinForm Project/Kremetart Ridge WinForm Project.csproj` in Visual Studio.
2. Restore/build the project in Release configuration.
3. Run the application.

The sample `animals.txt` file is copied to the output directory on build. On first launch, the application seeds a per-user data file under `Application.LocalUserAppDataPath`. Subsequent edits are stored in that user-data location rather than in the application installation folder.

## Automated checks

GitHub Actions builds the Windows Forms project on a Windows runner and runs a dependency-free classification boundary test for scores 0, 19, 20, 39, 40, 59, 60, 79, 80 and 100, plus invalid scores -1 and 101.

## Data format

Each record uses seven pipe-separated fields:

`AnimalId|Name|Species|Age|RecoveryScore|Status|HousingUnit`

Animal IDs use the `WR-####` format. Names/species are limited to 1–30 characters, age to 0–100 whole years, and recovery score to 0–100.

## Limitations

This is a local desktop records application, not a multi-user clinical or veterinary records platform. The data file is stored per Windows user and is not synchronised across devices. Back up the data file before reinstalling Windows or migrating user profiles.
