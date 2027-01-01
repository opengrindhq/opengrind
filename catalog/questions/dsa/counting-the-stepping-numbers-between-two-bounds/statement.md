You are given two positive whole numbers, `low` and `high`, written as digit strings. `low` is no larger than `high`.

A **stepping number** is a positive whole number in which every two neighbouring digits differ by exactly 1. Any single digit from 1 to 9 is a stepping number.

<figure data-figure="question"></figure>

Count the stepping numbers from `low` to `high`, both included. Return the count modulo 10^9 + 7. If there are none, return 0.

Numbers are written without leading zeros, so 1 is never written as 01.

## Constraints

- `1 <= low <= high < 10^100`, read as whole numbers
- `1 <= low.length, high.length <= 100`
- `low` and `high` contain only digits and have no leading zeros
