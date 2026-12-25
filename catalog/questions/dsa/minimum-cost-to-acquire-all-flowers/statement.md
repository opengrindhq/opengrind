There is a row of flowers, and each flower has a type, given as a whole number. The list `flowers` holds the types, in no particular order. A type can appear more than once.

Buying a flower of type `t` costs 1. It also gives you, for free, every flower whose type is from `t` to `t + 4`, both ends included. You can only buy a type that is in the list.

<figure data-figure="question"></figure>

Return the least total cost to get every flower in the list.

## Constraints

- `1 <= flowers.length <= 10^5`
- `0 <= flowers[i] <= 10^4`
