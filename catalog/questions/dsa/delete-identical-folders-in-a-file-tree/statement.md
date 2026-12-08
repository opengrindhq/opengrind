A file system has a bug that copied many folders. You get `paths`, a list of folders. Each entry is the absolute path of one folder, written as the list of folder names from the top, so `["one", "two"]` means `/one/two`.

Two folders are identical when they have the same subfolder names, and each subfolder is identical to the subfolder with the same name in the other folder. Only what is inside a folder matters, not where it sits. Any two empty folders are identical to each other.

Mark each folder that has at least one subfolder and is identical to another folder. Identical folders can sit inside one another, and both count. Empty folders are never marked. Then delete every marked folder together with everything inside it. The file system runs this deletion only once, so a folder that becomes identical to another only after the deletion stays.

Return the paths of the folders that remain, in any order. The top level is not a folder, so it is never returned.

## Constraints

- 1 <= `paths.length` <= 2 * 10^4
- 1 <= `paths[i].length` <= 500
- Each folder name is 1 to 10 lowercase English letters.
- The total length of all paths, `sum(paths[i].length)`, is at most 2 * 10^5.
- No path appears twice.
- Every path's parent (the path without its last name) is also in `paths`, unless the path has one name.
