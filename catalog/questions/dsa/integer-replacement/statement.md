You are given a positive integer `n`. One move changes the number like this:

- If it is even, replace it with half of itself.
- If it is odd, replace it with the number one above or one below. You choose which.

Return the fewest moves needed to reach `1`. If `n` is already `1`, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 2^31 - 1`
