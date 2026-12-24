You get an absolute Unix-style path. It starts at the root, `/`, and its parts are separated by slashes. Each part is one of these:

- `.` means the directory you are in, so it changes nothing.
- `..` means the directory above. Nothing is above the root, so there it changes nothing.
- Any other part is the name of a directory or file. `docs`, `.hidden`, `...` and `a..` are all names.

Several slashes in a row count as one.

<figure data-figure="question"></figure>

Return the shortest path to the same place, with no `.` or `..` parts. It starts with one slash and has exactly one slash between names. It doesn't end with a slash, unless the answer is the root `/` itself.

The path is only text: you don't check that any name exists.

## Constraints

- `1 <= path.length <= 3000`
- `path` has only English letters, digits, `.`, `/` and `_`.
- `path` starts with `/`.
