You are given a list of integers, `arr`. Remove one block of neighbouring values so that the values left, in their original order, never go down. Equal neighbours are fine.

<figure data-figure="question"></figure>

The block can be empty: if `arr` is already in order, the answer is 0. Once the block is out, the values on either side of it become neighbours.

Return the length of the shortest block that works.

## Constraints

- `1 <= arr.length <= 10^5`
- `0 <= arr[i] <= 10^9`
