## Try every order of the pieces

Join the pieces in one order, compare the result with `arr`, and try the next order if it does not match. Stop with true at the first match. This is correct, but with `k` pieces there are `k!` orders, so it becomes hopeless once there are more than a handful of pieces. It takes O(k! · n) time and O(n) space.

## Look up each piece by its first number

Every number is distinct. So the first number of a piece tells you where that piece can go: it must sit where that number sits in `arr`. Map each piece's first number to the piece, then walk `arr` from the start.

At each position, look up the piece that begins with the number there. If none exists, the answer is false. Otherwise check that the piece's numbers match `arr` from that position, then jump past the piece. If every number of `arr` is covered, the answer is true.

The walk never has to back up, because each position has at most one candidate piece.

On the third example, `arr = [8, 9, 10, 11]` with pieces `[10, 11]`, `[8]` and `[9]`. The map is `8 → [8]`, `9 → [9]`, `10 → [10, 11]`:

| Position | Number in arr | Piece found | Matches? | Next position |
|---|---|---|---|---|
| 0 | 8 | [8] | yes | 1 |
| 1 | 9 | [9] | yes | 2 |
| 2 | 10 | [10, 11] | yes, with 11 at position 3 | 4 |

Position 4 is past the end, so the answer is true. The map takes O(k) time to build, and the walk touches each number of `arr` once, so the total is O(n) time and O(n) space.
