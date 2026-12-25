You are given a list of integers, `nums`. Choose two indices `i` and `j` with `i < j` and `nums[i] < nums[j]`. In words, the second number comes later in the list and is larger than the first.

<figure data-figure="question"></figure>

Return the largest difference `nums[j] - nums[i]` you can get. If there is no such pair, return `-1`.

## Constraints

- `2 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^9`
- Numbers can repeat. Two equal numbers don't make a pair.
