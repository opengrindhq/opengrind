## Compare every pair of files

Two duplicates can sit anywhere: in one directory, or in the first string and the last. Their names say nothing. Only the contents tell.

So first turn the strings into a plain list of files. Split a string on spaces: the first word is the directory, and each later word is `name(content)`. Cut that word at the opening bracket and drop the closing one. Join the directory, a `/` and the name to get the full path.

The simplest way to find duplicates is then to compare every pair. Take a file, compare its content with every file after it, and collect the matches. A file already in a group is skipped, or it would start the same group again.

The picture below walks the last example. The grid has a cell for every pair of files, and each step fills one row.

<figure data-figure="every-pair"></figure>

It is correct, because each file is compared with every later one unless its group is already complete. But if no content repeats, no row is skipped. Then 20,000 files need about 200 million comparisons.

For `F` files with contents of up to `L` characters, comparing takes up to O(F² × L) time. Reading the strings and building the paths adds O(T), where `T` counts the characters in the input and in all the full paths. The list of files takes O(T) space.

## Group paths by their contents in one pass

Most of those comparisons find a difference and nothing else. Could a file find its duplicates without trying the others?

Every file in a group holds the same content. So the content itself can be the label of the group. Keep a table from content to a pile of paths. For each file:

1. Build its full path and cut out its content.
2. If the content is in the table, add the path to that pile.
3. If not, start a new pile under that content.

A table that finds a value by its key like this is called a hash map. At the end, return the piles with at least two paths.

The picture below runs this on the same files. Watch each path go straight to one row of the table.

<figure data-figure="piles"></figure>

We can't drop the owl pile when it opens, because a later file may still match it. That is why the piles are filtered only after every file is read.

### Why it is correct

Two files with the same content always land on the same pile. Two files with different contents never do. So each pile holds all the files with one content, and nothing else. A pile with two or more paths is exactly a group, and a pile with one path is a file with no duplicate.

### Traps

- **Asking for two directories.** On `["lib 1.txt(k) 2.txt(k)"]`, both files sit in `lib`, and they are still a group. Code that wants files from different directories returns nothing.
- **Using the name as the key.** In the picture, `work/a.txt` and `work/old/a.txt` share a name but hold cat and owl. They are not duplicates.

### Cost

Each character of the input is read a fixed number of times. Each full path is built once, and hashing a content takes time in its length. So the whole run takes O(T) time on average, with `T` as before. The table holds the contents and paths, which is O(T) space.

The paths are counted because a long directory name is copied into the path of every file under it.
