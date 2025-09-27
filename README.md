# MdiPictoGenerator

Generate a strongly-typed C# constants class from Material Design Icons (`@mdi/svg`) `meta.json`.

---

## Features

- Auto-downloads `meta.json` from the official CDN (https://unpkg.com/@mdi/svg/meta.json)  
- Generates a `.cs` file with constants for all icons  
- Includes XML doc comments with full metadata: aliases, tags, styles, author, version, deprecated status, codepoint  
- Marks deprecated icons with `[Obsolete]`  
- CLI-friendly with named flags and shortcuts:
  - `--output` / `-o` → output file (required)  
  - `--namespace` / `-n` → namespace (optional, default: `MdiPictoGenerator`)  
  - `--class` / `-c` → class name (optional, default: `MdiIcons`)  
  - `--help` / `-h` → show help  

---

## Usage

> **Important:** When using `dotnet run`, always separate your arguments with `--` so they are passed to your app.

Generate icons.cs with defaults:

    dotnet run -- -o ./MdiIcons.cs

Custom namespace:

    dotnet run -- -o ./MdiIcons.cs -n MyApp.Icons

Custom namespace and class name:

    dotnet run -- -o ./MdiIcons.cs -n MyApp.Icons -c MyIconSet

Show help:

    dotnet run -- -h

---

## Output Example

    namespace MdiPictoGenerator
    {
        /// <summary>
        /// Material Design Icons (auto-generated from meta.json).
        /// </summary>
        public static class MdiIcons
        {
            /// <summary>
            /// Icon: ab-testing
            /// Aliases: []
            /// Tags: Developer / Languages
            /// Styles: []
            /// Author: Michael Richins
            /// Version: 4.0.96
            /// Deprecated: False
            /// Codepoint: U+F01C9
            /// </summary>
            public const string AbTesting = "\uF01C9";
        }
    }

---

## Notes

- The `.cs` file path **must** end with `.cs`. The generator will throw an error otherwise  
- Deprecated icons are automatically marked with `[Obsolete]`  
- XML doc comments include all metadata 
- Defaults:
  - Namespace = `MdiPictoGenerator`  
  - Class = `MdiIcons`  

---

## License

MIT License – see `LICENSE` file

