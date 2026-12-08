You are given a string `num` of digits. Positions are numbered from `0`, so the first digit is at an even index.

A digit string counts as balanced if the digits in even positions add up to the same total as the digits in odd positions.

Return how many distinct rearrangements of `num` are balanced. Two rearrangements count as different when they differ at some index, so repeated digits do not create new ones. The total may be huge, so report it modulo `10^9 + 7`.

## Constraints

- `2 <= num.length <= 80`
- `num` contains only the digits `0` to `9`
