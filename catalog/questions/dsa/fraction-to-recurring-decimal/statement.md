Given two integers, a numerator and a denominator, return the fraction as a string in decimal form.

If the digits after the decimal point eventually repeat, wrap the repeating block in parentheses. Start the parentheses at the first digit where the repeat begins, and use the shortest block that repeats. If the decimal part ends, write it with no parentheses. If nothing follows the point, leave the point out.

A result below zero starts with a minus sign. A numerator of zero gives `"0"`.

## Constraints

- `-2^31 <= numerator <= 2^31 - 1`
- `-2^31 <= denominator <= 2^31 - 1`
- `denominator != 0`
- The answer is at most 10,000 characters long.
