A row has `n` empty cells, numbered 1 to `n` from left to right. `arr` holds each of the numbers 1 to `n` once, in some order. Step 1 fills cell `arr[0]`, step 2 fills cell `arr[1]`, and so on.

<figure data-figure="question"></figure>

A group is a run of neighbouring filled cells with no filled cell directly before or after it. A filled cell with no filled neighbour is a group of size 1.

Return the latest step after which the row has a group of exactly `m` cells. If no step leaves such a group, return -1.

## Constraints

- `n == arr.length`
- `1 <= m <= n <= 10^5`
- `1 <= arr[i] <= n`
- Every value in `arr` is different.
