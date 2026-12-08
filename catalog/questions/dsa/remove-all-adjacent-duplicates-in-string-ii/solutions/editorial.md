## Delete one run and start over

Look for `k` equal letters in a row with a string search. Delete them, and search again from the start. Repeat until no run is left. Any order of deletions gives the same answer, so this is correct.

Each deletion rebuilds the string, and there can be about n / k deletions. With many deletions this is O(n²) time.

## Stack of letters with counts

Walk the string once and keep a stack of pairs: a letter and how many copies of it sit in a row at the end of what is kept. A new letter that matches the top pair raises that pair's count. When the count reaches k, the pair is removed. A letter that does not match starts a new pair with count 1.

Only the top pair can join with a new letter, so checking the top after each letter is enough to catch every new run. Each letter is pushed or popped at most once: O(n) time and O(n) space. At the end, expand each pair into its letter repeated count times.

Walk through `pqqqrrp` with `k = 3`:

| Letter | Action | Stack (letter × count) |
|---|---|---|
| p | new pair | p×1 |
| q | new pair | p×1 q×1 |
| q | count up | p×1 q×2 |
| q | count reaches 3, pop | p×1 |
| r | new pair | p×1 r×1 |
| r | count up | p×1 r×2 |
| p | new pair | p×1 r×2 p×1 |

Expanded, the stack gives `prrp`.
