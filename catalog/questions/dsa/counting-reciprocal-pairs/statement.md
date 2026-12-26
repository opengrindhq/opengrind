Given a positive integer `n`, count the ordered pairs of positive integers `(x, y)` with `1/x + 1/y = 1/n`.

The order matters: when `x` and `y` differ, `(x, y)` and `(y, x)` are two pairs. When they are equal, the pair counts once.

The picture below shows three of the pairs for the first example.

<figure data-figure="question"></figure>

Return the number of pairs, not the pairs themselves. The sum must be exact, so a rounded decimal that looks equal does not count.

## Constraints

- `1 <= n <= 10^4`
