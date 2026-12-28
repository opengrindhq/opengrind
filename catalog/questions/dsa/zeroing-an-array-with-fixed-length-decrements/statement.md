You have an array of integers `nums`, none of them negative, and a positive integer `k`. A move picks `k` elements that sit side by side and lowers each of them by 1. You can make as many moves as you like, and the same element can be lowered by many moves.

Return `true` if some set of moves brings every element to exactly 0. Otherwise return `false`. If every element is already 0, no moves are needed and the answer is `true`.

A move always lowers exactly `k` elements, so it can't run past either end of the array.

<figure data-figure="question"></figure>

## Constraints

- `1 <= k <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^6`
