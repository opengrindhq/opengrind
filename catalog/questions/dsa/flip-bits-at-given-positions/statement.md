You are given an integer `num` and a list `positions`. Each entry of the list is the position of a bit of `num`. Position 1 is the lowest bit, worth 1. Position 2 is worth 2, position 3 is worth 4, and so on, doubling up to position 31.

Go through the list in order. For each position, flip the bit there: a 0 becomes 1, and a 1 becomes 0. A position can appear more than once, and each appearance flips its bit again.

<figure data-figure="question"></figure>

Return the number you end up with.

## Constraints

- `1 <= num <= 10^9`
- `1 <= positions.length <= 10^5`
- `1 <= positions[i] <= 31`
