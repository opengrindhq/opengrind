## Sort a copy and compare the top two

Sort a copy of the list. The largest value is last and the second largest is just before it. If the largest is less than twice the second largest, no number can be the answer, so return -1. Otherwise find the largest value's position in the original list and return it. Sorting takes O(n log n) time and O(n) space for the copy. Correct, but more work than the question needs.

## Track the two largest values in one pass

Only two values decide the answer: the largest, and the biggest of all the others. Every other number is at most that second value, so it can never be the one that makes the largest fail. Read the list once and keep the largest with its position, and the second largest. At the end, compare the two.

Take the first example, `8, 2, 0, 3`:

| Value read | Largest (position) | Second largest |
|---|---|---|
| 8 | 8 (0) | none yet |
| 2 | 8 (0) | 2 |
| 0 | 8 (0) | 2 |
| 3 | 8 (0) | 3 |

The largest is 8 and the second largest is 3. Since 8 is at least 2 × 3 = 6, the answer is position 0.

Time is O(n) and space is O(1).
