Take the numbers from 1 to `n`. An arrangement is a list `perm` of these numbers, where every number is used exactly once. Positions are numbered from 1.

An arrangement is beautiful when, for every position `i`, at least one of these is true:

- the number in position `i` is divisible by `i`, or
- `i` is divisible by the number in position `i`.

Return how many beautiful arrangements there are.

## Constraints

- `1 <= n <= 15`
