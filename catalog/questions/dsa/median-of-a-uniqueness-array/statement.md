Take every subarray of `nums`: a run of neighbouring elements, including single elements. For each subarray, count how many different values it contains. Collect all of those counts into one list and sort the list from smallest to largest.

Return the median of that sorted list. The median is the middle entry. If the list has two middle entries, return the smaller of the two.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
