A grid is a map of rooms. Each cell holds one of these:

- `.` is open floor.
- `#` is a wall. You cannot step into it.
- `@` is the start. There is exactly one.
- A lowercase letter is a key. Stepping onto it picks the key up, and you keep it.
- An uppercase letter is a lock. You can step onto it only while holding the key with the same letter in lowercase.

Every key has exactly one lock, and the keys are the first `k` letters of the alphabet for some `k` from 1 to 6.

Each step moves you one cell up, down, left or right. You cannot leave the grid. Stepping onto a key you already hold is fine.

Return the fewest steps needed to pick up every key, or `-1` if that cannot be done.

## Constraints

- `1 <= grid.length <= 30`
- `1 <= grid[i].length <= 30`
- Every row has the same length.
- There is exactly one `@` in the grid.
- The grid holds between 1 and 6 keys, and each key has exactly one matching lock.
