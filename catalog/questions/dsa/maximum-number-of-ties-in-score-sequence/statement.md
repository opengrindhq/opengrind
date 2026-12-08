You get `N` observations of the running score of two players, A and B, given as two lists: observation `i` is the pair (`a[i]`, `b[i]`). Both players start at 0 and 0, and every step adds 1 to exactly one player's score. Scores never go down, so each observation is at least as large as the one before it in both players' scores. The last observation is the final score.

Between two observations the path can take any order of steps that gets from one to the next. A tie happens at a score `k` when both players have `k` at the same moment. The start counts, so the path always has a tie at 0. Count each tied score once.

Return the largest number of ties that any valid path can have.

## Constraints

- `len(a) == len(b)` and `1 <= N <= 10^5`
- `0 <= a[i], b[i] <= 10^9`
- `a` and `b` are both non-decreasing
