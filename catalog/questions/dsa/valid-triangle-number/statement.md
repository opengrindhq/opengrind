You are given a list of lengths, `nums`. Values may repeat, and a length may be 0.

Pick three different positions in the list. Their lengths make a triangle when the two shorter ones add up to more than the longest. If they only match it, the shape is flat and doesn't count.

<figure data-figure="question"></figure>

Return how many choices of three positions make a triangle. Two choices are different when they use different positions, even if the lengths are the same. If no choice works, or the list has fewer than three lengths, return 0.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] <= 1000`
