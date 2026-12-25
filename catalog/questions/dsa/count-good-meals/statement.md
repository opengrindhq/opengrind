You are given a list of integers `deliciousness`, where `deliciousness[i]` is the score of dish `i`.

A meal is any two different dishes. It is good when its two scores add up to a power of two: 1, 2, 4, 8, 16, and so on.

Count the good meals. Dishes at different positions are different dishes, even when their scores are equal. The order of the two dishes doesn't matter, so each pair counts once.

The count can be very large, so return its remainder when divided by 10^9 + 7. If no meal is good, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= deliciousness.length <= 10^5`
- `0 <= deliciousness[i] <= 2^20`
