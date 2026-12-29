You have a list `nums` of whole numbers and a whole number `x`. Values can repeat.

Two positions `i` and `j` form a pair when they are at least `x` apart, that is `abs(i - j) >= x`. A position never pairs with itself, even when `x` is `0`.

Return the smallest value of `abs(nums[i] - nums[j])` over all pairs. There is always at least one pair, because `x` is less than the length of the list.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `0 <= x < nums.length`
