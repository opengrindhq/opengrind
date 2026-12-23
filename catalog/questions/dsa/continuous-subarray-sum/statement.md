You get a list of integers `nums`, each zero or more, and a positive integer `k`. A run is two or more numbers that sit next to each other in the list.

Return `true` if some run adds up to a multiple of `k`, and `false` if none does. Zero is a multiple of every `k`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= sum(nums) <= 2^31 - 1`
- `1 <= k <= 2^31 - 1`
