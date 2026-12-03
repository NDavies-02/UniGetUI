# FluentUpdater
## Welcome
`FluentUpdater` is an intuitive graphical interface using WinUI 3 for command-line package managers on Windows 10 and 11, including [WinGet](https://learn.microsoft.com/en-us/windows/package-manager/), [Scoop](https://scoop.sh/), [Chocolatey](https://chocolatey.org/), [Pip](https://pypi.org/), [Npm](https://www.npmjs.com/), [.NET Tool](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-tool-install), [PowerShell Gallery](https://www.powershellgallery.com/), and more.
With `FluentUpdater` you can discover, install, update, and uninstall software from multiple package managers through one interface.  

**Disclaimer:** FluentUpdater is not affiliated with the package managers it integrates with. Packages are provided by third parties, so review sources and publishers before installation.  

[![Build](https://github.com/NDavies-02/UniGetUI/actions/workflows/u-build-release.yml/badge.svg)](https://github.com/NDavies-02/UniGetUI/actions/workflows/u-build-release.yml)

## Table of contents
 - [Project stewardship](#project-stewardship)
 - [OS Compatibility](#os-compatibility)
 - [FluentUpdater Specific Changes](#fluentupdater-specific-changes)
 - [Features missing or removed from UniGetUI](#features-missing-or-removed-from-unigetui)
 - [Installation](#installation)
 - [Migration from upstream UniGetUI <=v2026.1.3, or fork versions prior to v6.0.0](#migration-from-upstream-unigetui--v20261x3-or-fork-versions-prior-to-v600)
 - [Migration from UniGetUI >=v2026.1.4](#migrating-from-unigetui--v20261x4)
 - [FluentUpdater Clean and Migrate Tool](#fluentupdater-clean-and-migrate-tool)
 - [FluentUpdater Auto-Updater](#fluentupdater-auto-updater)
 - [Features](#features)
 - [Supported package managers](#supported-package-managers)
 - [UniGetUI Translations & Language Support](#translating-unigetui)
 - [Contributions](#contributions)
 - [Screenshots](#screenshots)
 - [Frequently Asked Questions](#faqs)
 - [Command-line Arguments](cli-arguments.md)

## Project stewardship
This project started as a fork of UniGetUI `v2026.1.1`, based on the final commit prior to Devolutions adding the Avalonia UI framework. The goal of this fork is to maintain the native WinUI 3 interface, with selected fixes and changes coming from upstream, as well as subjective improvements to interface elements.

Credits for the original UniGetUI project go to Martí Climent and Devolutions. Prior to v6.0.0, this project retained the UniGetUI name, but has been renamed to FluentUpdater to distinguish it from the upstream project. The original UniGetUI project can be found [here](https://github.com/Devolutions/UniGetUI).

## OS Compatibility
FluentUpdater supports Windows 10 and 11 for both `x64` and `arm64` architectures. Unlike UniGetUI, cross-platform support it out of scope to retain WinUI 3. 
> [!Caution]  
> Windows 11 x64 is the only tested build.

## FluentUpdater Specific Changes
- FluentUpdater retains the WinUI 3 interface, while UniGetUI has switched to Avalonia UI.
- Minor changes have been made to the interface, such as reorganising buttons and menus to be consistent across different screens.
	- Improved button labels
	- Improved context menus
	- Improved readability of various menu text
	- Removed outdated or obsolete menu items, such as help links
	- Smarter searchbar behaviour (does not display on irrelevant screens, such as Settings)
	- Cleaner title bar and taskbar labels
- Some small upstream fixes have been backported, including improvements to PowerShell updates, accessibility improvements for screen reader users, bug and crash fixes, and more.
- Telemetry has been removed
- Application size has been reduced (in comparison to UniGetUI v2026.1.1)
- Simplified settings menu
- Chocolatey CLI and Winget CLI is still bundled, no Pinget (UniGetUI v2026.1.7 and v2026.1.8)

## Features missing or removed from UniGetUI
- Missing: Cross-platform support (by virtue of retaining WinUI 3)
- Missing: Minimum update age setting from 2026.1.5 (not planned)
- Missing: Translation updates
- Removed: Share package feature (was also removed in Devolutions' UniGetUI)
- Removed: GitHub account sign-in for cloud package backup (local backup remains)
- Removed: Devolutions new update system (revert to legacy GitHub system)
- Removed: Other references to Devolutions and legacy Marti Climent links
- Removed: UniGetUI Elevator (it was only compatible with signed, original UniGetUI builds; elevating FluentUpdater itself is now required for elevated operations)
- Removed: Telemetry (The telemetry backend has been disabled and largely removed. Associated settings have also been removed.)
- Missing: All features added in UniGetUI 2026.2.2 and later

## Installation
To install this fork of UniGetUI, you should download the [latest release from the Releases page](https://github.com/NDavies-02/WinGetUI/releases/latest). Identify the correct architecture (`arm64` or `x64`) and download the corresponding `UniGetUI.Installer.[arch].exe` file. Alternatively, portable `.zip` versions are available for both architectures.

## Migration from upstream UniGetUI <=v2026.1.3, or fork versions prior to v6.0.0
For users using UniGetUI v2026.1.1 or earlier, and versions from this fork prior to v6.0.0, there are two methods to migrate to FluentUpdater.

### Method 1: Uninstall UniGetUI and install FluentUpdater
1. Backup your UniGetUI settings (Settings > General > Export settings to a local file).
2. Uninstall UniGetUI via the Control Panel or Settings app.
3. Download and install the latest FluentUpdater release from the [Releases page](https://github.com/NDavies-02/FluentUpdater/releases/latest). For most users, the x64 installer is the correct choice.
> [!Note]
> The installer defaults to `C:\Program Files\UniGetUI` for compatibility reasons. For fresh installs, it is recommended to change the install path to `C:\Program Files\FluentUpdater`. Additionally, the AppData folder will use `C:\Users\<username>\AppData\Local\UniGetUI` for compatibility reasons, and cannot be changed. This may change in future releases.  

4. Import your settings into FluentUpdater (Settings > General > Import settings from a local file).
5. Restart FluentUpdater to apply the imported settings.

### Method 2:  Install FluentUpdater over UniGetUI, then use the migration script
1. Download and install the latest FluentUpdater release from the [Releases page](https://github.com/NDavies-02/FluentUpdater/releases/latest). For most users, the x64 installer is the correct choice.
2. Download and run the FluentUpdater Clean and Migrate Tool from the extras folder in the source code, or from the same page as the installer. By default, this tool removes legacy executables and non-English language files.
3. Check your system for shortcuts pointing to UniGetUI. By default, the installer will create new shortcuts for FluentUpdater.

## Migrating from UniGetUI >=v2026.1.4
The steps are the same, however the later the version of UniGetUI, the less likely your settings will be compatible. You are free to attempt a migration, but a fresh install is recommended.

## FluentUpdater Clean and Migrate Tool  
The Clean and Migrate Tool now has its [own documentation](new link pending).

## FluentUpdater Auto-Updater
As of `v4.1.3`, the Auto-Updater functions as expected.
> [!Note]
> UniGetUI may appear as an updatable package in the `winget` package manager, please add it to the ignore list.
> For versions prior to `v4.1.3` only, the built-in auto-updater will attempt to download and install the latest Devolutions release. Disable updates by going to Settings > General preferences > UniGetUI updater > Update UniGetUI automatically. However, it is recommended to use v4.1.3 or later.

## Features
 - Install, update, and remove software from your system easily in one click: UniGetUI combines the packages from multiple Windows package managers, including: `winget`, `chocolatey`, `scoop`, `pip`, `npm` and `.NET Tool`.
 - Discover new packages and filter them to easily find the package you want.
 - View detailed metadata about any package before installing it. See the direct download URL or the name of the publisher, as well as the size of the download.
 - Easily bulk-install, update, or uninstall multiple packages at once, selecting multiple packages before performing an operation
 - Automatically update packages, or be notified when updates become available. Skip versions or completely ignore updates on a per-package basis.
 - `WinUI` interface, matching the native Fluent design language of Windows 11.
 - The system tray icon will also show the available updates and installed packages, to efficiently update a program or remove a package from your system.
 - Easily customize how and where packages are installed. Select different installation options and switches for each package. Install an older version or forcibly install a `32-bit` architecture.
 - Export custom lists of packages to then import them to another machine and install those packages with previously specified custom installation parameters. Setting up machines or configuring a specific software setup has never been easier.
 - Backup your packages to a local file to easily recover your setup when migrating to a new machine.

## Supported Package Managers
> [!NOTE]
> All package managers support basic install, update, and uninstall processes, as well as checking for updates, finding new packages, and retrieving details from a package.

![image](media/supported-managers.svg)

✅: Supported in UniGetUI<br>
☑️: Not directly supported but can be achieved<br>
⚠️: May not work in some cases<br>
❌: Unsupported by the package manager<br>
<br>

# FluentUpdater Translations
Devolutions switched to AI translations for UniGetUI in March 2026. As this fork is based on a commit from March 2026, it may include some of those AI translations, though I have not verified this. Please see [this GitHub discussion](https://github.com/Devolutions/UniGetUI/discussions/4510) for more info. Due to various  changes in FluentUpdater, translations may fall back to English in more cases than in UniGetUI, however the supported language list is unchanged otherwise.

## Supported languages
| Language | Translated* | Translator(s) |
| :-- | :-- | --- |
| <img src='https://flagcdn.com/af.svg' width=20> &nbsp; Afrikaans - Afrikaans | 86% | Hendrik Bezuidenhout |
| <img src='https://flagcdn.com/sa.svg' width=20> &nbsp; Arabic - عربي‎ | 90% | [Abdu11ahAS](https://github.com/Abdu11ahAS), [Abdullah-Dev115](https://github.com/Abdullah-Dev115), [AbdullahAlousi](https://github.com/AbdullahAlousi), [bassuny3003](https://github.com/bassuny3003), [DaRandomCube](https://github.com/DaRandomCube), [FancyCookin](https://github.com/FancyCookin), [IFrxo](https://github.com/IFrxo), [mo9a7i](https://github.com/mo9a7i) |
| <img src='https://flagcdn.com/by.svg' width=20> &nbsp; Belarusian - беларуская | 99% | [bthos](https://github.com/bthos) |
| <img src='https://flagcdn.com/bg.svg' width=20> &nbsp; Bulgarian - български | 99% | Nikolay Naydenov, Vasil Kolev |
| <img src='https://flagcdn.com/bd.svg' width=20> &nbsp; Bangla - বাংলা | 58% | [fluentmoheshwar](https://github.com/fluentmoheshwar), [itz-rj-here](https://github.com/itz-rj-here), Mushfiq Iqbal Rayon, Nilavra Bhattacharya, [samiulislamsharan](https://github.com/samiulislamsharan) |
| <img src='https://flagcdn.com/ad.svg' width=20> &nbsp; Catalan - Català | 100% | [marticliment](https://github.com/marticliment) |
| <img src='https://flagcdn.com/cz.svg' width=20> &nbsp; Czech - Čeština | 100% | [mlisko](https://github.com/mlisko), [panther7](https://github.com/panther7), [xtorlukas](https://github.com/xtorlukas) |
| <img src='https://flagcdn.com/dk.svg' width=20> &nbsp; Danish - Dansk | 80% | [AAUCrisp](https://github.com/AAUCrisp), [bstordrup](https://github.com/bstordrup), [mikkolukas](https://github.com/mikkolukas), [siewers](https://github.com/siewers), [yrjarv](https://github.com/yrjarv) |
| <img src='https://flagcdn.com/de.svg' width=20> &nbsp; German - Deutsch | 100% | [1270o1](https://github.com/1270o1), [AbsolutLeon](https://github.com/AbsolutLeon), [alxhu-dev](https://github.com/alxhu-dev), [Araxxas](https://github.com/Araxxas), [arnowelzel](https://github.com/arnowelzel), [CanePlayz](https://github.com/CanePlayz), [Datacra5H](https://github.com/Datacra5H), [ebnater](https://github.com/ebnater), [lucadsign](https://github.com/lucadsign), [martinwilco](https://github.com/martinwilco), [michaelmairegger](https://github.com/michaelmairegger), [Seeloewen](https://github.com/Seeloewen), [TheScarfix](https://github.com/TheScarfix), [tkohlmeier](https://github.com/tkohlmeier), [VfBFan](https://github.com/VfBFan), [Xeraox3335](https://github.com/Xeraox3335), [yrjarv](https://github.com/yrjarv) |
| <img src='https://flagcdn.com/gr.svg' width=20> &nbsp; Greek - Ελληνικά | 99% | [antwnhsx](https://github.com/antwnhsx), [panos78](https://github.com/panos78), [seijind](https://github.com/seijind), [thunderstrike116](https://github.com/thunderstrike116), [wobblerrrgg](https://github.com/wobblerrrgg) |
| <img src='https://flagcdn.com/ee.svg' width=20> &nbsp; Estonian - Eesti | 51% | [artjom3729](https://github.com/artjom3729) |
| <img src='https://flagcdn.com/gb.svg' width=20> &nbsp; English - English | 100% | [lucadsign](https://github.com/lucadsign), [marticliment](https://github.com/marticliment), [ppvnf](https://github.com/ppvnf) |
| <img src='https://flagcdn.com/es.svg' width=20> &nbsp; Spanish - Castellano | 99% | [apazga](https://github.com/apazga), [dalbitresb12](https://github.com/dalbitresb12), [evaneliasyoung](https://github.com/evaneliasyoung), [guplem](https://github.com/guplem), [JMoreno97](https://github.com/JMoreno97), [marticliment](https://github.com/marticliment), [P10Designs](https://github.com/P10Designs), [rubnium](https://github.com/rubnium), [uKER](https://github.com/uKER) |
| <img src='https://flagcdn.com/ir.svg' width=20> &nbsp; Persian - فارسی‎ | 98% | [ehinium](https://github.com/ehinium), [MobinMardi](https://github.com/MobinMardi) |
| <img src='https://flagcdn.com/fi.svg' width=20> &nbsp; Finnish - Suomi | 100% | [simakuutio](https://github.com/simakuutio) |
| <img src='https://flagcdn.com/fil.svg' width=20> &nbsp; Filipino - Filipino | 96% | [infyProductions](https://github.com/infyProductions) |
| <img src='https://flagcdn.com/fr.svg' width=20> &nbsp; French - Français | 100% | BreatFR, [Entropiness](https://github.com/Entropiness), Evans Costa, [PikPakPik](https://github.com/PikPakPik), Rémi Guerrero, [W1L7dev](https://github.com/W1L7dev) |
| <img src='https://flagcdn.com/in.svg' width=20> &nbsp; Gujarati - ગુજરાતી | 6% |  |
| <img src='https://flagcdn.com/in.svg' width=20> &nbsp; Hindi - हिंदी | 92% | [Ashu-r](https://github.com/Ashu-r), [atharva_xoxo](https://github.com/atharva_xoxo), [satanarious](https://github.com/satanarious) |
| <img src='https://flagcdn.com/hr.svg' width=20> &nbsp; Croatian - Hrvatski | 99% | [AndrejFeher](https://github.com/AndrejFeher), Ivan Nuić, Stjepan Treger |
| <img src='https://flagcdn.com/il.svg' width=20> &nbsp; Hebrew - עִבְרִית‎ | 99% | [maximunited](https://github.com/maximunited), Oryan Hassidim |
| <img src='https://flagcdn.com/hu.svg' width=20> &nbsp; Hungarian - Magyar | 99% | [gidano](https://github.com/gidano) |
| <img src='https://flagcdn.com/it.svg' width=20> &nbsp; Italian - Italiano | 100% | David Senoner, [giacobot](https://github.com/giacobot), [maicol07](https://github.com/maicol07), [mapi68](https://github.com/mapi68), [mrfranza](https://github.com/mrfranza), Rosario Di Mauro |
| <img src='https://flagcdn.com/id.svg' width=20> &nbsp; Indonesian - Bahasa Indonesia | 99% | [agrinfauzi](https://github.com/agrinfauzi), [arthackrc](https://github.com/arthackrc), [joenior](https://github.com/joenior), [nrarfn](https://github.com/nrarfn) |
| <img src='https://flagcdn.com/jp.svg' width=20> &nbsp; Japanese - 日本語 | 99% | [anmoti](https://github.com/anmoti), [BHCrusher1](https://github.com/BHCrusher1), [nob-swik](https://github.com/nob-swik), Nobuhiro Shintaku, sho9029, [tacostea](https://github.com/tacostea), Yuki Takase |
| <img src='https://flagcdn.com/ka.svg' width=20> &nbsp; Georgian - ქართული | 98% | [marticliment](https://github.com/marticliment), [ppvnf](https://github.com/ppvnf) |
| <img src='https://flagcdn.com/in.svg' width=20> &nbsp; Kannada - ಕನ್ನಡ | 8% | [skanda890](https://github.com/skanda890) |
| <img src='https://flagcdn.com/kr.svg' width=20> &nbsp; Korean - 한국어 | 99% | [jihoon416](https://github.com/jihoon416), [minbert](https://github.com/minbert), [MuscularPuky](https://github.com/MuscularPuky), [shblue21](https://github.com/shblue21), [thejjw](https://github.com/thejjw), [VenusGirl](https://github.com/VenusGirl) |
| <img src='https://flagcdn.com/lt.svg' width=20> &nbsp; Lithuanian - Lietuvių | 92% | [dziugas1959](https://github.com/dziugas1959), Džiugas Januševičius, [martyn3z](https://github.com/martyn3z) |
| <img src='https://flagcdn.com/mk.svg' width=20> &nbsp; Macedonian - Македонски | 40% | LordDeatHunter |
| <img src='https://flagcdn.com/no.svg' width=20> &nbsp; Norwegian (bokmål) | 80% | [DandelionSprout](https://github.com/DandelionSprout), [mikaelkw](https://github.com/mikaelkw), [yrjarv](https://github.com/yrjarv) |
| <img src='https://flagcdn.com/no.svg' width=20> &nbsp; Norwegian (nynorsk) | 64% | [yrjarv](https://github.com/yrjarv) |
| <img src='https://flagcdn.com/nl.svg' width=20> &nbsp; Dutch - Nederlands | 100% | [abbydiode](https://github.com/abbydiode), [CateyeNL](https://github.com/CateyeNL), [mia-riezebos](https://github.com/mia-riezebos), [Stephan-P](https://github.com/Stephan-P) |
| <img src='https://flagcdn.com/pl.svg' width=20> &nbsp; Polish - Polski | 100% | [AdiMajsterek](https://github.com/AdiMajsterek), [GrzegorzKi](https://github.com/GrzegorzKi), [H4qu3r](https://github.com/H4qu3r), [ikarmus2001](https://github.com/ikarmus2001), [juliazero](https://github.com/juliazero), [KamilZielinski](https://github.com/KamilZielinski), [kwiateusz](https://github.com/kwiateusz), [RegularGvy13](https://github.com/RegularGvy13), [szumsky](https://github.com/szumsky), [ThePhaseless](https://github.com/ThePhaseless) |
| <img src='https://flagcdn.com/br.svg' width=20> &nbsp; Portuguese (Brazil) | 100% | [maisondasilva](https://github.com/maisondasilva), [ppvnf](https://github.com/ppvnf), [renanalencar](https://github.com/renanalencar), [Rodrigo-Matsuura](https://github.com/Rodrigo-Matsuura), [thiagojramos](https://github.com/thiagojramos), [wanderleihuttel](https://github.com/wanderleihuttel) |
| <img src='https://flagcdn.com/pt.svg' width=20> &nbsp; Portuguese (Portugal) | 99% | [100Nome](https://github.com/100Nome), [NimiGames68](https://github.com/NimiGames68), [PoetaGA](https://github.com/PoetaGA), [Putocoroa](https://github.com/Putocoroa), [Tiago_Ferreira](https://github.com/Tiago_Ferreira) |
| <img src='https://flagcdn.com/ro.svg' width=20> &nbsp; Romanian - Română | 100% | [David735453](https://github.com/David735453), [lucadsign](https://github.com/lucadsign), [SilverGreen93](https://github.com/SilverGreen93), TZACANEL |
| <img src='https://flagcdn.com/ru.svg' width=20> &nbsp; Russian - Русский | 99% | Alexander, [bropines](https://github.com/bropines), [Denisskas](https://github.com/Denisskas), [DvladikD](https://github.com/DvladikD), [flatron4eg](https://github.com/flatron4eg), Gleb Saygin, [katrovsky](https://github.com/katrovsky), Sergey, sklart, [solarscream](https://github.com/solarscream), [tapnisu](https://github.com/tapnisu) |
| <img src='https://flagcdn.com/in.svg' width=20> &nbsp; Sanskrit - संस्कृत भाषा | 8% | [skanda890](https://github.com/skanda890) |
| <img src='https://flagcdn.com/sk.svg' width=20> &nbsp; Slovak - Slovenčina | 99% | [david-kucera](https://github.com/david-kucera), [Luk164](https://github.com/Luk164) |
| <img src='https://flagcdn.com/rs.svg' width=20> &nbsp; Serbian - Srpski | 72% | [daVinci13](https://github.com/daVinci13), [momcilovicluka](https://github.com/momcilovicluka) |
| <img src='https://flagcdn.com/al.svg' width=20> &nbsp; Albanian - Shqip | 100% | [RDN000](https://github.com/RDN000) |
| <img src='https://flagcdn.com/lk.svg' width=20> &nbsp; Sinhala - සිංහල | 10% | [SashikaSandeepa](https://github.com/SashikaSandeepa), [Savithu-s3](https://github.com/Savithu-s3), [ttheek](https://github.com/ttheek) |
| <img src='https://flagcdn.com/si.svg' width=20> &nbsp; Slovene - Slovenščina | 88% | [rumplin](https://github.com/rumplin) |
| <img src='https://flagcdn.com/se.svg' width=20> &nbsp; Swedish - Svenska | 100% | [curudel](https://github.com/curudel), [Hi-there-how-are-u](https://github.com/Hi-there-how-are-u), [kakmonster](https://github.com/kakmonster), [umeaboy](https://github.com/umeaboy) |
| <img src='https://flagcdn.com/ta.svg' width=20> &nbsp; Tamil - தமிழ் | 4% | [nochilli](https://github.com/nochilli) |
| <img src='https://flagcdn.com/ph.svg' width=20> &nbsp; Tagalog - Tagalog | 11% | lasersPew, [znarfm](https://github.com/znarfm) |
| <img src='https://flagcdn.com/th.svg' width=20> &nbsp; Thai - ภาษาไทย | 81% | [apaeisara](https://github.com/apaeisara), [dulapahv](https://github.com/dulapahv), [hanchain](https://github.com/hanchain), [rikoprushka](https://github.com/rikoprushka), [vestearth](https://github.com/vestearth) |
| <img src='https://flagcdn.com/tr.svg' width=20> &nbsp; Turkish - Türkçe | 99% | [ahmetozmtn](https://github.com/ahmetozmtn), [BerkeA111](https://github.com/BerkeA111), [dogancanyr @anzeralp](https://github.com/dogancanyr), [gokberkgs](https://github.com/gokberkgs) |
| <img src='https://flagcdn.com/ua.svg' width=20> &nbsp; Ukrainian - Українська | 99% | Alex Logvin, Artem Moldovanenko, Operator404, [Taron-art](https://github.com/Taron-art) |
| <img src='https://flagcdn.com/pk.svg' width=20> &nbsp; Urdu - اردو | 81% | [digitio](https://github.com/digitio), [digitpk](https://github.com/digitpk), [hamzaharoon1314](https://github.com/hamzaharoon1314) |
| <img src='https://flagcdn.com/vn.svg' width=20> &nbsp; Vietnamese - Tiếng Việt | 100% | [aethervn2309](https://github.com/aethervn2309), [legendsjoon](https://github.com/legendsjoon), [txavlog](https://github.com/txavlog), [vanlongluuly](https://github.com/vanlongluuly) |
| <img src='https://flagcdn.com/cn.svg' width=20> &nbsp; Simplified Chinese (China) | 100% | Aaron Liu, adfnekc, [Ardenet](https://github.com/Ardenet), [arthurfsy2](https://github.com/arthurfsy2), [bai0012](https://github.com/bai0012), BUGP Association, ciaran, CnYeSheng, Cololi, [dongfengweixiao](https://github.com/dongfengweixiao), [enKl03B](https://github.com/enKl03B), [seanyu0](https://github.com/seanyu0), [Sigechaishijie](https://github.com/Sigechaishijie), [SpaceTimee](https://github.com/SpaceTimee), [xiaopangju](https://github.com/xiaopangju), Yisme |
| <img src='https://flagcdn.com/tw.svg' width=20> &nbsp; Traditional Chinese (Taiwan) | 100% | Aaron Liu, [CnYeSheng](https://github.com/CnYeSheng), Cololi, [enKl03B](https://github.com/enKl03B), [Henryliu880922](https://github.com/Henryliu880922), [MINAX2U](https://github.com/MINAX2U), [StarsShine11904](https://github.com/StarsShine11904), [yrctw](https://github.com/yrctw) |

*Percentages based on original UniGetUI translations, and are lower for FluentUpdater.

# Screenshots
 
![image](media/UniGetUI_1.png)

![image](media/UniGetUI_2.png)

![image](media/UniGetUI_3.png)

![image](media/UniGetUI_4.png)

![image](media/UniGetUI_5.png)

![image](media/UniGetUI_6.png)

![image](media/UniGetUI_7.png)

![image](media/UniGetUI_8.png)

# FAQs

**Q: I am unable to install or upgrade a specific Winget package! What should I do?**<br>

A: This is likely an issue with Winget rather than FluentUpdater. 

Please check if it's possible to install/upgrade the package through PowerShell or the Command Prompt by using the commands `winget upgrade` or `winget install`, depending on the situation (for example: `winget upgrade --id Microsoft.PowerToys`). 

If this doesn't work, consider asking for help at [Winget's project page](https://github.com/microsoft/winget-cli).<br>

#

**Q: The name of a package is trimmed with ellipsis — how do I see its full name/id?**<br>

A: This is a known limitation of Winget. 

For more details, see this issue: https://github.com/microsoft/winget-cli/issues/2603.<br>

#

**Q: My antivirus is telling me that FluentUpdater is a virus! / My browser is blocking the download of FluentUpdater!**<br>

A: A common reason apps (i.e., executables) get blocked and/or detected as a virus — even when there's nothing malicious about them, like in the case of FluentUpdater — is because a relatively large amount of people are not using them.

Combine that with the fact that you might be downloading something recently released, and blocking unknown apps is in many cases a good precaution to take to prevent actual malware.

Since FluentUpdater is open source and safe to use, whitelist the app within your antivirus product.<br>

#

**Q: Are Winget/Scoop packages safe?**<br>

A: FluentUpdater, Microsoft, and Scoop aren't responsible for the packages available for download, which are provided by third parties and can theoretically be compromised.

Microsoft has implemented a few checks for the software available on Winget to mitigate the risks of downloading malware. Even so, it's recommended that you only download software from trusted publishers. You may wish to ensure you have some kind of real-time antivirus on your machine.

## Command-line parameters:

Check out the full list of parameters [here](cli-arguments.md).
