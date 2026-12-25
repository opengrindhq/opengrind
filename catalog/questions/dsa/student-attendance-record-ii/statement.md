A student's attendance record is a string with one letter for each day: `A` for absent, `L` for late and `P` for present.

A record is good when both of these hold:

- It has fewer than two `A` days in all.
- It never has three or more `L` days in a row.

The picture shows two good records of three days, and two that each break one rule.

<figure data-figure="question"></figure>

Given an integer `n`, return how many different good records are exactly `n` days long. The count can be huge, so return it modulo 10^9 + 7.

## Constraints

- `1 <= n <= 10^5`
