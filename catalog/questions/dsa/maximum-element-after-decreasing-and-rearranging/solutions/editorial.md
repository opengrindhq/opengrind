## Sort, then let each value climb by one

The first value of the final list has to be 1, and each value after it can be at most one more than the value before it. So walk the values from smallest to largest, and give each one the highest value the rules allow at that spot.

Start with a running top of 0. For each value in sorted order, the highest it can become is the smaller of two things: the value itself (it can only go down), and the running top plus one (the rule for its neighbour). Take that as the new running top and move on. The last running top is the answer.

Why sorting is safe: a best final list can always be arranged to rise from 1, one step at a time, so the values can be placed in rising order. The smallest original values have the lowest ceilings, so they belong at the start, and the large ones, which can be lowered freely, go after them.

Walk through the first example, `[5, 1, 9, 9]`. Sorted, it is `1, 5, 9, 9`:

| Value | Running top before | Smaller of value and top + 1 | New running top |
|---|---|---|---|
| 1 | 0 | min(1, 1) | 1 |
| 5 | 1 | min(5, 2) | 2 |
| 9 | 2 | min(9, 3) | 3 |
| 9 | 3 | min(9, 4) | 4 |

The answer is 4.

Complexity: O(n log n) time for the sort, O(n) space for the sorted copy. The climb itself is one pass.
