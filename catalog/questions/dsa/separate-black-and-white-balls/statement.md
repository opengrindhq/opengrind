A row holds `n` balls, each one black or white. The row is given as a string `s`: a `1` is a black ball and a `0` is a white ball.

<figure data-figure="question"></figure>

In one step you may swap two balls that stand next to each other.

Return the fewest steps needed to get every white ball to the left of every black ball. If the row is already like that, return 0.

## Constraints

- `1 <= n == s.length <= 10^5`
- `s[i]` is either `0` or `1`.
- The answer can be larger than a 32-bit integer holds.
