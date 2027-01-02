You are given an integer `n`. Write it in binary and number its bits from the right, starting at 1. So the lowest bit is at position 1, the next at position 2, and so on.

Swap each bit at an even position with the bit just below it: position 2 with position 1, position 4 with position 3, and so on. Return the number that results.

- Every bit belongs to one pair and moves once.
- If the highest 1 of `n` is at an odd position, its partner is the 0 just above it. So the result can be larger than `n` and have one more bit.

The picture below shows the first example, `n = 45`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^9`
