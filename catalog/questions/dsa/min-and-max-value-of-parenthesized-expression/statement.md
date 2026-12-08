You get a string `exp` made of the digits `0` to `9` and two operators, `+` and `*`. Digits and operators alternate, so the string starts and ends with a digit.

Place parentheses in the expression so that every operator acts on exactly two parts, the part to its left and the part to its right. Each way of placing parentheses that does this gives one value.

Return the least value any placement can give, and the greatest. Return them as a list, least first: `[least, greatest]`.

## Constraints

- `1 <= exp.length <= 31`
- `exp` alternates between a digit and an operator, and starts and ends with a digit.
