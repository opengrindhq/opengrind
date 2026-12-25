Take the numbers from 1 to `n`. An arrangement puts all of them in a row, using each number exactly once. Positions are counted from 1.

An arrangement is beautiful when, at every position `i`, at least one of these is true:

- the number at position `i` is divisible by `i`, or
- `i` is divisible by the number at position `i`.

<figure data-figure="question"></figure>

Return how many beautiful arrangements there are.

## Constraints

- `1 <= n <= 15`
