## Pattern

Work on the left half of a palindrome, then rebuild the right half from it.

## Key insight

A palindrome is fixed by its left half. The largest palindrome below the input has a left half one less than the input's, copied back in reverse. The one exception is a left half that drops to a leading zero, which forces an answer one digit shorter.

## Questions that lead there

1. Can you change the right half without changing the left half?
2. Which digits decide the size of the whole palindrome?
3. If you lower that left half by one, what happens when a trailing digit is zero?
4. What must be true for the new left half to still start a valid number?
5. If it isn't, how long can the answer be, and what is its largest form?

## Traps

- **Lowering only the middle digit.** Ask what a borrow does when the middle digit is zero. Let them run `middle-borrow-trap`.
- **A leading zero in the answer.** Ask whether a number can start with zero. Let them run `leading-zero-trap`.
- **Answers that are too short.** Ask what the largest palindrome below 11 is. Let them run `two-ones`.
- **The single digit 1.** Ask what the answer should be. Let them run `example-3`.

## Prerequisites

- Reading and writing digits as strings.
- Subtracting one from a digit string with a borrow.
- What makes a string read the same both ways.
