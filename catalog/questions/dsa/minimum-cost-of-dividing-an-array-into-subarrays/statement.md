You get two arrays, `nums` and `cost`, of equal length, and a number `k`. Cut `nums` into consecutive, non-empty pieces, and number the pieces 1, 2, 3, ... from left to right.

Let the piece with number `p` cover positions `l` through `r`. Its price is the running total of `nums` up to position `r`, counted from the very start of the array, plus `k` times `p`. That price is multiplied by the sum of `cost` over positions `l` through `r`.

Return the lowest total price over all ways of cutting the array.

## Constraints

- `1 <= nums.length <= 1000`
- `cost.length == nums.length`
- `1 <= nums[i], cost[i] <= 1000`
- `1 <= k <= 1000`
