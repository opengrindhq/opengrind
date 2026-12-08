Each string writes a non-negative rational number in decimal form. A string has these parts, in this order:

- an integer part of one to four digits, such as `7` or `1024`;
- optionally, a dot followed by a non-repeating part of up to four digits, such as `.5` or `.0042`;
- optionally, a repeating part of one to four digits in round brackets right after the dot, which repeats forever, such as `(6)` or `(0042)`.

A dot is always present when there is a repeating part, even if the non-repeating part is empty. Strings like `7`, `7.`, `4.25`, `0.(7)` and `5.1(2)` are all valid.

Return `true` if `s` and `t` write the same number, and `false` otherwise.

## Constraints

- Each part is made only of digits.
- `1 <= length of the integer part <= 4`
- `0 <= length of the non-repeating part <= 4`
- `1 <= length of the repeating part <= 4`, when a repeating part is present
- The integer part has no leading zeros, except the single digit `0`
