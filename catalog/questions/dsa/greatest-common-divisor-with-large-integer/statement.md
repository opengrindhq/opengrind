Given two lists `a` and `b` of the same length. Each position is one query: `a[i]` is a positive integer, and `b[i]` is a positive integer written as a string of decimal digits.

For every query, return the greatest common divisor of `a[i]` and `b[i]`. That is the largest integer that divides both with nothing left over. Return the answers as a list, in the same order as the queries.

<figure data-figure="question"></figure>

`b[i]` can have up to 250 digits, too many for a normal integer type, so work from its digits. Aim for time that depends on the number of digits in `b[i]` plus the logarithm of `a[i]`, and constant extra space per query.

## Constraints

- `1 <= a.length == b.length <= 100`
- `1 <= a[i] <= 10^9`
- `b[i]` has between 1 and 250 digits and no leading zero
- `1 <= b[i] < 10^250`
