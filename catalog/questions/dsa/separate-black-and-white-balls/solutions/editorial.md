## Swap out-of-order neighbours until none are left

Scan the row and swap any black ball that sits right before a white ball. Repeat the scans until no such pair is left, and count the swaps. Every swap is a legal step, so the count is right. But a row of 100,000 balls can need billions of swaps, and each scan costs a full pass over the row. The work is O(n²) time in the worst case, and O(n) space for the working copy of the row.

## Count the black balls before each white ball

A swap of two neighbours that are black then white fixes exactly one such pair, and it never fixes more than one. The row is in order when none are left. So the fewest steps equals the number of pairs where a black ball stands to the left of a white ball. You don't need to list the pairs.

Walk the row once. Count the black balls seen so far. Each time a white ball appears, add the count to the total.

Walk through `1100`:

| Ball | Black balls seen | Total |
|---|---|---|
| 1 (black) | 1 | 0 |
| 1 (black) | 2 | 0 |
| 0 (white) | 2 | 2 |
| 0 (white) | 2 | 4 |

The answer is 4: each white ball at the end passes both black balls.

This takes O(n) time and O(1) space. The total can reach about 2.5 billion on a long row, so keep it in a 64-bit number.
