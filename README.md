# JSON Localization

Small localization setup for Godot 4 (.NET / C#). One addon, one folder of json files, that's it.

I wrote this because I didn't want to pull a heavy localization framework into my project just to translate a menu. It's now really easy to install since i made a script which installs the autoload automatically.

## What it does

- reads plain `.json` files from `res://languages/` (`en.json`, `de.json`, ...)
- picks the system language on startup, falls back to English if there's no file for it
- `Localization.T("menu_quit")` returns the string in the current language
- supports placeholders for dynamic values, e.g. `Localization.T("welcome", "Dennis", 42)`
- missing keys return the key itself and print one warning (once, not every frame)
- `LanguageChanged` event so your UI can rebuild itself after a language switch

## Setup

> **Note:** Build your C# project (or run the project once with **F5**) **before** enabling the plugin, otherwise Godot may report script errors on first load.

1. Install via Godot **AssetLib** (search for `JSON Localization`) or copy `addons/json_localization/` into your project's `res://addons/` folder.
2. Build your C# project (**Build -> Build Project**).
3. Go to **Project -> Project Settings -> Plugins** and enable **JSON Localization** (this automatically registers `Localization` as an Autoload).
4. **Create a `languages` folder** in `res://` and put one json file per language in it (you can copy `addons/json_localization/sample_en.json` as a starting point):

```text
res://languages/en.json
res://languages/de.json
res://languages/tr.json
```

```json
{
    "menu_quit": "Quit",
    "menu_settings": "Settings",
    "menu_multiplayer": "Multiplayer",
    "welcome": "Welcome {0}, your score is {1}!"
}
```

That's all. New files are picked up automatically, nothing to register.

## Usage

```csharp
// from anywhere
GetNode<Label>("Labels/Quit").Text = Localization.T("menu_quit");

// formatted translations (allowed parameters)
string welcome = Localization.T("welcome", "Dennis", 42);

// switch language at runtime
Localization.SetLanguage("de");

// and react to it
public override void _Ready()
{
    Localization.LanguageChanged += RefreshTexts;
    RefreshTexts();
}

public override void _ExitTree()
{
    Localization.LanguageChanged -= RefreshTexts;
}
```

## Notes

- the file name is the language code: `tr.json` means `tr`. keep it short, `en_US` gets cut down to `en` automatically
- a missing translation is never fatal, the raw key shows up so you notice it in the UI
- `Localization.GetAvailableLanguages()` gives you everything in the folder, handy for a language dropdown
- placeholders like `{0}` and `{1}` are replaced with the values passed to `Localization.T()`

## Example

There's a tiny runnable project under `example/`. Open it in Godot 4 (.NET), hit F5 and switch languages with the dropdown.

## License

MIT, see `LICENSE`.