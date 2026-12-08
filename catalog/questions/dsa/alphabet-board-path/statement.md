A board holds the 26 lowercase letters. The letters sit in rows of five: the first row is `a` to `e`, the second is `f` to `j`, the third is `k` to `o`, the fourth is `p` to `t` and the fifth is `u` to `y`. The letter `z` sits alone in a sixth row, directly below `u`.

A cursor starts on `a`, the top-left letter. Four keys move it:

- `U` moves the cursor up one row.
- `D` moves the cursor down one row.
- `L` moves the cursor left one column.
- `R` moves the cursor right one column.

A move that would take the cursor off the board is not allowed, so a valid key sequence never does that. The key `!` adds the letter under the cursor to an answer string.

Given `target`, return a key sequence that builds exactly `target` with as few keys as possible. If several sequences are equally short, return any of them.

## Constraints

- `1 <= target.length <= 100`
- `target` contains only lowercase English letters.
