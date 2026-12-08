Each puzzle is an equation of the form `A / B = C`. The number `B` has two digits, and one of those digits has been replaced by the letter `x`. The equation is true when `A` divided by `B` is exactly `C`.

Given the equation as a string, return the digit that `x` stands for, as an integer. Exactly one digit makes the equation true.

## Constraints

- The string has the form `A / B = C`, with single spaces around the `/` and the `=`.
- `A` is a whole number from 10 to 891.
- `C` is a whole number from 1 to 9.
- `B` has exactly two digits, and the letter `x` takes the place of one of them.
- The first digit of `B` is never 0.
