## Check each value against the rest

Go through the list one position at a time. For each value, scan the whole list for another copy at a different position. If none turns up, add the value to the total. With at most 100 values this is a few thousand comparisons, so it is fast enough. It is still O(n²) time and O(1) space, and it repeats the same scan for every repeat of a value.

## Count every value in one pass

Walk the list once and keep a count for each value. A value whose count is exactly one is unique. Once every count is known, add up those values.

On the first example, `nums = [4, 4, 7, 9, 9, 9, 2]`:

| Value | Count | Added to total |
|---|---|---|
| 4 | 2 | 0 |
| 7 | 1 | 7 |
| 9 | 3 | 0 |
| 2 | 1 | 2 |

The total is 9. Counting touches each value once, and reading the table touches each distinct value once: O(n) time. The table holds at most n entries, so the space is O(n).
