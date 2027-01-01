You get a list of positive integers, `nums`. Take two positions `i` and `j`, with `i` before `j`. Look at the first digit of `nums[i]` and the last digit of `nums[j]`. The pair counts when those two digits share no factor other than 1.

The digit 1 shares no factor other than 1 with any digit, so it works with every digit, itself included. No number ends in 0. The same value can appear more than once, and each pair of positions is its own pair.

Return how many pairs count.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i] <= 9999`
- `nums[i] % 10 != 0`
