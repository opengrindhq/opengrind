Someone wrote a pair of numbers as `(x, y)`, then deleted the comma, every decimal point and every space. What is left is the string `s`: an opening bracket, the digits of `x` and then of `y`, and a closing bracket.

Return every pair that could have produced `s`. Both `x` and `y` have at least one digit, and each follows these rules:

- **No extra zero in front.** A whole number, or the part before a decimal point, starts with `0` only when it is exactly `0`. So `0`, `10` and `0.5` are allowed, but `00`, `01` and `05.5` are not.
- **No zero at the end after a point.** `1.05` is allowed, but `1.0` and `1.50` are not.
- **At most one point, with a digit on both sides of it.** `.5` and `5.` are not allowed.

<figure data-figure="question"></figure>

Write each pair as `(x, y)`, with one space after the comma. Return the pairs in any order. If there are none, return an empty list.

## Constraints

- `4 <= s.length <= 12`
- `s[0] == '('` and `s[s.length - 1] == ')'`
- The other characters of `s` are digits.
