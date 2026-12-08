You are given `nums`, an array that holds only 0s and 1s, and an integer `goal`.

Count the stretches of consecutive elements, called subarrays, whose elements add up to `goal`. Two stretches are different when they start or end at different positions, even if their contents match.

Return the number of such stretches. A stretch must not be empty.

## Constraints

- `1 <= nums.length <= 3 * 10^4`
- `nums[i]` is either `0` or `1`.
- `0 <= goal <= nums.length`
