Each range `[start, end]` covers every whole number from `start` to `end`, both included. You are given a list `ranges` of these ranges.

Put every range into exactly one of two groups, a first group and a second group. Either group may be empty. Two ranges that share at least one whole number must be in the same group. For example, `[1, 3]` and `[3, 5]` share 3, but `[1, 3]` and `[4, 5]` share nothing.

<figure data-figure="question"></figure>

Return the number of ways to do this. Equal ranges at different places in the list count as separate ranges. Swapping the two groups gives a different way. The count can be huge, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= ranges.length <= 10^5`
- `ranges[i].length == 2`
- `0 <= ranges[i][0] <= ranges[i][1] <= 10^9`
