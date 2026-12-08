## Search the array for each number

Every number from 1 to `n` is a candidate. For each one, scan the whole array for it. If the scan finds nothing, the number is missing. This is correct, but each candidate costs up to `n` steps, so the total is O(n²) time and O(1) space. With 100,000 numbers that is billions of steps.

## Record the values that appear

Walk the array once and mark each value in a table of `n + 1` slots. Then walk the numbers from 1 to `n` and keep each one whose slot is still unmarked. Each value is written once, and each candidate is read once: O(n) time and O(n) space.

On the first example, `nums = [5, 1, 5, 2, 2]` and `n = 5`:

| Value read | Table after it (slots 1 to 5) |
|---|---|
| 5 | . . . . X |
| 1 | X . . . X |
| 5 | X . . . X |
| 2 | X X . . X |
| 2 | X X . . X |

The unmarked slots are 3 and 4, so the answer is `[3, 4]`.
