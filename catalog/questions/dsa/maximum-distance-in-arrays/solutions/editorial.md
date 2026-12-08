## Try every pair of lists

Take any two lists. The farthest pair of values between them is either one list's largest value against the other's smallest, or the other way round. So for each pair of lists, measure those two distances and keep the largest.

This is correct, because the ends of a sorted list are its extremes. But with 100,000 one-value lists there are about five billion pairs, so the time is O(m^2), where m is the number of lists.

## Keep the lowest and highest values seen so far

Walk the lists in order and keep two numbers: the lowest value seen so far, and the highest. A new list can be compared against all earlier lists through those two numbers alone:

- Its largest value against the lowest value so far gives the widest gap going down.
- Its smallest value against the highest value so far gives the widest gap going up.

Take the larger of the two, keep the best distance, then update the lowest and highest values with the new list. Every pair is covered, because each pair is seen when its later list arrives.

The time is O(total values), since each list is read once, and the space is O(1).

Walk through `[[2, 8], [1, 3, 6], [0, 5]]`. Start with low 2 and high 8.

| List | Largest minus low | High minus smallest | Best | Then low, high |
|---|---|---|---|---|
| `[1, 3, 6]` | 6 minus 2 = 4 | 8 minus 1 = 7 | 7 | 1, 8 |
| `[0, 5]` | 5 minus 1 = 4 | 8 minus 0 = 8 | 8 | 0, 8 |

The answer is 8.
