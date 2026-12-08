You are given `order`, a permutation of the numbers 1 to n, and a window size `window`.

Choose one contiguous block of exactly `window` positions. Sort the numbers in that block into ascending order and leave every other number where it is. Only one block is sorted.

Return the lexicographically largest array that can be made this way. Two arrays are compared at the first position where they differ, and the array with the larger number there is larger.

## Constraints

- `1 <= order.length <= 2000`
- `order` is a permutation of the numbers `1` to `order.length`
- `1 <= window <= order.length`
