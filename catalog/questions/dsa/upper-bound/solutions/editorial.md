## Scan from the left

Walk the array from the start and stop at the first value strictly greater than `x`. Return its index, or the length if there is none. This is correct and simple. For up to 100,000 values a scan is fast enough, so it is a fine first answer. O(n) time, O(1) space.

## Binary search

The array is sorted, so every value up to the answer is at most `x`, and every value from the answer on is greater than `x`. One check at a middle position tells you which half holds the answer.

Keep `low` and `high` as the range that must contain the answer, starting with the whole array, where `high` is the length. Look at the middle. If its value is greater than `x`, the answer is at or before the middle, so set `high` to the middle. Otherwise set `low` to the middle plus one. When `low` meets `high`, that is the answer. O(log n) time, O(1) space.

Walkthrough on `nums = [1, 3, 5, 7]` and `x = 5`:

| low | high | middle | value | Decision |
|---|---|---|---|---|
| 0 | 4 | 2 | 5 | 5 is not greater than 5, so low becomes 3 |
| 3 | 4 | 3 | 7 | 7 is greater than 5, so high becomes 3 |

low equals high at 3, so the answer is index 3.
