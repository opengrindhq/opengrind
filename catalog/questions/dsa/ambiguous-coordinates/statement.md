Someone wrote a pair of coordinates such as `(x, y)`, where each of `x` and `y` is a number. Then they deleted every comma, decimal point and space. What remains is a string `s`: an opening bracket, the digits of both numbers in order, and a closing bracket.

Return every pair of coordinates that could have produced `s`. Each number must be one of these:

- A whole number written without extra leading zeros. So `0` is allowed, but `01` and `00` are not.
- A number with a decimal point, which has at least one digit before the point. The part before the point follows the whole-number rule, so `0.5` and `10.5` are allowed while `00.5` and `05.5` are not. The digits after the point must not end in zero, so `1.0` and `1.50` are not allowed. A point with nothing before it, such as `.5`, is not allowed either.

Write each answer as `(x, y)`, with exactly one space after the comma. The answers may be returned in any order. If no pair works, return an empty list. Each of `x` and `y` uses at least one digit.

## Constraints

- `4 <= s.length <= 12`
- `s[0] == '('` and `s[s.length - 1] == ')'`
- The rest of `s` are digits.
