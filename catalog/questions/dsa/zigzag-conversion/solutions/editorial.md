## Work out each character's row, then collect row by row

Each character's row depends only on its position. Count the positions in a full cycle of the zigzag: going down `rows` steps and back up `rows - 2` steps, so the cycle has `2 × (rows - 1)` positions. Within a cycle, the first `rows` positions go down the rows and the rest climb back. For each row from the top, scan the whole text and keep the characters that land there. This is correct, but it scans the text once per row: O(n × rows) time, O(n) space. A single row has no cycle, so return the text as it is. At these limits a million steps is fast enough, so this approach passes every test.

## Bounce between the rows as you read

Walk the text once. Keep a list of characters for each row, a current row, and a direction. Put each character in the current row. Then move one row in the current direction, and flip the direction when the top or the bottom row has been used. At the end, join the lists from the top row down.

Take `s = "ABCDEFG"` with 3 rows. The current row goes 0, 1, 2, 1, 0, 1, 2. The rows fill like this:

| Character | Row | Top to bottom so far |
|---|---|---|
| A | 0 | A |
| B | 1 | A, B |
| C | 2 | A, B, C |
| D | 1 | A, BD, C |
| E | 0 | AE, BD, C |
| F | 1 | AE, BDF, C |
| G | 2 | AE, BDF, CG |

Joined, the result is `AEBDFCG`. Each character is handled once, so the time is O(n). The lists hold every character, so the space is O(n).

Both approaches return the same answer on every test.
