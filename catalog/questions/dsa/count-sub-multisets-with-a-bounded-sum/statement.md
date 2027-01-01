You get a list of integers `nums` and two integers `l` and `r`. No number is negative, and values may repeat.

A **sub-multiset** is a pick of some of the numbers, where order doesn't matter. It may use each value from 0 up to as many times as the value appears in `nums`. Two picks are the same when they hold each value the same number of times. The empty pick is allowed, and its sum is 0.

Count the sub-multisets whose sum is at least `l` and at most `r`. The count can be huge, so return it modulo `10^9 + 7`. If none fits, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `0 <= nums[i] <= 2 * 10^4`
- The sum of `nums` is at most `2 * 10^4`
- `0 <= l <= r <= 2 * 10^4`
