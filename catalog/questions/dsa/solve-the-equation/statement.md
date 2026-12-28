You are given a string `equation` that holds one linear equation in `x`. It has exactly one equals sign, and the string has no spaces.

Each side is one or more terms joined by `+` and `-` signs. A term is either a whole number, such as `7`, or an x term. In an x term such as `3x`, the number says how many `x` there are. A bare `x` means one `x`, and `0x` is allowed. The first term of a side may have a `-` in front of it, as in `-x=-9`. Both kinds of term can appear on either side, in any order.

Return one of these strings:

- `x=` followed by the value, such as `x=4` or `x=-4`, if exactly one value of `x` makes the equation true.
- `Infinite solutions` if every value of `x` makes it true.
- `No solution` if no value of `x` makes it true.

<figure data-figure="question"></figure>

## Constraints

- `3 <= equation.length <= 1000`
- The equation has exactly one `=`. Every other character is a digit, `x`, `+` or `-`.
- Every number in it is from 0 to 100, before its sign, with no leading zeros.
- If there is exactly one solution, it is an integer.
