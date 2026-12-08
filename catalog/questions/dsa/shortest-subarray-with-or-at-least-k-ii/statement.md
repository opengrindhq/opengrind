You get a list `nums` of non-negative integers and a number `k`.

Call a run of neighbouring entries good when the bitwise OR of its entries is at least `k`. A single entry counts as a run. Find the length of the shortest good run. If no run is good, return `-1`.

## Constraints

- `1 <= nums.length <= 2 * 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= k <= 10^9`
