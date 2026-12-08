Given an array `nums` of integers and an integer `target`, find a run of consecutive values in `nums` that is not empty and whose values add up to `target`.

Return the positions of that run as `[start, end]`, counting from 0, where both positions are included. If several runs work, any one of them is accepted. If no run works, return `[-1, -1]`.

Values can be negative, so a run that overshoots the target can still be followed by a run that hits it.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `-10^14 <= target <= 10^14`
