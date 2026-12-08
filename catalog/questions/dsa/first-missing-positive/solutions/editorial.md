## Check 1, 2, 3 in turn

Start at 1. While the value is in the list, try the next one. The first value that is not found is the answer. Each check scans the list, and the answer can be as large as n + 1, so there can be about n checks of n values each. Time is O(n²) and space is O(1).

## Sort, then walk through the values

Sort the list. Keep the next wanted value, starting at 1. A value equal to it moves the wanted value up by one. A value smaller than it is a repeat, a zero or a negative, so skip it. A value bigger than it is a gap, so the wanted value is missing. Time is O(n log n), plus the sort's own working space.

## Put the positives in a set

Put every positive value in a set, then try 1, 2, 3 in turn until one is missing from the set. Time is O(n) and space is O(n). It is simple, but the question asks for O(1) extra space.

## Place each value in its own place

A value from 1 to n belongs at index value - 1. Work through the list from the left. If the value at the current index is in range and its own index holds something else, swap it into its place. Otherwise move on. Values out of range, zero and negatives are left where they are.

Walk through `[2, -1, 4, 1]`, where n = 4:

| Index | Holds | Action | List after |
|---|---|---|---|
| 0 | 2 | 2 belongs at index 1, which holds -1: swap | [-1, 2, 4, 1] |
| 0 | -1 | out of range: move on | [-1, 2, 4, 1] |
| 1 | 2 | already in place: move on | [-1, 2, 4, 1] |
| 2 | 4 | 4 belongs at index 3, which holds 1: swap | [-1, 2, 1, 4] |
| 2 | 1 | 1 belongs at index 0, which holds -1: swap | [1, 2, -1, 4] |
| 2 | -1 | out of range: move on | [1, 2, -1, 4] |
| 3 | 4 | already in place: move on | [1, 2, -1, 4] |

The first index that does not hold its own number is index 2, so the answer is 3.

Each swap puts one value in its own place for good, and each index is passed once. So the work is O(n) time and O(1) extra space.
