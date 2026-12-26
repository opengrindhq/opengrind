Given an array `nums` of integers and an integer `target`, count the pairs of positions `(i, j)` with `i < j` where the values `nums[i]` and `nums[j]` add up to `target`.

Pairs are counted by position, and each pair of positions is counted once. Two equal values at different positions can pair with each other, but a position never pairs with itself.

Return the number of pairs, or 0 if there are none. The answer can be larger than a 32-bit integer can hold.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
- `-10^4 <= target <= 10^4`
