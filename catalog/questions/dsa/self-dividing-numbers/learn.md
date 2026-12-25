## Pattern

Brute force over a range: test each number on its own, digit by digit.

## Key insight

Whether a number belongs depends only on its own digits, and the range is small. So test each number directly, and stop at its first digit that fails.

## Questions that lead there

1. Show `question`. Pick one number from the row. What has to be true for it to be in the answer?
2. Does the verdict on one number change the verdict on another? How many numbers are there at the largest limit?
3. How would you get the last digit of 128 with arithmetic? And how would you remove it?
4. What should happen when a digit is zero? Which check has to come first?
5. If one digit fails, do you need the others? Show `verdicts`, then step through it.
6. In that picture, why does the division use n and not m?
7. Would testing only the last digit do? Show `last-digit-only`, then step through it.
8. In what order do the numbers reach the result?

## Traps

- **Testing only the last digit.** Ask: "21 divides by 1. Is that enough?" Let them run `last-digit-trap`.
- **Skipping a zero.** Ask what dividing by zero would mean, and whether 30 belongs. Let them run `zero-digit-trap`.
- **Leaving out the right end.** Ask whether the right end belongs to the range. Let them run `single-yes`.
- **Taking the digits off n itself.** Ask what is left to divide, and to put in the result, once the digits are gone. Let them run `single-yes`.

## Prerequisites

- Division with remainders.
- Loops over a range of whole numbers.
