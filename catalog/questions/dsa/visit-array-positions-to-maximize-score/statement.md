You are given a list of positive integers `nums` and a positive integer `x`. You start at position 0 and score `nums[0]` points.

From position `i` you may jump to any later position `j`, so `j > i`. You can skip as many positions as you like. Landing on `j` adds `nums[j]` to your score.

If one of `nums[i]` and `nums[j]` is even and the other is odd, that jump also costs you `x` points.

<figure data-figure="question"></figure>

You may stop at any position. Return the largest score you can finish with.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i], x <= 10^6`
- Values can repeat.
