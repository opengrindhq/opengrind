## Pattern

Take a number apart digit by digit with a remainder and a division, and build a new number by adding each new digit at its own place.

## Key insight

Each digit changes on its own and keeps its place. So the answer is the sum of each new digit times 1, 10, 100 and so on.

## Questions that lead there

1. Show `question`. What does the digit 4 become? Does any other digit matter for that?
2. If you could read the digits of `n` as characters, how would you solve it? Show `as-text`, then step through it.
3. For `n = 90`, what text do you get, and what should you return?
4. That keeps two pieces of text. Without text, how can you get the last digit of 1234? How do you then drop it?
5. The last digit gives you a 5. How much does that 5 add to the answer? What about the 6 that comes next?
6. What has to change after each digit, so the next one is added in the right place? Show `by-place`, then step through it.
7. What does a 9 at the front add to the total? Show `nine-in-front`.
8. What if you multiplied the total by ten at each step, and kept no place? Show `reversed` after they have guessed.
9. How many passes does the loop make for a number with nine digits?

## Traps

- **Building the answer backwards.** Multiplying the total by ten puts the last digit in front. Ask: "Which digit went in first, and where is it now?" Let them run `two-digits`.
- **Returning the joined text.** The zero at the front stays. Ask what 90 should give. Let them run `example-2`.
- **Subtracting from a fixed number of nines.** 999999999 − n is right only when `n` has nine digits. Ask how many nines 1234 needs. Let them run `example-1`.

## Prerequisites

- Remainder and whole-number division by ten.
- What ones, tens and hundreds mean in a number.
