Balloons hang in a row, numbered from 0 to n - 1. Balloon i is painted with the number `nums[i]`. You burst every balloon, one at a time, in whatever order you choose.

When you burst a balloon, you collect `left * burst * right` coins. Here `burst` is its own number, and `left` and `right` are the numbers on the balloons that are still next to it at that moment. If there is no balloon on one side, that side counts as 1. When a balloon bursts, the row closes up, so the balloons on either side of it become neighbours.

Return the most coins you can collect by bursting all the balloons.

## Constraints

- `n == nums.length`
- `1 <= n <= 300`
- `0 <= nums[i] <= 100`
