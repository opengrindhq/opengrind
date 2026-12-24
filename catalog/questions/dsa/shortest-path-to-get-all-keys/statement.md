You are given `grid`, a list of strings of equal length. Each character is one cell:

- `.` is open floor.
- `#` is a wall. You can't enter it.
- `@` is where you start.
- A lowercase letter is a key. Stepping onto it picks it up, and you keep it.
- An uppercase letter is a lock. You can enter it only while holding the key with the same letter in lowercase.

Each step moves you one cell up, down, left or right, inside the grid.

Return the fewest steps needed to pick up every key, in any order, or `-1` if that can't be done. You don't have to open every lock.

<figure data-figure="question"></figure>

## Constraints

- `1 <= grid.length <= 30`
- `1 <= grid[i].length <= 30`
- There is exactly one `@`.
- There are 1 to 6 keys, all different: the first letters of the alphabet.
- A key has at most one lock, and every lock's key is in the grid.
