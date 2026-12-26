You get a list `nums` of non-negative integers and an integer `k`.

A run is one or more neighbouring values of `nums`. Call a run good when the bitwise OR of its values is at least `k`. Return the length of the shortest good run. If no run is good, return `-1`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 2 * 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= k <= 10^9`
