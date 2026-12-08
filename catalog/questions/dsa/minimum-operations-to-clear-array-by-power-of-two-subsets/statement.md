You are given an array of integers, `nums`.

In one operation, pick any non-empty group of the remaining elements. Square each chosen number and add the squares together. If that sum is a power of 2 (1, 2, 4, 8, and so on), the group is removed from the array. Otherwise that group can't be used.

Return the fewest operations needed to remove every element. If the array can't be cleared, return -1.

## Constraints

- `1 <= nums.length <= 12`
- `-1000 <= nums[i] <= 1000`
