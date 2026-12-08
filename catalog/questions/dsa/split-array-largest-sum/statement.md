Given an array of integers `nums` and an integer `k`, cut `nums` into exactly `k` parts. Each part is a non-empty run of numbers that sit next to each other in the array, and every number belongs to exactly one part.

The score of a cut is the largest sum among its parts. Return the smallest score you can reach by choosing where to cut.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] <= 10^6`
- `1 <= k <= min(50, nums.length)`
