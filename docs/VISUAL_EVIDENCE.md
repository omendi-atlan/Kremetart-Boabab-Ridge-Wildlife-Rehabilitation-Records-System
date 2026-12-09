# Wildlife Records visual evidence

## Capture

- `assets/screenshots/wildlife-records-desktop.png` — screenshot of the actual Windows Forms application running on a Windows CI desktop.

## Provenance

The evidence workflow builds the real .NET Framework 4.7.2 WinForms executable with MSBuild, runs the existing classification boundary checks, launches the compiled application, and captures its visible window. The screenshot is not a browser mockup or a manually composed interface image.

The application starts with the repository's sample animal records copied into an isolated runner-local application-data directory. The capture process does not add, update or delete records.

## Limits

The screenshot demonstrates the desktop UI and loaded sample records. It does not prove multi-user synchronization, cloud persistence or production veterinary deployment. The application is a local Windows desktop records system.
