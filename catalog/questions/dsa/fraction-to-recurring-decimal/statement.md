Given two integers, `numerator` and `denominator`, return the value of `numerator / denominator` as a decimal string.

<figure data-figure="question"></figure>

- If digits after the point repeat forever, write the repeating block once, in parentheses. Use the shortest block, and start it as early as possible.
- If the decimal ends, write its digits with no parentheses and no extra zeros.
- If nothing follows the point, leave the point out.
- If the result is negative, start with a minus sign. Zero is `"0"`.

## Constraints

- `-2^31 <= numerator <= 2^31 - 1`
- `-2^31 <= denominator <= 2^31 - 1`
- `denominator != 0`
- The answer is at most 10,000 characters long.
