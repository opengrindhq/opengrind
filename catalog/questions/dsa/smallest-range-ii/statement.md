Each wall in a row has a height. You must move every wall exactly once: up by `k`, or down by `k`.

After the moves, look at the lowest wall and the highest wall. The spread is the highest height minus the lowest height.

Choose the direction for each wall so that the spread is as small as possible. Return that smallest spread.

## Constraints

- `1 <= nums.length <= 10^4`
- `0 <= nums[i] <= 10^4`
- `0 <= k <= 10^4`
