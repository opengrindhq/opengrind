## Pattern

A tree of folders, walked one name at a time from the root.

## Key insight

A path is a walk from the root, one name per step. Each folder keeps its children by name, so every name on a path costs one lookup. Making a folder or a file means walking down and creating whatever the walk misses.

## Questions that lead there

1. How would you store a folder's contents so that finding one name is quick?
2. If a path has three names, what must you visit to reach the file it names?
3. What must `mkdir` create when the path is three folders deep?
4. When a file already exists and you write to it again, does the statement say to replace the text or add to it?
5. How does `ls` tell a folder from a file, and what does it return for each?

## Traps

- **Making only the last folder.** Ask: "What is above `/a/b/c` right after you make it?" Let them run `deep-chain`.
- **Overwriting on write.** Ask: "What should the second write do to the text already in the file?" Let them run `append-three-times`.
- **Listing in creation order.** Ask: "In what order does the statement want the names?" Let them run `unsorted-make-order`.

## Prerequisites

- Splitting a string on a separator.
- Keeping a table from name to value.
