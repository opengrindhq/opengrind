You are given an integer `num` and a list `positions` of bit positions. Position 1 is the lowest bit of `num`, the one worth 1 in binary. Position 2 is worth 2, position 3 is worth 4, and so on up to position 31.

For each position in the list, in order, flip the bit of `num` at that position: a 0 becomes 1 and a 1 becomes 0. If a position appears more than once, each listed occurrence flips that bit again.

Return the number you end up with.

## Constraints

- `1 <= num <= 10^9`
- `1 <= positions.length <= 10^5`
- `1 <= positions[i] <= 31`
