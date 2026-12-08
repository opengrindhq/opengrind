There is a row of flowers, each with a type given as a whole number. The types are in the list `flowers`.

Buying a flower of type `t` costs 1. You can only buy a type that appears in the list. Buying type `t` also gives you, for free, every flower whose type is from `t` to `t + 4`, both included. A type can appear more than once in the list, and a purchase frees every copy in its range.

Return the least total cost needed to have every flower in the list.

## Constraints

- `1 <= flowers.length <= 10^5`
- `0 <= flowers[i] <= 10^4`
