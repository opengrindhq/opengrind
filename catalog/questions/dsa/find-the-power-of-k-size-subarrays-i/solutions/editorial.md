## Check each block

Take each block of `k` values in turn. Look at every neighbouring pair inside it. If every pair steps up by exactly one, the block scores its last value. If any pair does not, it scores `-1`.

This is correct, because it checks the rule directly for every block. It costs about `k` comparisons per block, and there are `n - k + 1` blocks, so the total is O(n * k) time. The limits are small here, at 500 values, so this is fast enough. Real code can use this approach when it is the clearest one.

## Count steps up as you go

Each block overlaps the one before it, so checking them one by one repeats most of the work. A better idea is to remember a single fact as you walk along the list.

Keep `run`, the number of values in a row that end at the current value and each step up by exactly one. If the current value is exactly one more than the value before it, add 1 to `run`. Otherwise restart `run` at 1, since this value starts a new stretch.

A block of size `k` ending at position `i` is good exactly when `run` at `i` is at least `k`. Its score is then `nums[i]`, and otherwise it is `-1`.

On the first example, `nums = [8, 9, 10, 4, 5, 9]` with `k = 3`:

| Position | Value | Run | Block ending here | Score |
|---|---|---|---|---|
| 0 | 8 | 1 | not full yet | |
| 1 | 9 | 2 | not full yet | |
| 2 | 10 | 3 | 8, 9, 10 | 10 |
| 3 | 4 | 1 | 9, 10, 4 | -1 |
| 4 | 5 | 2 | 10, 4, 5 | -1 |
| 5 | 9 | 1 | 4, 5, 9 | -1 |

The answers are 10, -1, -1, -1.

The scan reads each value once and keeps one counter, so the work is O(n) time with O(1) extra space beyond the output.
