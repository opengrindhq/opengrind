## Try every shift

For each shift `k` from 0 to `n - 1`, build the list moved `k` places and check whether it is sorted. If any shift is sorted, the answer is `true`. If none is, it is `false`.

This is correct, and it is O(n^2) time and O(n) space. At up to 100 values that is about 10,000 steps, so it is fast enough. It does more work than needed.

## Count the drops around the circle

Think of the array as a circle. Compare each value with the next one, and compare the last value with the first. Count the places where the value is larger than the one after it. Equal neighbours are not drops.

Around the circle, a sorted list drops once, where the last value wraps back to the first (or never, if all values are equal). A shifted sorted list is two sorted runs joined end to end, so it also drops once, at the join. If the count is at most one, the list is a shifted sorted list. If it is two or more, no shift can make it sorted.

On `nums = [7, 9, 1, 2]`:

| Pair | Compare | Drop? |
|---|---|---|
| 7, 9 | 7 is not larger | no |
| 9, 1 | 9 is larger | yes |
| 1, 2 | 1 is not larger | no |
| 2, 7 (wrap) | 2 is not larger | no |

There is one drop, so the answer is `true`.

This is O(n) time and O(1) space.
