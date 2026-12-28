You are given a string `expression` of the form `num1+num2`. Both `num1` and `num2` are positive whole numbers, and there is exactly one plus sign.

Add one pair of parentheses to it:

- The left parenthesis goes somewhere before the plus sign, with at least one digit between them. It may go at the very start.
- The right parenthesis goes somewhere after the plus sign, with at least one digit between them. It may go at the very end.

Digits left outside multiply the sum inside. So `2(3+4)` means `2 * (3+4)`, and `1(2+3)4` means `1 * (2+3) * 4`. A side with no digits outside doesn't change the value.

<figure data-figure="question"></figure>

Return the expression with the parentheses placed so that its value is as small as possible. If several placements give the same smallest value, return any one of them.

Every value the expression can take fits in a signed 32-bit integer.

## Constraints

- `3 <= expression.length <= 10`
- `expression` contains digits from `1` to `9` and exactly one `+`.
- `expression` starts and ends with a digit.
