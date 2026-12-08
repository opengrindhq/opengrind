## Build the full path for every line

Walk the lines in order. Keep the names on the way down to the current line. Each line has a depth, the number of leading tabs, so first cut the names back to that depth, then add the line's name. Join the names with slashes. If the line is a file, its joined path is a candidate for the answer.

This is correct and easy to follow. The cost is that each line joins its whole path again, so the time is O(L²) for a listing of length L. The space is O(L).

## Keep one path length per depth

A line's path is its parent's path, plus a slash, plus its own name. So only the length of each parent matters, and the parent of a line is always the latest directory one depth up.

Keep a stack with one entry per depth: the path length of the latest directory at that depth. For each line, drop the entries at its depth or deeper, since they belong to an earlier branch. The top entry is now the parent. The line's length is the parent's length plus one slash plus its name. If the line is a file, that length is a candidate. If it is a directory, push the length.

Take `root`, `\tdocs`, `\t\tnotes.txt`. The stack holds `4` after `root`. `docs` is at depth 1, so its length is 4 + 1 + 4 = 9, and the stack becomes `[4, 9]`. `notes.txt` is at depth 2, so its length is 9 + 1 + 9 = 19, a file, so the answer is 19.

Each line is read once and pushed or popped at most once, so the time is O(L). The stack holds one entry per depth, so the space is O(D), where D is the deepest level.
