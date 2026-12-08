## Try every pairing

Each value in the first list must face a different value in the second list, so a pairing is a rearrangement of the second list. Trying every rearrangement and keeping the cheapest is correct. With `n` values there are `n!` of them, so this only works for tiny inputs: `O(n! * n)` time, `O(n)` space.

## Sort both lists and pair in order

Take the first list in increasing order and the second list too. Pair the smallest with the smallest, the second with the second, and so on. The total is the sum of those position-by-position gaps.

Why is this safe? Take any two pairs where the smaller first-list value faces the bigger second-list value. Swapping their partners never raises the total: the two new gaps are no larger than the two old ones. So a best pairing never crosses, and the in-order pairing is best.

On the first example, `first = [7, 2, 9]` and `second = [4, 8, 1]` both sort first:

| Position | First list | Second list | Cost |
|---|---|---|---|
| 0 | 2 | 1 | 1 |
| 1 | 7 | 4 | 3 |
| 2 | 9 | 8 | 1 |

The total is 5. Sorting costs `O(n log n)` time, and the sum is one more pass, so the whole method is `O(n log n)` time and `O(n)` space for the sorted copies.
