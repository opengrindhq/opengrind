## Try every pair

Take every two different positions `i` and `j`, compute `(nums[i] - 1) * (nums[j] - 1)`, and keep the largest. With 500 values there are 500 × 499 ÷ 2 = 124,750 pairs, which is quick enough at the limits. O(n²) time, O(1) space.

## Sort, then take the two largest

Sort a copy in increasing order. The two largest values sit at the end. Multiply their reduced values. This is O(n log n) time, and O(n) space for the sorted copy.

It works because every value is at least 1, so every reduced value is zero or more. A larger value never gives a smaller product.

## Keep the two largest in one pass

Walk the list once. Keep `best` and `second`, the two largest values seen so far. When a value is bigger than `best`, the old `best` becomes `second`. When a value is bigger than `second` but not bigger than `best`, it replaces `second`. At the end, return `(best - 1) * (second - 1)`. O(n) time, O(1) space.

On the first example, `nums = [6, 2, 9, 4]`:

| Value | best | second |
|---|---|---|
| 6 | 6 | 0 |
| 2 | 6 | 2 |
| 9 | 9 | 6 |
| 4 | 9 | 6 |

The answer is `(9 - 1) × (6 - 1) = 8 × 5 = 40`.
