You get two lists of the same length. `nums` holds the values, and `cost` holds a price for each position: position `i` has value `nums[i]` and price `cost[i]`.

In one step you may add 1 to the value at any position, or take 1 away from it. Each step on position `i` costs `cost[i]`. You may take as many steps as you like, on any positions.

Return the least total cost that makes every value in `nums` the same.

## Constraints

- `1 <= nums.length == cost.length <= 10^5`
- `1 <= nums[i], cost[i] <= 10^6`
- The answer stays below `2^53`, so it is exact even as a JavaScript number.
