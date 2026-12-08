A dynamic array must hold `nums[t]` elements at each time `t`, for `t` from `0` to `n - 1`. At every time, its size must be at least `nums[t]`. The waste at time `t` is its size minus `nums[t]`, and summing that waste over every time gives the total wasted space.

The size changes only through a resize. You may resize at most `k` times, and each resize sets the size to any value you like. The starting size is free and does not count as a resize.

Return the least total wasted space you can reach.

## Constraints

- `1 <= nums.length <= 200`
- `1 <= nums[i] <= 10^6`
- `0 <= k <= nums.length - 1`
