## Sort the distinct values

Remove repeats, sort what is left, and take the value second from the top. If fewer than two distinct values remain, return -1. This is correct and easy to check. It costs `O(n log n)` time and `O(n)` space for the sorted copy. With at most 5000 values that is quick, but the scan below does the job in one pass.

## One pass, keep two values

Keep the largest value seen so far, and the best value strictly below it. For each value x:

- If there is no largest yet, or x is bigger than the largest, the old largest (if any) becomes the second, and x becomes the largest.
- If x is smaller than the largest and bigger than the second, x becomes the second.
- Otherwise, x is a repeat of the largest or too small to matter, so skip it.

At the end, return the second if there is one, otherwise -1. The check that matters is the strict one: a repeated largest value must never update the second. This takes `O(n)` time and `O(1)` space.

On the list `7, 3, 9, 9, 4`:

| Value | Largest | Second | Note |
|---|---|---|---|
| 7 | 7 | none | first value |
| 3 | 7 | 3 | below the largest |
| 9 | 9 | 7 | bigger, so the old largest drops down |
| 9 | 9 | 7 | repeat of the largest, skipped |
| 4 | 9 | 7 | below the largest but not above the second |

The answer is 7.
