You are given `order`, which holds each number from 1 to n once, and a block length `window`.

Choose one block of exactly `window` neighbouring positions. Sort the numbers in that block into ascending order, and leave every other number where it is. You must choose one block, and only one. If its numbers are already in ascending order, the array doesn't change.

<figure data-figure="question"></figure>

Return the lexicographically largest array you can make this way. Two arrays are compared at the first position where they differ: the one with the larger number there is larger.

## Constraints

- `1 <= order.length <= 2000`
- `order` holds each number from `1` to `order.length` exactly once
- `1 <= window <= order.length`
