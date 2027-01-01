There are two kinds of vehicle: two-wheelers and four-wheelers. You are given `vehicles`, the total number of vehicles, and `wheels`, the total number of wheels on all of them.

<figure data-figure="question"></figure>

Return a list `[two, four]`, where `two` is the number of two-wheelers and `four` is the number of four-wheelers. Either count can be 0. The two counts must add up to `vehicles`, and their wheels must add up to `wheels`.

Every input has exactly one such split.

## Constraints

- `1 <= vehicles <= 10^5`
- `2 * vehicles <= wheels <= 4 * vehicles`
- `wheels` is even
