You are given `exp`, a string of single digits joined by the operators `+` and `*`, with no spaces.

Add parentheses until they settle the order of every operator. Each operator then joins exactly two parts: the one on its left and the one on its right. The digits and operators keep their places, and `*` doesn't run before `+` unless the parentheses say so.

<figure data-figure="question"></figure>

Each way to do this gives one value. Return the least and the greatest of these values as a list: `[least, greatest]`. A single digit has only one value, so return it twice.

## Constraints

- `1 <= exp.length <= 31`, so there are at most 16 digits.
- `exp` starts and ends with a digit from `0` to `9`, and digits and operators alternate.
- Every value fits in a 64-bit signed integer.
