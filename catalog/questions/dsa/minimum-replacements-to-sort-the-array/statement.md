You get an array of positive integers, `nums`. In one operation you pick any element and replace it with two positive integers that add up to it. The two new numbers take its place, so the array becomes one element longer. You may pick a new number again later.

<figure data-figure="question"></figure>

Return the fewest operations that make the array non-decreasing, so that no number is smaller than the one before it. If it already is, return 0. The answer can be larger than a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
