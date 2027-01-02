You are given a list of positive integers, `numbers`. Values can repeat.

For each number `N`, take all its positive divisors, including 1 and `N` itself. Put the even ones in one group and the odd ones in another.

<figure data-figure="question"></figure>

Return a list with one value per number, in the same order: `true` if its two groups have the same size, `false` if not.

## Constraints

- `1 <= numbers.length <= 10^5`
- `1 <= numbers[i] <= 10^9`
