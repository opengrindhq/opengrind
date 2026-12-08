## Min-heap over a window of k + 1

Keep a pool of the next `k + 1` values that have not been output yet. Each step outputs the smallest value in the pool, then reads the next value from the array into the pool. When the array runs out, output what is left in the pool, smallest first.

Why it works: every value sits at most `k` places from its sorted spot. So the smallest value not yet output must be among the first `k + 1` unread positions. The pool always contains that value, and the smallest value in the pool is the correct next output.

Time is `O(n log k)`, since each value enters and leaves a pool of at most `k + 1` values, and each of those operations costs a log of the pool size. Space is `O(k)` for the pool.

Walkthrough of Example 1, with `arr = [12, 10, 11, 15, 13, 14]` and `k = 2`. The pool starts with the first three values, 12, 10 and 11.

| Step | Read in | Output | Pool after the step |
|---|---|---|---|
| 1 | 15 | 10 | 11, 12, 15 |
| 2 | 13 | 11 | 12, 13, 15 |
| 3 | 14 | 12 | 13, 14, 15 |
| 4 | nothing left | 13, 14, 15 | empty |

The output is 10, 11, 12, 13, 14, 15, which is the sorted order.
