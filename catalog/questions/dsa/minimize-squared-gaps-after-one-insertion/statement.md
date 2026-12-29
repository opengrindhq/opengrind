You are given a list of integers `nums`. Its cost is the sum of the squared differences between neighbours: `(nums[i] - nums[i - 1])^2`, added up for every `i` from 1 to `nums.length - 1`.

<figure data-figure="question"></figure>

You must insert exactly one integer, of any value, at any position. It may go before the first number or after the last. The cost is then worked out on the longer list.

Return the smallest cost you can reach.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
