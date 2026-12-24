Take a positive integer `n`. In each round, square every digit of the current number and add the squares up. The sum is the next number.

<figure data-figure="question"></figure>

Some starting numbers reach `1`. Others go round a loop of numbers for ever and never reach `1`.

Return `true` if the rounds that start from `n` reach `1`, and `false` if they never do. If `n` is already `1`, the answer is `true`.

## Constraints

- `1 <= n <= 2^31 - 1`
