You are given a string `s`. One cut splits it into a left piece and a right piece, and neither piece may be empty.

A cut is fair when both pieces hold the same number of different letters. A letter that repeats inside a piece counts once there. A letter found in both pieces counts once in each.

<figure data-figure="question"></figure>

Return how many cuts of `s` are fair. A string of one letter has no cut, so its answer is 0.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
