You get an array `nums` with `3 * n` integers, for some whole number `n`. You must remove exactly `n` elements. The remaining `2 * n` elements keep their order, and they split into two halves: the first `n` of them form the left half and the last `n` form the right half.

Let the left sum be the total of the left half, and the right sum be the total of the right half. Return the smallest possible value of left sum minus right sum, over every choice of the `n` elements to remove.

## Constraints

- `nums.length == 3 * n`
- `1 <= n <= 10^5`
- `1 <= nums[i] <= 10^5`
