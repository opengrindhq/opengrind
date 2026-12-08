## Scan the chains from every pair

Pick any two values as the first two of a chain. The next value must be their sum, so look for that sum further along the list. If it is there, the chain grows, and the next value is again fixed. Stop when the sum is missing, and keep the longest chain of three or more.

Every pair is tried, and each step scans forward through the list to find the next value. With 1000 values this is O(n³) or worse, which is too slow at the limits, although it is correct.

## Record the longest chain that ends in each pair

Take a pair of positions `i < j`. If a chain ends with `arr[i]` and `arr[j]`, the value before `arr[i]` must be `arr[j] - arr[i]`. Since the list has no repeats, that value has one position `k`, and it counts only if `k < i`. A chain ending in `(k, i)` then grows by one when it reaches `(i, j)`. If no such `k` exists, the pair is a chain of two.

Keep a table `length[i][j]` for every pair, and fill it with `j` moving forward, so that `length[k][i]` is ready before it is needed. A lookup in a hash table finds `k` at once. The answer is the largest entry that is at least 3, or 0.

This is O(n²) time and O(n²) space: about a million cells at the limit.

On the second example, `3, 4, 7, 11, 15`:

| Pair (value, value) | Previous value needed | Its position | Length |
|---|---|---|---|
| (4, 7) | 3 | 0 | 2 + 1 = 3 |
| (7, 11) | 4 | 1 | 3 + 1 = 4 |
| (11, 15) | 4 | 1 | 2 + 1 = 3 |

The best entry is 4, from the chain 3, 4, 7, 11.
