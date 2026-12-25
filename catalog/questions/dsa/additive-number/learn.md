## Pattern

Search only the choices that are free. The first two numbers are the starting pair. Try each one, and check everything after it with sums.

## Key insight

Once the first two numbers are chosen, their sum is the third, and every later number follows in the same way. So only the starting pair needs a search.

## Questions that lead there

1. Show `question`. How could you cut 123 so that the rule holds?
2. How would you solve it with no cleverness at all? Show `every-cut`, then step through it.
3. What does one more digit do to the number of rows? So how does that grow for 35 digits?
4. Show `next-number` up to the first two numbers. What must come next, and where must we cut?
5. Step through the rest of `next-number`. How many of these cuts did we choose?
6. So what is left to search? Show `every-pair`, then step through it.
7. Why must a pair leave at least one digit over?
8. One sum matched. Can you return true now? Show `whole-search`, then step through it.
9. Which pairs does the leading-zero rule forbid? Show `leading-zero`, then step through it.
10. How long can a number you try be, and does it fit in a 64-bit integer?

## Traps

- **Allowing a leading zero on the second number.** Ask: "Is 02 a valid number in the sequence?" Let them run `leading-zero-trap`.
- **Allowing a leading zero on the first number.** Ask the same about the start of the string. Let them run `leading-zero-first`.
- **Trying only pairs of equal length.** Ask: "Does the rule say anything about lengths?" Let them run `equal-length-trap`.
- **Returning true after one matching sum.** Ask: "Which digits are still left?" Let them run `repeated-digits`.
- **Rejecting the number 0.** Ask: "Is 0 on its own allowed?" Let them run `zeros-short`.

## Prerequisites

- Reading part of a string as a number.
- Nested loops over two lengths.
- Adding two numbers written as digits, with a carry.
