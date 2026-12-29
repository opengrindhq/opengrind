A board holds the 26 lowercase letters in rows of five, starting with `a` to `e` in the first row. The letter `z` sits alone in a sixth row, directly below `u`.

<figure data-figure="question"></figure>

A cursor starts on `a`, the top-left letter. Each key does one thing:

- `U` moves the cursor up one row.
- `D` moves the cursor down one row.
- `L` moves the cursor left one column.
- `R` moves the cursor right one column.
- `!` adds the letter under the cursor to the end of an answer string. The cursor stays where it is.

Every move must end on a letter. The four places to the right of `z` hold none, so the cursor can't go there.

Given a string `target`, return a key sequence that builds exactly `target` with as few keys as possible. If several sequences are equally short, return any of them.

## Constraints

- `1 <= target.length <= 100`
- `target` contains only lowercase English letters.
