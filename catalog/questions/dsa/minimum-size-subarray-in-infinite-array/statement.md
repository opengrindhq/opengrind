Repeat the array `nums` forever, one copy after another. In that endless sequence, find the shortest run of neighbouring values whose sum is exactly `target`.

<figure data-figure="question"></figure>

Return the number of values in that run. Return `-1` if no run adds up to `target`.

A run can start anywhere, cross from one copy into the next, and use as many copies as it needs.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- `1 <= target <= 10^9`
