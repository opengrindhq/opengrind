You get a list of integers sorted from smallest to largest, with no value repeated, and one number to look for.

Return the index of that number in the list. If it is not in the list, return `-1`.

The answer must take O(log n) time, so a solution cannot check every position in the worst case.

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^4 < nums[i], target < 10^4`
- Every value in `nums` is different.
- `nums` is sorted in ascending order.
