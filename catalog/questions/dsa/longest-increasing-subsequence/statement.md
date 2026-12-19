A subsequence is what remains after deleting some values from a list, keeping the rest in their original order. Deleting none is allowed.

Find the longest subsequence whose values rise strictly from left to right: each value must be smaller than the one after it. Equal values never count as rising.

Return how many values that longest subsequence holds.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 2500`
- `-10^4 <= nums[i] <= 10^4`
