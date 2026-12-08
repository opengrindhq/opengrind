## Insert each number in order

Build the output one number at a time. For each number, find where it belongs by moving left past every earlier number whose new value is larger. Stop at the first one that is not larger, so equal values stay in their input order. This is correct, but each new number may be compared with every number before it. With 30,000 numbers that is hundreds of millions of comparisons, each one relabelling digits, so it is too slow.

## Sort by the new value

Each number has one new value. Work it out once, by relabelling each digit and reading the result as a whole number, and then sort the original numbers by it. Comparing whole numbers, not text, keeps `9` before `10`.

The sort must keep numbers with equal new values in their input order. A stable sort does that. The time is O(n log n) comparisons, each on a value of at most nine digits, so O(n log n) overall with O(n) extra space.

Walk through `[12, 45, 3, 10]` with `mapping = [1, 0, 3, 2, 5, 4, 7, 6, 9, 8]`, which swaps each pair of digits 0 and 1, 2 and 3, and so on.

| Number | Digits relabelled | New value |
|---|---|---|
| 12 | 0, 3 | 3 |
| 45 | 5, 4 | 54 |
| 3 | 2 | 2 |
| 10 | 0, 1 | 1 |

Sorted by new value, the output is 10 (value 1), 3 (value 2), 12 (value 3), 45 (value 54).
