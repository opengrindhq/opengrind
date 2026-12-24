Return `true` if the whole string `s` is a number, and `false` otherwise.

A number is a decimal or an integer, and an exponent part may follow it.

- An **integer** is an optional sign, `+` or `-`, then one or more digits.
- A **decimal** is an optional sign, then digits with one dot. The dot may come before, between or after the digits, but there must be at least one digit.
- An **exponent part** is the letter `e` or `E`, then an integer. So it may have its own sign, but never a dot.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 20`
- Each character of `s` is an English letter, a digit, `+`, `-` or `.`.
