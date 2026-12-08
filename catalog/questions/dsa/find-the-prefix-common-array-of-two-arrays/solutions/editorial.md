## Count the overlap of each prefix

For each position `i`, take the first `i + 1` values of `a` and of `b`, find the values they share, and count them. Building a set for each prefix and intersecting the two sets does this directly.

It is correct, and at 50 numbers it is fast enough. Each prefix is rebuilt from scratch at a cost of O(n), so over n positions the work is O(n²) time, with O(n) space. Use it to check your answers, and say so in the interview.

## Running count of shared values

Keep a flag for every value in each list: has list `a` shown it yet, has list `b` shown it yet. Keep a running count of shared values.

At each position, a pair of new values `x` (from `a`) and `y` (from `b`) arrives. A value becomes shared at the later of its two positions. So:

- If `x` equals `y`, that one value is newly shared. Add 1.
- Otherwise, `x` is newly shared if `b` has shown it before, which is a flag check. Add 1 for that. Likewise `y` is newly shared if `a` has shown it before. Add 1 for that.

Each value is counted exactly once, at the step where it first appears in both lists. The running count after each position is that position's answer.

On the first example, `a = [2, 4, 1, 3]` and `b = [4, 1, 3, 2]`:

| Index | New pair (a, b) | Newly shared | Running count |
|---|---|---|---|
| 0 | (2, 4) | none | 0 |
| 1 | (4, 1) | 4, since b showed 4 | 1 |
| 2 | (1, 3) | 1, since b showed 1 | 2 |
| 3 | (3, 2) | 3 and 2, since b showed 3 and a showed 2 | 4 |

There are `n` steps with constant work each, so this is O(n) time and O(n) space for the flags.
