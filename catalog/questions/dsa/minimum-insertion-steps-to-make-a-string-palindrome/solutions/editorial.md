## Recurse on the two ends

Look at the first and last letters of the string. If they match, the pair can sit as mirror images, so the cost is the cost of the middle. If they differ, one insertion can make them match, either by adding a copy of the last letter at the front or a copy of the first letter at the end. Take the cheaper of the two pieces that remain after dropping one end.

This is correct, but it is slow. The same middle piece is reached again and again through different paths, and each mismatch doubles the number of calls. On a long random string this is exponential time.

## Fill a table of costs for every piece

Let `cost[i][j]` be the fewest insertions that make `s[i..j]` a palindrome. A single letter costs 0, and so does an empty piece. Fill the table for longer and longer pieces: a matching pair takes `cost[i+1][j-1]`, and a mismatch takes `1 + min(cost[i+1][j], cost[i][j-1])`.

Filling by start position from the right, and by end position from the left, means every piece is ready before a longer piece needs it. The answer is `cost[0][n-1]`.

This is O(n²) time and O(n²) space. With at most 500 letters, that is a quarter of a million cells.

On the first example, `abca`:

| Piece | Ends | Cost |
|---|---|---|
| `ab` | a, b differ | 1 + min(0, 0) = 1 |
| `bc` | b, c differ | 1 + min(0, 0) = 1 |
| `ca` | c, a differ | 1 + min(0, 0) = 1 |
| `abc` | a, c differ | 1 + min(1, 1) = 2 |
| `bca` | b, a differ | 1 + min(1, 1) = 2 |
| `abca` | a, a match | cost of `bc` = 1 |

The whole string costs 1: insert a copy of `c` between the a and the b.
