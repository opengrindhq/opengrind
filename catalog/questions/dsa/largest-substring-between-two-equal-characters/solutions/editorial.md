## Check every pair of matching positions

Try every pair of positions `i` and `j` with `i` less than `j`. When the letters match, the gap between them is `j - i - 1`. Keep the largest gap seen. If no pair matches, the answer is -1. This is correct, and at 300 characters it is quick, with about 45,000 pairs at most. The time is O(n^2) and the space is O(1).

## Remember each letter's first position

A letter's widest gap always runs from its first occurrence to its last. Any later occurrence sits closer in. So we only need to remember where each letter first appeared.

Walk the string once. When a letter is new, store its position. When a letter comes back, its gap is the current position minus the stored position minus one. Keep the largest. There are only 26 letters, so the table is tiny. The time is O(n) and the space is O(1).

Walkthrough on `pqrsp`:

| Position | Letter | Seen before? | Stored position | Gap |
|---|---|---|---|---|
| 0 | p | no | store 0 | |
| 1 | q | no | store 1 | |
| 2 | r | no | store 2 | |
| 3 | s | no | store 3 | |
| 4 | p | yes | 0 | 4 - 0 - 1 = 3 |

The best gap is 3, so the answer is 3.
