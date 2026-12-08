## Check every triple

Try every three positions `i < j < k` and test whether `nums[i] < nums[k] < nums[j]`. A pattern is just a triple that passes this test, so checking them all is correct. It takes O(n³) time for n values and O(1) extra space, which is far too slow at 200,000 values.

## Fix the high value

Every pattern has a high value at `j`. For a fixed `j`, the best low value is the smallest value to its left, because a smaller low value is easier to sit below the middle value. Keep that smallest value as you move along, and scan the values after `j` for one strictly between it and `nums[j]`. This takes O(n²) time and O(1) extra space. It is still too slow at this size.

## Scan from the right with a stack

Walk from right to left and keep a stack of values. When a value arrives, pop every smaller value on the stack. Each popped value sits to the right of the bigger value that popped it, so it can be the middle value of a pattern. Keep `best_two`, the largest popped value so far. Any value further left that is below `best_two` completes a pattern.

Here is `[5, 1, 4, 2]`, read from the right:

| Value | Action | `best_two` | Stack (top first) |
|---|---|---|---|
| 2 | nothing to pop, push | none | 2 |
| 4 | pop 2, push 4 | 2 | 4 |
| 1 | 1 is below `best_two` (2), so a pattern is found | 2 | 4 |

The values 1, 4 and 2 form the pattern. Each value is pushed and popped at most once, so this takes O(n) time and O(n) extra space.
