## Try every jump

To reach index `j`, look at each index from `j - k` up to `j - 1`. Add the jump cost from there to the cheapest route to that index, and keep the smallest total. Fill in the costs from left to right; the last one is the answer. Each index scans up to `k` earlier ones, so this is O(n * k) time and O(n) space. That is fine for a small `k`, but with `n` and `k` both near 100,000 it does billions of steps.

## Split the window by height

For an earlier index `i`, the jump to `j` costs `arr[j] - arr[i]` when `arr[i]` is at most `arr[j]`, and `arr[i] - arr[j]` when it is taller. So each candidate splits into two cases:

- shorter or equal: `dp[i] - arr[i] + arr[j]`
- taller: `dp[i] + arr[i] - arr[j]`

Sort the indices by height once. The shorter-or-equal ones form a prefix of that order, and the taller ones form a suffix. Keep two segment trees over that order: one holds `dp[i] - arr[i]`, the other `dp[i] + arr[i]`. An index is stored while it is inside the window and cleared when it falls out. Each index then needs one prefix query and one suffix query, each O(log n). Total: O(n log n) time, O(n) space.

## Walkthrough

On `arr = [4, 9, 1, 7, 2]` with `k = 2`, the cheapest cost to reach each index is:

| Index | Height | Cheapest cost | Came from |
|---|---|---|---|
| 0 | 4 | 0 | start |
| 1 | 9 | 5 | index 0 |
| 2 | 1 | 3 | index 0 |
| 3 | 7 | 7 | index 1 (5 + 2) |
| 4 | 2 | 4 | index 2 (3 + 1) |

Index 2 is cheaper reached straight from index 0 (cost 3) than through index 1 (cost 13). The answer is 4, from the route 0, 2, 4.
