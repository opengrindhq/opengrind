Decide whether a string is a number in the sense defined here.

A number is a decimal or a whole number, optionally followed by an exponent part.

- A sign is `+` or `-`. It may be left out.
- A whole number is a sign (optional) followed by one or more digits.
- A decimal is a sign (optional) followed by one of these three shapes: digits and a dot; digits, a dot and more digits; or a dot and digits.
- An exponent part is the letter `e` or `E`, followed by a whole number. The whole number after the letter may carry its own sign, but it may not contain a dot.

Return `true` if the whole string is a number, and `false` otherwise.

## Constraints

- `1 <= s.length <= 20`
- Each character of `s` is an English letter, a digit, `+`, `-` or `.`.
