You are given `paths`, a list of strings. Each string describes one directory and the files that sit directly in it.

The first word of a string is the directory, such as `root/lib`, or just `root` for the top directory. After it come one or more files, separated by single spaces. Each file is written as `name(content)`, where the content is the text inside the brackets.

A file's full path is its directory, then `/`, then its name. For example, the file `1.txt(abc)` listed under `root/lib` has the full path `root/lib/1.txt`.

Return every group of files that hold the same content, where a group has at least two files. Two files in the same directory can be duplicates too. If no content repeats, return an empty list. The groups can come in any order, and so can the paths inside each group.

## Constraints

- `1 <= paths.length <= 2 * 10^4`
- `1 <= paths[i].length <= 3000`
- `1 <= sum of paths[i].length <= 5 * 10^5`
- Contents are not empty and are made of lowercase letters and digits. File names end in `.txt`.
- No two files in one directory have the same name.
