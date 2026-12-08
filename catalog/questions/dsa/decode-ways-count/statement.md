You are given a string `s` made only of the digits 1 to 9.

Count its command units. Each single digit is one unit. Each pair of consecutive digits whose two-digit number is at most 26 is also one unit. A pair may share a digit with the pair before or after it.

Return the total number of units.

## Constraints

- `1 <= len(s) <= 10^5`
- Every character of `s` is a digit from `1` to `9`.
