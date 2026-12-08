A file system keeps a log of each folder move a user makes. Start in the main folder, then apply the moves in order. Each move is one of three kinds:

- `"../"` moves to the parent folder. In the main folder it does nothing.
- `"./"` stays in the current folder.
- `"x/"` moves into the child folder named `x`. That folder always exists.

Given a list of moves `logs`, return the fewest moves it takes to get back to the main folder from where the log ends, using the same kinds of moves.

## Constraints

- `1 <= logs.length <= 10^3`
- `2 <= logs[i].length <= 10`
- Each `logs[i]` is a folder name followed by `/`, or one of `"../"` and `"./"`.
- Folder names contain only lowercase English letters and digits.
