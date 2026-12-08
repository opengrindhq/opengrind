You get a list `nums` of non-negative whole numbers. For each number, find its second larger number to its right.

Position `j` holds the second larger number for position `i` when `j > i`, `nums[j] > nums[i]`, and exactly one value between positions `i` and `j` is larger than `nums[i]`. Equal values are not larger.

Return a list `answer` where `answer[i]` is the second larger number for `nums[i]`, or `-1` if no such position exists.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
