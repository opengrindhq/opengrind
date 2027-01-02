You are given `n` items. Item `i` costs `costs[i]` and has type `types[i]`, which is 0 or 1. Each item can be selected at most once, in any order.

The items you select must be paid for from `budget`. You pay the sum of their costs. If you select one or more items of type 1, you also pay `fee`, once, however many type-1 items you select. With only type-0 items there is no fee.

Return the largest number of items you can select without paying more than `budget`. If nothing fits, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= costs.length == types.length <= 10^5`
- `0 <= costs[i] <= 10^4`
- `types[i]` is 0 or 1
- `0 <= budget <= 10^9`
- `0 <= fee <= 10^9`
