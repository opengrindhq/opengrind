You have `n` models. Model `i` costs `cost[i]`. Its features are given by a mask, `features[i]`, a number from 0 to 3:

- 0 means no features
- 1 means only feature A
- 2 means only feature B
- 3 means both A and B

Costs and masks can repeat.

For each `k` from 1 to `n`, pick exactly `k` different models that have both features between them. In other words, their masks combine with bitwise OR into 3. Find the least total cost of such a pick.

Return a list of `n` answers, in order from `k = 1` to `k = n`. If no `k` models have both features between them, that answer is -1.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 500`, where `n` is the length of `cost` and of `features`
- `1 <= cost[i] <= 10^4`
- `0 <= features[i] <= 3`
