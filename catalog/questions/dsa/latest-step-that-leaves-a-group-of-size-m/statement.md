A row has `n` empty cells, numbered from 1 to `n` from left to right. `arr` is a permutation of the numbers 1 to `n`. Steps are counted from 1: at step 1 the cell numbered `arr[0]` becomes filled, at step 2 the cell numbered `arr[1]`, and so on.

A group is a run of filled cells that cannot grow: no filled cell sits directly before or after it. A lone filled cell with empty cells on both sides is a group of size 1.

Given `m`, return the latest step after which the row has a group of exactly `m` filled cells. If no step leaves such a group, return -1.

## Constraints

- `n == arr.length`
- `1 <= m <= n <= 10^5`
- `1 <= arr[i] <= n`
- Every value in `arr` is different.
