## Pattern

One pass over a string, where each character is changed or copied by looking at its code.

## Key insight

Codes 65 to 90 belong to the capital letters and to nothing else. Each small letter's code is 32 more than its capital's. So one check and one addition change every capital, and leave everything else alone.

## Questions that lead there

1. Show `question`. Which characters changed, and which stayed?
2. You could write out all 26 pairs of letters. How many might you look through for one character?
3. A computer stores each character as a number, its code. Show `two-lines`, one line at a time. Where do the capital letters start and stop?
4. Compare the code of `a` with the code of `A`, then `z` with `Z`. What do you notice?
5. Why does the same addition work for all 26 letters?
6. Show `edges` and step through it. Before each step, ask: "Changed or copied?"
7. The code of a digit is below 65. What does the check do with it?

## Traps

- **Stopping before Z.** Ask: "Does your range include the last capital letter?" Let them run `boundaries`.
- **Turning on 32 in every character.** Ask: "What does your change do to a character that is not a letter?" Let them run `boundaries`, then show the picture of it going wrong, every-code.
- **Adding 32 to digits or punctuation.** Ask: "What should happen to a 0?" Let them run `digit-zero`.

## Prerequisites

- Reading a string one character at a time.
- Turning a character into its code, and a code back into a character.
