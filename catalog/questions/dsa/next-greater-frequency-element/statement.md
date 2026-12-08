A list of integers `nums` is given. Positions start at 0.

The frequency of a value is how many times it appears anywhere in `nums`.

For each position `i`, look at the positions after it, nearest first. Find the first position `j` whose value has a frequency strictly greater than the frequency of `nums[i]`. The answer for `i` is `nums[j]`. If no position after `i` qualifies, the answer is `-1`. Equal frequency does not count.

Return the list of answers, one per position, in the same order as `nums`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
