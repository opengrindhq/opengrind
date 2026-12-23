You are given `paths`, a list of strings. Each string describes one directory and files directly inside it. The same directory may appear in more than one string.

A string starts with the directory, such as `docs/x`. After it come one or more files, separated by single spaces. Each file is written as `name(content)`: its name, then the text it holds in brackets.

A file's full path is its directory, then `/`, then its name. So `1.txt(hello)` listed under `docs/x` has the full path `docs/x/1.txt`.

Files are duplicates when they hold the same content. Return every group of duplicates as a list of full paths.

<figure data-figure="question"></figure>

- A group holds all the files with one content, and at least two of them. A file with no duplicate is left out.
- Two files in the same directory can be duplicates too.
- If no content repeats, return an empty list.
- The groups can come in any order, and so can the paths inside a group.

## Constraints

- `1 <= paths.length <= 2 * 10^4`
- `1 <= paths[i].length <= 3000`
- `1 <= sum of paths[i].length <= 5 * 10^5`
- Contents are not empty and are made of lowercase letters and digits. File names end in `.txt`.
- No two files in one directory have the same name.
