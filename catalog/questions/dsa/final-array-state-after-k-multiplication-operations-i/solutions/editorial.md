## Scan for the minimum in each step

For each of the `k` operations, perform a linear scan across the array to find the minimum value. Keep track of the best value and its index, updating only when a strictly smaller value is seen so ties naturally favour the smallest index. Multiply that element by `multiplier` in place.

Each scan inspects `n` elements, so `k` operations require O(k · n) time. Extra space is O(1) beyond the output array. Because `k <= 10` and `n <= 100`, this takes at most 1,000 operations, which easily runs in time.

## Maintain a min-heap of values and indices

When `k` or `n` is large, repeated linear scans become wasteful. We can store each element as a pair `(value, index)` in a min-heap (priority queue). Standard tuple comparisons compare `value` first, and break ties using `index` in ascending order, matching the problem rule.

In each of the `k` steps:
1. Extract the minimum pair `(value, index)` from the heap.
2. Push `(value * multiplier, index)` back into the heap.

Walk through `nums = [3, 1, 4]`, `k = 2`, `multiplier = 3`:

| Step | Heap top | Action | Array state |
|---|---|---|---|
| Initial | `(1, 1)` | Build heap | `[3, 1, 4]` |
| 1 | `(1, 1)` | Pop `(1, 1)`, push `(3, 1)` | `[3, 3, 4]` |
| 2 | `(3, 0)` | Pop `(3, 0)`, push `(9, 0)` | `[9, 3, 4]` |

After 2 steps, populating each element back to its index yields `[9, 3, 4]`.

Building the heap takes O(n) time. Each of the `k` steps performs one pop and one push, taking O(log n) time. Thus, the total time complexity is O(n + k log n), and the auxiliary space is O(n) to store the heap elements.
