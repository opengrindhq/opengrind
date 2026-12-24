## Pattern

Take digits off the end of a number with remainder and division, and build a new number from them. Check the range before trusting the result.

## Key insight

The last digit is the easy one to reach, and it is the one the answer needs first. Multiplying the answer by ten moves its digits one place left, so the next digit fits in the ones place. Only a tenth digit can push the answer out of the 32-bit range, at either end.

## Questions that lead there

1. Show `question`. Work it out by hand. What happened to the zero, and to the minus sign?
2. Now without text. How do you get the last digit of a number, and how do you remove it?
3. In what order do you meet the digits? Which one does the answer need first?
4. You have 9 and the next digit is 6. What must you do to the 9 before you add the 6?
5. Show `build`, then step through it. What moves at each step?
6. What happens to a zero that is taken first? Show `zero-and-sign`, then step through it. When does the sign go back?
7. How many digits does the largest 32-bit integer have? How many digits can the flipped number have and be sure to fit?
8. Show `too-big`, then step through it. At which step does it stop fitting?
9. In a language with 32-bit integers, what would `flipped` hold after that step? How do you avoid it?
10. Show `both-ends`. What does this check let through?
11. What if you had no wider integer? What would you compare, and when?

## Traps

- **Wrapping around.** Ask: "What does the question want when the answer is too big?" Let them run `wrap-trap`.
- **Checking only the top end.** Ask: "Can a negative answer be too small?" Let them run `negative-overflow-trap`.
- **Checking too late.** In C++ or Java, a 32-bit answer has already overflowed when the check at the end runs. Let them run `example-3`.
- **Returning 0 for every ten-digit input.** Some flipped numbers with ten digits fit. Let them run `largest-that-fits`.

## Prerequisites

- Remainder and whole-number division by 10.
- Place value: ones, tens, hundreds.
- The range of a signed 32-bit integer.
