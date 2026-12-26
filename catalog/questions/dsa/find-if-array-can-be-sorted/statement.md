You are given an array of positive integers `nums`. The set bits of a number are the 1 digits in its binary form.

You may swap two neighbouring numbers, but only when both have the same count of set bits. You may do this as many times as you like, or not at all.

Return `true` if swaps like these can put the array in ascending order, and `false` otherwise. Values may repeat, and equal values side by side count as ascending.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 2^8`
