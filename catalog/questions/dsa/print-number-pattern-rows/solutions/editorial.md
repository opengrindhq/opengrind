## Build each row from its length

Row `i` has `i` digits. Its middle is all 2s and its two ends are 1s, so the whole row follows from its length. Make a row of `i` digits, all 2, then set the first and last digit to 1. Do this for `i` from 1 to `n`, and collect the rows in order.

The only special case is row 1. Its first digit and last digit are the same position, so setting both to 1 leaves a single 1. Writing the ends after the middle handles this for free.

Walk through `n = 5`:

- Row 1: one digit, set to 1: `1`.
- Row 2: `22`, ends set to 1: `11`.
- Row 3: `222`, ends set to 1: `121`.
- Row 4: `2222`, ends set to 1: `1221`.
- Row 5: `22222`, ends set to 1: `12221`.

The result is the list `1`, `11`, `121`, `1221`, `12221`.

The work is O(n^2) time and O(n^2) space. The output itself is `n * (n + 1) / 2` characters, so no method can do better than writing that many characters. Each row costs its own length, and there are no shortcuts that skip any of them.
