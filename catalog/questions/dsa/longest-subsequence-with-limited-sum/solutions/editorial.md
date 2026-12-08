## Sort and linear scan per query

To make a subsequence as long as possible without exceeding a total budget, it is always optimal to pick the smallest numbers first. Each smaller number leaves the maximum possible remaining budget for subsequent choices.

Sorting `nums` in ascending order takes O(n log n). For each query, iterate through the sorted values and add them one by one until the running sum exceeds the query limit. With `m` queries, each scan inspects up to `n` elements.

Time is O(n log n + m · n). Auxiliary space is O(1) beyond sorting.

## Sort and binary search prefix sums

When handling multiple queries, running a linear scan for each is redundant. Once `nums` is sorted, compute running prefix sums. Because every number is positive, the prefix sums are strictly increasing.

For each query `q`, binary search to find the number of prefix sums that are at most `q`. In Python, `bisect_right` directly gives the count of valid elements.

Consider `nums = [6, 2, 4, 1]` and `queries = [7, 2, 15]`.

1. Sort `nums` to obtain `[1, 2, 4, 6]`.
2. Compute cumulative prefix sums: `[1, 3, 7, 13]`.
3. For `q = 7`: `bisect_right` of `7` in `[1, 3, 7, 13]` returns 3, because three prefix sums (1, 3 and 7) are at most 7 (`1 + 2 + 4 = 7`).
4. For `q = 2`: `1 <= 2 < 3`, so the count is 1.
5. For `q = 15`: `15 >= 13`, so all 4 elements fit.

Result: `[3, 1, 4]`.

Sorting takes O(n log n). Building prefix sums takes O(n). Each query takes O(log n) via binary search. Total time is O((n + m) log n), and space is O(n) to store the prefix sums.
