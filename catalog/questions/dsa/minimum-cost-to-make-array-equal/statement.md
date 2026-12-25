You get two lists of the same length. Position `i` holds the value `nums[i]` and has the price `cost[i]`.

One step adds 1 to one value or takes 1 away from it. A step at position `i` costs `cost[i]`. You may take any number of steps, at any positions.

<figure data-figure="question"></figure>

Return the least total cost that makes all the values the same. If they already are, return 0.

## Constraints

- `1 <= nums.length == cost.length <= 10^5`
- `1 <= nums[i], cost[i] <= 10^6`
- The answer is an integer below `2^53`. It can be too large for a 32-bit integer.
