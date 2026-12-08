## Try every subset

Go through every way of choosing some of the numbers. Add up each choice, and keep the largest sum that divides evenly by three. The empty choice counts too, giving 0. This is always correct, because every subset is a legal choice. But with `n` numbers there are `2^n` subsets, so it only works for a handful of numbers. That is O(2^n * n) time and O(n) space.

## Best sum for each remainder

The final test only asks about the remainder when the sum is divided by three. So for each remainder 0, 1 and 2, keep the largest sum that can be made with that remainder. A bigger sum with the same remainder is never worse than a smaller one, so only the largest needs keeping.

Start with `best = [0, -∞, -∞]`: an empty choice has remainder 0, and nothing else is reachable yet. For each number `x`, copy the table, then extend every reachable record by `x`. A record `best[r]` moves to remainder `(r + x) mod 3`, and the new sum is kept if it is larger.

Walk through `nums = [1, 1, 1, 2]`:

| Number | best[0] | best[1] | best[2] |
|---|---|---|---|
| start | 0 | -∞ | -∞ |
| 1 | 0 | 1 | -∞ |
| 1 | 0 | 1 | 2 |
| 1 | 3 | 1 | 2 |
| 2 | 3 | 4 | 5 |

The answer is `best[0] = 3`, which is 1 + 1 + 1.

Each number costs a constant amount of work with three records, so the time is O(n) and the space is O(1).
