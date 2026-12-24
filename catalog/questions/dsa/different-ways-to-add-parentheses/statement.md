You are given `expression`, a string of non-negative integers joined by the operators `+`, `-` and `*`. It has no parentheses. It can also be a single number.

<figure data-figure="question"></figure>

Add parentheses to decide the order in which the operators run. Any order that parentheses can give is allowed, so `*` need not run before `+` or `-`. Two ways are different when some operator joins different parts. Parentheses that change nothing, such as a pair around one number, don't make a new way.

Return a list with the value of every different way. When two ways give the same value, list it once for each. The list can be in any order.

## Constraints

- 1 <= expression.length <= 20
- `expression` holds only digits, `+`, `-` and `*`. It starts and ends with a number, and has one operator between neighbouring numbers.
- Each number is from 0 to 99, with no sign.
- Every value in the answer fits in a 32-bit integer.
