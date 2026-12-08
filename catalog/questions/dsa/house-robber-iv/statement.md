Houses stand in a row, numbered from 0. House `i` holds `nums[i]` dollars.

A robber wants to take money, but never from two houses that stand next to each other. Robbing house `i` means taking all `nums[i]` dollars from it. The robber's capability is the largest amount taken from any single house.

The robber must take from at least `k` houses. Among all the ways to do that, return the smallest capability.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= (nums.length + 1) / 2`
