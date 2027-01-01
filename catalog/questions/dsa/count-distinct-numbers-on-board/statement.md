A positive integer `n` is written on a board. Each day, take every number `x` on the board and divide it by each integer `i` from 1 to `n`. Whenever the remainder `x % i` is 1, write `i` on the board too. Nothing is ever erased, and a number that is already there counts once.

This goes on until no new number can appear. Return how many different integers are on the board at the end.

The picture below shows the first example on the first day.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100`
