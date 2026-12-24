A file system is given as a text listing with one entry per line. Each line is zero or more tab characters, then the entry's name. The number of tabs is the entry's depth, so an entry with no tabs is at the top level. An entry at depth `d` is inside the nearest line above it at depth `d - 1`.

<figure data-figure="question"></figure>

An entry whose name contains a dot is a file. Any other entry is a directory. A file never has entries inside it.

The path to an entry is the names on the way down to it, from the top level, joined with `/`. There is no `/` at the start. Its length counts every character, including each `/`.

Return the length of the longest path that leads to a file, or `0` if the listing has no file.

## Constraints

- `1 <= listing.length <= 10^4`
- The lines are separated by newline characters.
- A name has at least one character: letters, digits, spaces and dots. Spaces are part of the name, even at its start.
- The first line has depth `0`. Each later line is at most one deeper than the line before it.
