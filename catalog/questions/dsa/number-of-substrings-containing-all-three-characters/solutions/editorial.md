## Check every substring

Fix a start. Extend the end one character at a time, keeping a set of the letters seen so far. Each time the set holds all three letters, that substring counts. Repeat for every start. This checks about n²/2 substrings for a string of n characters, so it is O(n²) time and O(1) space. For 50,000 characters it is far too slow.

## Count starts from the latest letter positions

Walk the string once. Keep the most recent position of `a`, `b` and `c`, with -1 for a letter not seen yet. Look at the right end at position `i`.

- If any letter is still missing, no substring ending here works.
- Otherwise, a substring from `start` to `i` works exactly when `start` is at or before the earliest of the three positions. Each of those starts gives a different substring, so add the earliest position plus one.

Each step does a constant amount of work, so this is O(n) time and O(1) space.

Walk through the first example, `bbacba`. Positions are counted from 0.

| Right end | Last a | Last b | Last c | Earliest | Adds |
|---|---|---|---|---|---|
| 0 (b) | none | 0 | none | none | 0 |
| 1 (b) | none | 1 | none | none | 0 |
| 2 (a) | 2 | 1 | none | none | 0 |
| 3 (c) | 2 | 1 | 3 | 1 | 2 |
| 4 (b) | 2 | 4 | 3 | 2 | 3 |
| 5 (a) | 5 | 4 | 3 | 3 | 4 |

The total is 2 + 3 + 4 = 9.
