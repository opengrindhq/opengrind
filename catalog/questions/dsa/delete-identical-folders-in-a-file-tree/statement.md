A file system has a bug that copied many folders. You get `paths`, a list of folders. Each entry is the path of one folder, given as a list of folder names from the top. So `["one", "two"]` is the folder `two` inside the folder `one`.

<figure data-figure="question"></figure>

Two folders are **identical** when they hold subfolders with the same names, and each pair of subfolders with the same name is identical too. Only what is inside a folder matters, not its own name or where it sits. Any two empty folders are identical.

Mark every folder that has at least one subfolder and is identical to another folder. Empty folders are never marked. Then delete each marked folder together with everything inside it.

The deletion runs only once. If two folders become identical because of it, they stay.

Return the paths of the folders that remain, in any order. The top level itself is not a folder, so it is never marked or returned.

## Constraints

- 1 <= `paths.length` <= 2 * 10^4
- 1 <= `paths[i].length` <= 500
- Each folder name is 1 to 10 lowercase English letters.
- The total number of names in all paths, `sum(paths[i].length)`, is at most 2 * 10^5.
- No path appears twice.
- The paths can come in any order.
- Every path's parent (the path without its last name) is also in `paths`, unless the path has only one name.
