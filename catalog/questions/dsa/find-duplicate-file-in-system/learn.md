## Pattern

Collect items under a key, then keep the keys that collected more than one item.

## Key insight

Two files are duplicates when their contents match, so the contents are the key. Read every file once, file its full path under its contents, and every group comes out of the same pass. Comparing files pair by pair is never needed.

## Questions that lead there

1. Which part of each entry tells you two files are duplicates?
2. How many files are in the input, and how many comparisons do all pairs need?
3. Each line lists several files after one directory. What does a full path look like for each?
4. If you collect every path under its contents, how do you know which lists are groups?
5. Does the directory matter for matching, or only for building the path?

## Traps

- **Requiring files from different folders.** Ask whether the statement says a duplicate must come from another folder. Let them run `trap-same-folder`.
- **Matching by file name.** Ask what two files with the same name in different folders but different contents should do. Let them run `trap-same-folder-mixed`.

## Prerequisites

- Splitting strings on spaces and on a character.
- Maps from a key to a list of values.
