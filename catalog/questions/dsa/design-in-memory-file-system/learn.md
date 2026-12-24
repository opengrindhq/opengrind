## Pattern

A tree of folders, walked one name at a time from the root.

## Key insight

A path is a walk from the root, one lookup for each name. If each folder keeps its own contents by name, the folder where the walk ends already holds everything a listing needs. No other folder has to be searched.

## Questions that lead there

1. Show `question`. What does each call need to find: one file, or everything inside a folder?
2. What is the plainest way to store all this? What if every folder and file is kept under its full path?
3. With that store, how do you list `/home`? Show `scan`, then step through it.
4. Why is `/home/pics/old` left out, though it starts with `/home/`?
5. How many paths were read to find three names? What if a million files were stored?
6. What could each folder keep, so that a listing never reads the other paths?
7. Then how do you get from the root to `/home/pics/old`? Show `walk`, then step through the first `mkdir`.
8. The second `mkdir` starts with `home` too. What should happen to that name? Step to it.
9. Where does the walk stop for a write, a read and a listing? Show `calls`, then step through it.
10. `ls` is given the path of a file. How does it tell, and what does it return?

## Traps

- **Making only the last folder.** Ask: "What is inside `/a` right after you make `/a/b/c`?" Let them run `deep-chain`.
- **Overwriting on write.** Ask: "What should the second write do to the text already in the file?" Let them run `append-three-times`.
- **Listing in the order made.** Ask: "In what order does the statement want the names?" Let them run `unsorted-make-order`.
- **Treating a file's path as a folder.** Ask: "What comes back when you list the path of a file?" Let them run `file-listed-by-name`.
- **Matching a path with no slash after it.** In the full-path version, ask whether `/abc` is inside `/ab`. Let them run `same-prefix-names`.

## Prerequisites

- Splitting a string on a separator.
- Hash maps: finding a value by its key.
- Following links from one object to the next.
