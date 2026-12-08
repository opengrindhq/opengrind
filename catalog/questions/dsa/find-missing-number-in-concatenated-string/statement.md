You are given a string `s` of digits. It was made by writing consecutive nonnegative integers one after another, with no separators. Exactly one integer in that run was left out.

Split `s` into pieces. Each piece is a decimal number with at most six digits. A piece may start with 0 only if the piece is just `0`. Read the pieces from left to right. Each number must be one more than the number before it, or two more. A step of two means the value in between is the left-out integer. A split counts only if every step is one or two, and exactly one step is two.

Return the left-out integer when exactly one split counts. Otherwise return -1.

## Constraints

- `1 <= s.length <= 10^4`
- Every character of `s` is a digit from `0` to `9`.
