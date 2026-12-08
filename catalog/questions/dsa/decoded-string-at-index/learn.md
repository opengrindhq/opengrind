## Pattern

Work backward through a compressed description, using the length to find which piece holds the answer.

## Key insight

A position inside a repeated tape has the same place inside one copy. So the digits can be undone from the end: divide the length, fold the position into one copy, and step back over the letters until one of them is the answer.

## Questions that lead there

1. Write the tape for a short string with one digit. How long is it?
2. Can you find the tape length without writing the tape?
3. Given a position in the final tape, what is its place inside one copy, before the last digit?
4. Which character of the string can be the answer when the position points at a letter's place?
5. What happens to the length after you pass a letter from the right?

## Traps

- **Subtracting one copy's length.** Ask how many copies a digit of 3 or more can make. Let them run `trap-three`.
- **Ignoring the big digits.** Ask whether one subtraction is enough when the digit is 9. Let them run `trap-nine`.
- **Writing the tape out.** Ask how long the tape is for the random strings at the limit. Let them run `random-tape` and see why building it fails.

## Prerequisites

- Strings and reading them from either end.
- Integer division and remainders.
