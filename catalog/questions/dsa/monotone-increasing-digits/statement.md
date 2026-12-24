You are given a whole number `n`. Return the largest whole number that is at most `n` and whose digits never drop from left to right.

Digits never drop when each one is at least as large as the digit before it. So `1123` is fine, because equal digits are allowed. `1132` is not, because it drops from 3 to 2. A number with one digit is always fine.

<figure data-figure="question"></figure>

## Constraints

- `0 <= n <= 10^9`
