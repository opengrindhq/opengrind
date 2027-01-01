You are given two integers, `n` and `max_value`. An array of length `n` is **ideal** when:

- every value in it is an integer from 1 to `max_value`, and
- every value after the first is divisible by the value just before it.

Two equal neighbours are fine, since every number divides itself.

Return how many different ideal arrays there are. The count can be very large, so return it modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^4`
- `1 <= max_value <= 10^4`
