An equation has the form `A / B = C`. `B` has two digits, and one of them has been replaced by the letter `x`. The equation is true when `A` divided by `B` is exactly `C`, with nothing left over.

<figure data-figure="question"></figure>

Given the equation as a string, return the digit that `x` stands for, as an integer. Exactly one digit makes the equation true.

## Constraints

- The string has the form `A / B = C`, with single spaces around the `/` and the `=`.
- `A` is a whole number from 10 to 891.
- `C` is a whole number from 1 to 9.
- `x` can be either digit of `B`, but the first digit of `B` is never 0.
