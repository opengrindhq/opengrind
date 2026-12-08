Take a positive integer `n`. Each round, replace the current number with the total of its digits, each one squared. Keep repeating the round.

Some starting numbers reach `1` and then stay there. Others never reach `1`, and their values go round a loop that does not include `1`.

Return `true` if the chain that starts at `n` reaches `1`, and `false` otherwise.

## Constraints

- `1 <= n <= 2^31 - 1`
