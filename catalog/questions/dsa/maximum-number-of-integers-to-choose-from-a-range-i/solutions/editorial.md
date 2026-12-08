## Check the banned list each time

Walk the numbers from 1 to `n` in order. Skip any number that appears in `banned`. Take each other number if it still fits under `max_sum`, and stop when one does not. Checking membership with a plain list is also correct. Each check scans all of `banned`, though, so the worst case is about 100 million comparisons at these limits. A set does the same job in constant time per check.

## Walk up and skip banned numbers

Put the banned numbers in a set, so each membership check takes constant time. The walk itself is the same: take numbers from smallest to largest, skipping banned ones.

The walk takes the smallest numbers first, which is the right order. For a fixed count, the smallest numbers give the smallest total, so no other choice fits more numbers. And once one number does not fit, every larger number is bigger still, so the walk can stop there.

On example 1, `banned = [2, 5]`, `n = 6`, `max_sum = 9`:

| Number | Banned? | Total if taken | Fits? | Count |
|---|---|---|---|---|
| 1 | no | 1 | yes | 1 |
| 2 | yes | skipped | | 1 |
| 3 | no | 4 | yes | 2 |
| 4 | no | 8 | yes | 3 |
| 5 | yes | skipped | | 3 |
| 6 | no | 14 | no, stop | 3 |

The answer is 3. The walk checks each number once, and each set lookup is constant time: O(n + m) time and O(m) space, where `m` is the length of `banned`.
