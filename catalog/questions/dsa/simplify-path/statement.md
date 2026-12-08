A Unix-style absolute path starts with a slash. Its parts are separated by slashes. Each part is one of these:

- a name, such as `docs`, `a_b` or `.hidden`, or any other part that is not exactly one or two dots (such as `...` or `a..`), which is an ordinary name;
- a single dot `.`, which means the current directory and changes nothing;
- two dots `..`, which mean the directory above and undo the last name kept.

Several slashes in a row count as one slash. A trailing slash is not part of the path. You cannot go above the root, so a double dot at the root changes nothing.

Return the simplified path. It starts with one slash, its names are separated by exactly one slash, it finishes on a name unless the whole answer is the root `/`, and it has no single-dot or double-dot parts.

## Constraints

- `1 <= path.length <= 3000`
- `path` contains only English letters, digits, `.`, `/` and `_`.
- `path` is a valid absolute Unix path, so it starts with `/`.
