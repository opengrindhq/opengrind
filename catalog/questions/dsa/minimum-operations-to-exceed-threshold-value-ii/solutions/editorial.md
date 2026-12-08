## Re-sort after every operation

Keep the numbers in a sorted list. Each operation takes the first two (the two smallest), removes them, appends `2 * x + y`, and sorts the list again. Stop when the first number reaches `k`.

This is correct, because each step always uses the two smallest numbers. But every operation sorts the whole list again. There can be close to `n` operations, each costing `n log n` work, so it is far too slow at the top of the limits.

## Keep the numbers in a min-heap

A min-heap always gives back its smallest number in logarithmic time. Put every number in one. Then, while the smallest is below `k`:

1. Pop the smallest, `x`.
2. Pop the next smallest, `y`.
3. Push `2 * x + y` back.
4. Count one operation.

Each operation does two pops and one push, each costing O(log n). There are at most `n - 1` operations, so the total is O(n log n) time and O(n) space.

On the first example, `nums = [3, 5, 4]`, `k = 9`:

| Operation | Popped | Pushed | Heap afterwards | Smallest |
|---|---|---|---|---|
| start | | | 3, 4, 5 | 3 |
| 1 | 3, 4 | 2 × 3 + 4 = 10 | 5, 10 | 5 |
| 2 | 5, 10 | 2 × 5 + 10 = 20 | 20 | 20 |

The smallest is now 20, which is at least 9, so the answer is 2.

Values can grow past a billion, so use 64-bit integers for `2 * x + y` in languages that have 32-bit ints.
