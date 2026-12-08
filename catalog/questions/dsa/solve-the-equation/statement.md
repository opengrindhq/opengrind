You are given one linear equation as a string. It has exactly one equals sign. Each side is a chain of whole numbers and the letter x, joined by plus and minus signs. A bare x counts as one x, and a term such as 3x counts as three x. A term may start with a minus sign, as in -x or -4x, and 0x is allowed. Either side may contain x, and any term may sit on either side.

Solve the equation for x and return a string:

- "x=" followed by the value, if exactly one value of x makes the equation true. The value is always a whole number.
- "Infinite solutions" if every value of x makes the equation true.
- "No solution" if no value of x makes the equation true.

## Constraints

- `3 <= equation.length <= 1000`
- equation has exactly one '=' sign.
- equation uses only whole numbers, the letter x, '+' and '-'.
- Each whole number has an absolute value from 0 to 100 and no leading zeros.
- If there is exactly one solution, it is a whole number.
