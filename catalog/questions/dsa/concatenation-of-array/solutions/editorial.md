## Copy the list twice

The answer has `2n` values, and each one comes straight from `nums`. Position `i` in the first block holds `nums[i]`. Position `i + n` in the second block holds the same `nums[i]`. One loop over `i` fills both places.

This is O(n) time and O(n) space. The output itself has `2n` values, so nothing can do less work than writing each one once.

On `nums = [8, 8, 3]`, with `n = 3`:

| i | nums[i] | ans[i] | ans[i + 3] |
|---|---|---|---|
| 0 | 8 | 8 | 8 |
| 1 | 8 | 8 | 8 |
| 2 | 3 | 3 | 3 |

The answer is `[8, 8, 3, 8, 8, 3]`. The second block keeps the original order, and repeated values stay repeated.

## Why not reverse or collapse?

Reversing the second block changes the order the statement asks for. Collapsing repeated values drops copies that the answer must keep: a value that appears twice in `nums` appears twice in each block.
