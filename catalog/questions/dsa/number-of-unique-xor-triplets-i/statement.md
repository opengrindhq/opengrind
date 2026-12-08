You have a list `nums` that holds each whole number from 1 up to `n` exactly once, in some order, where `n` is the length of the list.

Look at every way to pick three positions `i`, `j`, `k` with `i <= j <= k`. For each pick, compute the bitwise exclusive-or (XOR) of the three values at those positions. A position may be picked more than once, so the same value can be used for all three picks.

Return how many different XOR results come out.

## Constraints

- `1 <= nums.length <= 10^5`
- `nums` is a permutation of the integers from 1 to `nums.length`
