A file system is written as a text listing with one entry per line. A line starts with zero or more tab characters, and the number of tabs is its depth. A line with no tabs sits at the top level. A line at depth `d` sits inside the most recent line at depth `d - 1`.

An entry whose name contains a dot is a file. Any other entry is a directory. A file never has entries inside it.

The path to an entry is the names on the way down to it, joined with `/`. Its length counts every character in that path, including the `/` characters.

Find the longest absolute path that leads to a file, and return its length. If the listing has no file, return `0`.

## Constraints

- `1 <= listing.length <= 10^4`
- The lines are separated by newline characters. Each line is some tabs followed by a name.
- A name uses letters, digits, spaces and dots, and has at least one character. Spaces count as part of a name, even at its start.
- The depth of each line is at most one more than the depth of the line before it.
- No file has entries inside it.
