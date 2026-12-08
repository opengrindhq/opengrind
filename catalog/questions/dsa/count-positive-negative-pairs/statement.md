You are given a list of nonzero integers. Count the pairs of positions `i` and `j`, with `i` different from `j`, where `arr[i]` is the negative of `arr[j]`.

Each pair is counted once, so the pair at positions 0 and 2 is the same as the pair at positions 2 and 0. Repeated values count separately: every copy of a value pairs with every copy of its negative.

Return the number of such pairs. The answer can be large, so it may not fit in a 32-bit integer.

## Constraints

- `1 <= arr.length <= 10^5`
- `-10^9 <= arr[i] <= 10^9`
- `arr[i] != 0`
