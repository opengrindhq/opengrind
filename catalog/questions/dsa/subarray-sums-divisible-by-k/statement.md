You get a list of integers `nums` and an integer `k`. A subarray is one or more numbers that sit next to each other in the list. Count the subarrays whose sum is a multiple of `k`, and return that count.

Zero is a multiple of every `k`, and so are negative multiples such as `-k`. Subarrays at different positions count separately, even when they hold the same numbers. If no subarray qualifies, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 3 * 10^4`
- `-10^4 <= nums[i] <= 10^4`
- `2 <= k <= 10^4`
