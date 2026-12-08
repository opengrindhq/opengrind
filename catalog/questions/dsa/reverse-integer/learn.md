## Pattern

Digit arithmetic. Peel the last digit off with a remainder, then rebuild the number one digit at a time.

## Key insight

Each step multiplies the answer by ten and adds one digit. The only real danger is the answer leaving the 32-bit range, so the range check must cover every step that grows the number, not only the last one.

## Questions that lead there

1. Work out 4069 by hand. Which digit ends up in front, and what place value does it get?
2. What does the answer look like after the first digit is placed? How do you add the next one?
3. What happens to the trailing zeros of the input?
4. For a negative input, when do you apply the sign?
5. Which of the two bounds can the result break, and when?

## Traps

- **Wrapping around.** Ask: "What does the problem want when the answer is too big?" Let them run `wrap-trap`.
- **Checking only the top of the range.** Ask: "Can a negative answer be too small?" Let them run `negative-overflow-trap`.

## Prerequisites

- Integer division and remainder.
- Place value in decimal numbers.
- The range of a signed 32-bit integer.
