You are given a string `expression` of the form `num1+num2`. Both `num1` and `num2` are positive whole numbers written in digits, and there is exactly one plus sign between them.

Add one pair of parentheses to the string. The left parenthesis goes somewhere before the plus sign (it may be at the very start), and the right one goes somewhere after it (it may be at the very end). When no digits are outside on one side, that side contributes nothing to the product. Two things written side by side multiply, so `2(3+4)` means `2 * (3+4)`, and `1(2+3)4` means `1 * (2+3) * 4`.

Return the expression with the parentheses placed so that its value is as small as possible. If several placements give the same smallest value, return any one of them.

Every value the expression can take fits in a signed 32-bit integer.

## Constraints

- `3 <= expression.length <= 10`
- `expression` contains digits from `1` to `9` and exactly one `+`.
- `expression` starts and ends with a digit.
