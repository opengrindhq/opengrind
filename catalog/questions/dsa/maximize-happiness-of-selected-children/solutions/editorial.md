## Simulate every turn

Play the game as it is described. On each turn, look at the children still available, pick the happiest one, and add its current happiness to the total. Then lower every child still available by one, never below zero. Repeat `k` times.

This is correct. Each turn scans the children who are left, so the time is O(k × n), and the space is O(n).

## Sort, then pay one point per turn

Look at the picks as turns. The child picked on turn `t` (counting from 0) has already lost one point for each of the `t` turns before it. So its worth is `happiness - t`, or 0 if that is negative.

Which child goes on which turn? Take two children with values `a > b`, and suppose the smaller one is picked first. Swapping them gives the larger value one fewer turn of waiting, and the smaller value one more turn. The total can only go up, so the largest values should go first. Sort the values from largest to smallest, and add `max(value - t, 0)` for the first `k` turns.

Walk through example 1, with `happiness = [4, 7, 2, 9, 5]` and `k = 3`. Sorted from largest, the values are 9, 7, 5, 4, 2.

| Turn | Child value | Points lost so far | Worth |
|---|---|---|---|
| 0 | 9 | 0 | 9 |
| 1 | 7 | 1 | 6 |
| 2 | 5 | 2 | 3 |

The total is 9 + 6 + 3 = 18.

The sort costs O(n log n) time and O(n) space for the sorted copy. The loop over the picks adds O(k) more work.
