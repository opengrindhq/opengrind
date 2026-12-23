A stick is `n` units long. You are given `cuts`, a list of distances from its left end where it must be cut. Each cut lies strictly between the two ends. No place is listed twice, and the list can be in any order.

<figure data-figure="question"></figure>

You make all the cuts, one at a time, in any order you choose. Each cut costs the current length of the piece it lands in, and splits that piece in two.

Return the least total cost of making every cut.

## Constraints

- `2 <= n <= 10^6`
- `1 <= cuts.length <= min(n - 1, 100)`
- `1 <= cuts[i] <= n - 1`
- All the values in `cuts` are distinct.
