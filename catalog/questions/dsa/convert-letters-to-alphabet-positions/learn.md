## Pattern

One pass that turns each character into its own piece, using arithmetic on character codes.

## Key insight

The codes of `A` to `Z` follow each other. So a letter's code minus the code of `A` says how many letters it is after `A`, and adding 1 gives its position.

## Questions that lead there

1. Show `question`. What does each character become? Does its neighbour matter?
2. Which characters need no work at all?
3. If you had only the alphabet on paper, how would you find the position of `C`? Show `count`, then step through it.
4. How many letters were counted for `Z`? What happens with 100,000 of them?
5. A computer stores each character as a number. What do you notice about the numbers for `A`, `B` and `C`? Show `subtract`, and stay on the start.
6. `C` is 67 and `A` is 65. What does 67 − 65 tell you? Is it the position? Now step through it.
7. What has to happen to a small letter before the same subtraction works?
8. Why must the digit be checked first?
9. Where do the pieces go until the end, and why not add to one string each time?

## Traps

- **Counting from zero.** Ask what the subtraction gives for `A` itself. Let them run `single-letter`.
- **Forgetting small letters.** Their codes start at 97, not 65. Let them run `mixed-case`.
- **Sending a digit through the sum.** Ask what code a digit has. Let them run `digits-only`.
- **Stopping at a digit.** Ask what happens to the letters after it. Let them run `digit-then-letters`.

## Prerequisites

- Looping over the characters of a string.
- Knowing that each character is stored as a number, and how your language gives you that number.
