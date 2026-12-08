Given a string `S` of length `N`, build a growing string. On day 1 it is `S` itself. On each later day, a copy of `S` is appended to the end of the string from the day before, so on day `d` the string is `S` repeated `d` times.

Given a second string `T` of length `M`, find the earliest day on which `T` is a subsequence of that day's string. A subsequence keeps the characters of `T` in order, but they don't have to be next to each other.

Return the earliest such day, counting days from 1. Return -1 if `T` never becomes a subsequence.

## Constraints

- `1 <= N, M <= 10^5`
- `S` and `T` contain only lowercase letters, from `a` to `z`.
