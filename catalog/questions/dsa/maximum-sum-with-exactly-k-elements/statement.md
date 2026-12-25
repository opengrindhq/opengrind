You are given a list of integers `nums` and a number `k`. Your score starts at 0. Play exactly `k` rounds. In each round:

1. Choose one number `m` in the list and take it out.
2. Add `m` to your score.
3. Put `m + 1` into the list.

You may choose a different number each round, or the one you just put in.

<figure data-figure="question"></figure>

Return the highest score you can reach.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 100`. The same number can appear more than once.
- `1 <= k <= 100`
