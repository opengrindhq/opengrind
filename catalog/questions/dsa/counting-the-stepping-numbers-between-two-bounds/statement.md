You are given two positive whole numbers, `low` and `high`, written as digit strings. `low` is no larger than `high`.

A stepping number is a whole number with no leading zero in which every two neighbouring digits differ by exactly 1. Any single digit counts as a stepping number.

Count the stepping numbers from `low` to `high`, both included. Return the count modulo 10^9 + 7.

## Constraints

- `1 <= low <= high < 10^100`, read as whole numbers
- `1 <= low.length, high.length <= 100`
- `low` and `high` contain only digits and have no leading zeros
