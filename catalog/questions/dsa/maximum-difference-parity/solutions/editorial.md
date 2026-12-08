## Track the smallest and largest

The largest difference between any two values is always the largest value minus the smallest value. Every value lies between the smallest and the largest, so no other pair can be further apart than that one pair.

Whether that gap is odd depends only on its last digit in binary. So after finding the two extremes, one subtraction and one remainder check give the answer.

On the first example, `arr = [4, 9, 2, 7, 5]`:

| Value seen | Smallest so far | Largest so far |
|---|---|---|
| 4 | 4 | 4 |
| 9 | 4 | 9 |
| 2 | 2 | 9 |
| 7 | 2 | 9 |
| 5 | 2 | 9 |

The gap is 9 - 2 = 7, which is odd, so the answer is ODD.

This takes a constant number of passes over the list (one pass, or one scan for each extreme): O(n) time, O(1) space.

## Measure from the first value (wrong)

Measuring every value against the first one misses gaps that start later in the list. On `[5, 20, 4, 6]` it reports 15, but the real largest gap is 16, from 4 to 20.

## Compare only neighbours (wrong)

The largest gap can join two values that are not next to each other. On `[2, 3, 10]` the neighbouring gaps are 1 and 7, but 2 and 10 are 8 apart.
