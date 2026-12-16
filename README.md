[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Sample.Config?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Sample.Config?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Sample.Config/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Sample.Config/plugin-tests.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Sample.Config/actions/workflows/plugin-tests.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Sample.Config/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Sample.Config/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Sample Configuration

A working example of how a SkyCD plugin adds its own page to the SkyCD Options window.
It shows plugin authors the smallest complete pattern: one options page with two text
fields, an embedded translation catalog, and unit tests. Install it to see where a
plugin's settings page appears in SkyCD, and read the source under
`src/SkyCD.Plugin.Sample.Config/` when writing your own plugin.

![The Sample Configuration page inside the SkyCD Options window](.github/images/SkyCD.Plugin.Sample.Config-options.png)

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Sample Configuration" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.Sample.Config.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Sample.Config/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the plugin files into a new
   folder under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

## Usage

1. Install the plugin, then open **Options → Plugins** and select **Sample
   Configuration** at the bottom of the options sidebar.
2. Edit the two fields: **Greeting** (default: "Hello from SkyCD") and **Signature**
   (default: "Sample configuration plugin").
3. Choose **Save**. The page hands both values back to SkyCD as this plugin's settings,
   and they appear again the next time you open the page.

The sample keeps its code free of file or database writes so the source stays small
enough to read in one sitting. When you build your own plugin, decide how your settings
will be stored and follow this pattern for the page itself.

## Configuration

The plugin contributes one page, **Sample Configuration**, to the SkyCD Options window:

- **Greeting**: a text field, default "Hello from SkyCD". Stored under the key
  `greeting`.
- **Signature**: a text field, default "Sample configuration plugin". Stored under the
  key `signature`.

Both values are plain strings. The page starts each session from the saved values (or
the defaults on first run) and returns them when you choose Save.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Sample.Config/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK. This repository builds from the published SkyCD
  packages (SkyCD.SDK defines the plugin contracts), so no SkyCD host checkout is
  needed. Restore requires access to the SkyCD GitHub Packages feed with a credential
  that has `read:packages` access.
- Build and test: `dotnet build src/SkyCD.Plugin.Sample.Config -c Release` and
  `dotnet test tests/SkyCD.Plugin.Sample.Config.Tests -c Release`.
- Releases: after a version bump merges, tag the commit with the package version
  prefixed by `v`. GitHub Actions builds the package, publishes it to GitHub Packages,
  and attaches it to the GitHub Release. The Pages workflow regenerates the marketplace
  manifest and the NuGet registration feed from published releases.

Licensed under BSD-2-Clause. See LICENSE.