You are given an array of integers `nums`. Rearrange its elements into any order you like.

For each position in the new order, count the distinct values in the prefix that ends there. The first position's count is 1. Add up these counts over every position.

Return the smallest total you can reach.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
