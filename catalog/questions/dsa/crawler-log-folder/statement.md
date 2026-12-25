A file system keeps a log of the moves a user makes between folders. The user starts in the main folder and makes the moves in order. Each move is one of three kinds:

- `"../"` goes to the parent folder. In the main folder it does nothing.
- `"./"` stays in the current folder.
- `"x/"` goes into the child folder named `x`. That folder always exists.

<figure data-figure="question"></figure>

Given the list of moves `logs`, return the fewest moves needed to get from the folder where the log ends back to the main folder. The moves back are of the same three kinds.

## Constraints

- `1 <= logs.length <= 10^3`
- `2 <= logs[i].length <= 10`
- Each `logs[i]` is `"../"`, `"./"`, or a folder name followed by `/`.
- Folder names contain only lowercase English letters and digits.
