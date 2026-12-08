You have an array `nums` and a number `target`. Choose as many subarrays as you can, where each chosen subarray sums to exactly `target`. Two subarrays overlap if they share at least one position. Chosen subarrays may sit right next to each other, as long as they do not overlap.

A subarray is a non-empty run of consecutive elements of `nums`.

Return the largest number of chosen subarrays that can be picked this way.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
- `0 <= target <= 10^6`
