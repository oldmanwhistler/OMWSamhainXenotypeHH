# Samhain Xenotype - Hidden Hungers

- EN: Adds Masked (Anonymity) and Candy craving needs to the [Samhain Xenotype](https://steamcommunity.com/sharedfiles/filedetails/?id=3829680933) to fully unlock their Halloween horror theme.
- ZH: 为“萨温”（Samhain）异种类型添加了“甜点需求”与“匿名需求”，从而完整呈现其万圣节恐怖主题。
- KO: '삼하인(Samhain)' 제노타입에 '디저트' 욕구와 '익명성' 욕구를 추가하여, 할로윈 공포 테마를 온전히 구현할 수 있도록 합니다.
- JA: サムハイン（Samhain）」ゼノタイプに「デザート」と「匿名性」の欲求を追加し、ハロウィーンのホラーというテーマを最大限に引き出します。
- RU: Добавляет ксенотипу «Самхейн» (Samhain) потребности в десертах и ​​анонимности, чтобы в полной мере раскрыть его тематику хеллоуинских ужасов.
- ES: Añade la necesidad de «Postre» y la necesidad de «Anonimato» al xenotipo Samhain, para así desplegar por completo su temática de terror de Halloween.
- FR: Ajoute le besoin de « dessert » et le besoin d’« anonymat » au xénotype Samhain, afin de concrétiser pleinement sa thématique d’horreur propre à Halloween.

## What You Get

- Samhain with Masked gene will have to wear FullHead covering masks.
  - Worker-Masked and Soldier-Masked automatic apparel presets to make setup easier.
- Samhain with Sweet Tooth gene will require "candy".
- Costume Pool: Samhain joiners wear costumes from various mods if they are installed.
- Ideology Presets: Adds 2-4 new ideology presets themed around Darkness.

## Inspiration

Inspired by [Sam: The Soul of Halloween](https://samthesoulofhalloween.com/) created and owned by filmmaker Michael Dougherty. Sam was created in 1996 and can be seen in the 2007 movie "Trick R Treat" as well as several short films on YouTube and his website.

## Minimum Requirements

- Biotech DLC
- [Samhain Xenotype](https://steamcommunity.com/sharedfiles/filedetails/?id=3829680933) (and it's dependencies)

## Additional Content

These aren't required but they unlock additional content.

- [Vanilla Memes and Structures Expanded](https://steamcommunity.com/sharedfiles/filedetails/?id=2636329500) - Enables more ideology presets.
- [Sam's Trick or Treat costume](https://steamcommunity.com/sharedfiles/filedetails/?id=3827335380) - Costume from the movie added to starting scenario.
- [Candy Need supported mods](https://github.com/oldmanwhistler/OMWSamhainXenotypeHH/blob/main/Docs/Candy-Supported.md)
- [Masked Need supported mods](https://github.com/oldmanwhistler/OMWSamhainXenotypeHH/blob/main/Docs/Costumes-Supported.md)****

## Masked Need

The Costumed gene enables the Masked need to wear a full head covering.

![gene](https://raw.githubusercontent.com/oldmanwhistler/OMWSamhainXenotypeHH/refs/heads/main/Docs/images/costumed.png)

![Masked](https://raw.githubusercontent.com/oldmanwhistler/OMWSamhainXenotypeHH/refs/heads/main/Docs/images/need_masks.png)

### Masked Apparel Policies

To make life easier there are two new apparel policies "Worker-Masked" and "Soldier-Masked" that are copies of the worker/soldier policies but only allow FullHead apparel.

There is a mod setting on the Debug tab that will update the apparel policy if you've changed Worker/Soldier. It will also update whenever a save is loaded.

## Candy Need

The Sweet Tooth gene enables the Candy need.

![gene](https://raw.githubusercontent.com/oldmanwhistler/OMWSamhainXenotypeHH/refs/heads/main/Docs/images/sweet_tooth.png)

![Candy](https://raw.githubusercontent.com/oldmanwhistler/OMWSamhainXenotypeHH/refs/heads/main/Docs/images/need_sweets.png)

## Candies

The mod settings Candy tab [lists of all the food/drugs that satisfy the candy need](https://github.com/oldmanwhistler/OMWSamhainXenotypeHH/blob/main/Docs/Candy.md).

![candies](https://raw.githubusercontent.com/oldmanwhistler/OMWSamhainXenotypeHH/refs/heads/main/Docs/images/candies.png)

See [list of mods supported for the Candy need](https://github.com/oldmanwhistler/OMWSamhainXenotypeHH/blob/main/Docs/Candy-Supported.md)

## Costume Pool

Samhain will generate with a costume from the "Costume Pool" that can be configured from mod settings.

The mod settings can allow any FullHead apparel from any mod to be part of the costume pool.

To make it work better "out of the box" I added built-in support for a lot of Halloween and Medieval mods.

See [list of mods supported for the Costume Pool](https://github.com/oldmanwhistler/OMWSamhainXenotypeHH/blob/main/Docs/Costumes-Supported.md).

![halloween costumes](https://raw.githubusercontent.com/oldmanwhistler/OMWSamhainXenotypeHH/refs/heads/main/Docs/images/costume_halloween.png)
![medieval styles](https://raw.githubusercontent.com/oldmanwhistler/OMWSamhainXenotypeHH/refs/heads/main/Docs/images/costume_medieval.png)

## Ideology Presets

Adds darkness-based ideology presets using existing memes and memes from Vanilla Expanded.

### Shadow Raiders

![shadow raiders](https://raw.githubusercontent.com/oldmanwhistler/OMWSamhainXenotypeHH/refs/heads/main/Docs/images/ideology_shadow_raiders.png)

### Wandering Scrappers

Roleplay as Jawas.

![wandering scrappers](https://raw.githubusercontent.com/oldmanwhistler/OMWSamhainXenotypeHH/refs/heads/main/Docs/images/ideology_wandering_scrappers.png)

### Dark Anonymity

![dark anonymity](https://raw.githubusercontent.com/oldmanwhistler/OMWSamhainXenotypeHH/refs/heads/main/Docs/images/ideology_dark_anonymity.png)

### Faceless Seers

![faceless seers](https://raw.githubusercontent.com/oldmanwhistler/OMWSamhainXenotypeHH/refs/heads/main/Docs/images/ideology_faceless_seers.png)

## Technical Details

- Safe to add to save. Safe to remove from save.****
- Mod setting to disable Masked/Candy needs to tweak the rates of increase/decrease. If you don't want to use either need then don't use this mod.
- There are several costume masks that aren't FullHead apparel, but I patch them so they work with the anonymity need because they are COOL and HALLOWEEN THEMED.
  - Lava’s Spooky Halloween: Cambion Mask, Harlequin Mask, Devil Mask, Skull Mask — originally Eyes.
  - Lisa’s Peasant Apparel: Executioner Hood, Plague Doctor Mask — originally UpperHead.
  - Pan-Halloweenie Integration II: Witches Hat, Mummy Head, Wolfman Mask, Devil Head — originally UpperHead.
  - Biomes! Fossils: Carnivore, Herbivore, and Mascot Dino Hats — originally UpperHead.
  - Ponpeco Kids' Clothes: Witch Hat, Werewolf Hood, Cat Ear Hood, and Dino Hood - originally UpperHead.

## Language Support

- English with machine translations for Simplified Chinese, Korean, Japanese, Russian, Spanish, and French.

## Links

- [Changelog](https://github.com/oldmanwhistler/OMWSamhainXenotypeHH/blob/main/Docs/CHANGELOG.md)
- [Steam](https://steamcommunity.com/sharedfiles/filedetails/?id=3830647035)
- [GitHub](https://github.com/oldmanwhistler/OMWSamhainXenotypeHH)
- [AI Disclosure](https://github.com/oldmanwhistler/OMWSamhainXenotypeHH/blob/main/Docs/AI.md)
- [MIT License](https://github.com/oldmanwhistler/OMWSamhainXenotypeHH/blob/main/LICENSE)

## DISCLAIMER

This is an unofficial, non-commercial fan work, not affiliated with, endorsed by, or sponsored by Michael Dougherty or Sam: The Soul of Halloween. It does not include any assets or intellectual propery from Michael Dougherty, Trick 'R Treat, etc.

![Samhain gathering](https://raw.githubusercontent.com/oldmanwhistler/OMWSamhainXenotypeHH/refs/heads/main/Docs/images/splash-big.png)

keywords: halloween, trick or treat, costumes, medieval overhaul
