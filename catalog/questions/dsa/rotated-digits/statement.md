Turn every digit of a number by 180 degrees, keeping each digit in its place:

- 0, 1 and 8 stay the same.
- 2 and 5 turn into each other.
- 6 and 9 turn into each other.
- 3, 4 and 7 don't turn into any digit, so a number that has one of them doesn't turn into a number.

A number is *good* when it turns into a number, and that number is different from the original.

<figure data-figure="question"></figure>

Given an integer `n`, return how many good numbers there are from 1 to `n`, both included.

## Constraints

- `1 <= n <= 10^4`
