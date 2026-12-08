## Try every cut

Every piece is a pair, a triple of equal values, or three values rising by one. From any starting point there are at most two choices for the next piece. Trying each choice and following it to the end is correct: if any path reaches the end, the answer is `true`.

The trouble is repetition. The same starting point is reached through many different earlier cuts, and this search does not remember what it has already tried. The number of paths grows like the Fibonacci numbers, so for 100,000 elements it is far too slow in the worst case: O(2^n) time, O(n) space.

## Build up from the left

Let `can[i]` be true when the first `i` elements can be cut into good pieces. The empty prefix can be cut, so `can[0]` is true. A prefix of length `i` can be cut in two ways:

- its last two elements are equal, and the prefix of length `i - 2` can be cut;
- its last three elements form a good triple, and the prefix of length `i - 3` can be cut.

Only those two lengths matter, so each prefix is decided with a constant amount of work. Fill the table from left to right, and the answer is `can[n]`.

On `[5, 6, 7, 7, 7]`:

| Prefix length | Last piece | Decided by | `can` |
|---|---|---|---|
| 0 | (empty) | given | true |
| 1 | (too short) | no piece fits | false |
| 2 | `5, 6` | not a pair | false |
| 3 | `5, 6, 7` | rising by one, and `can[0]` is true | true |
| 4 | `6, 7, 7` | `7, 7` is a pair but `can[2]` is false; `6, 7, 7` is not a good triple | false |
| 5 | `7, 7` | a pair, and `can[3]` is true | true |

The answer is `true`. The table has `n + 1` entries and each takes constant work: O(n) time and O(n) space.
