You get a list `nums` of whole numbers and a whole number `k`. A subarray is a non-empty run of neighbouring values taken from `nums` in order. Count the subarrays whose product, the values multiplied together, is strictly less than `k`.

Subarrays are counted by position, so two runs with the same values in different places count as two.

Return the count.

## Constraints

- `1 <= nums.length <= 3 * 10^4`
- `1 <= nums[i] <= 1000`
- `0 <= k <= 10^6`
