Given an array of integers `nums`, look at every non-empty subarray: a run of consecutive elements.

For a subarray, add its first element to its last element, then subtract the sum of the elements between them. A subarray with one element is a special case: its value is just that element, not twice it. A subarray with two elements has no middle, so its value is the sum of the two.

Return the largest value over all non-empty subarrays.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
