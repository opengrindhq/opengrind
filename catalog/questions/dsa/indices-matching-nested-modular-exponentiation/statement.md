You get a list `variables` and an integer `target`. Each entry `[a, b, c, m]` has a value, worked out in two steps:

1. Raise `a` to the power `b` and divide by 10. Keep the remainder, a single digit.
2. Raise that digit to the power `c` and divide by `m`. This remainder is the value of the entry.

As one formula, the value is `((a^b mod 10)^c) mod m`, where `^` means "to the power".

<figure data-figure="question"></figure>

An index `i` is good when the value of `variables[i]` equals `target`. Return all good indices, in any order. If there are none, return an empty list. Indices start at 0.

## Constraints

- `1 <= variables.length <= 100`
- `variables[i].length == 4`
- `1 <= a, b, c, m <= 1000`
- `0 <= target <= 1000`
