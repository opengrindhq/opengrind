## Pattern

Brute force over a small range: find the range that must hold every answer, then check each number in it.

## Key insight

A reverse is never negative, so the total is at least x. No x above num can work, and every x up to num must be tried.

## Questions that lead there

1. Show `question`. Can you find one number that fills both boxes, the second time with its digits reversed?
2. Once you pick x, is anything else left to choose?
3. What is the reverse of 9? And of 10? What does that do to the total?
4. How would you check one x?
5. For num = 5, could x be 6? Could any larger x work? Show `up-to-num`, then step through it.
6. When the last step says false, how do you know that nothing was missed?
7. Now num is 11, and x = 6 gives 12. Is it safe to stop there? Show `falls-back`, then step through it.
8. Why does the total fall when x goes from 9 to 10?
9. Would trying only up to half of num be enough? Show `half-search`, then step through it.
10. How many numbers do you try when num is 100,000, and how much work is each one?

## Traps

- **Trying only up to half of num.** Ask: "Can x be much bigger than its reverse?" Let them run `reverse-above-half`.
- **Stopping at the first total above num.** Ask: "Does a bigger x always give a bigger total?" Let them run `ten-and-one`.
- **Skipping numbers that end in zero.** Ask: "What is 190 plus its reverse?" Let them run `reverse-above-half-two`.
- **Starting the search at 1.** Ask: "What is the answer when num is 0?" Let them run `zero`.

## Prerequisites

- Reversing the digits of a number, as text or with the remainder after dividing by 10.
- Loops over a range that includes its last number.
