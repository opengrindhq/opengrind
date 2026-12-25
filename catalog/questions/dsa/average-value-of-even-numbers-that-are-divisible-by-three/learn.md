## Pattern

Go through a list once, test each number, and average the ones that qualify from a running total and a count.

## Key insight

A number that is even and also divisible by 3 is exactly a number divisible by 6, so one test is enough. An average needs only a total and a count, so no number has to be kept.

## Questions that lead there

1. Show `question`. Which of these numbers qualify, and why do the others not?
2. How would you do it in the plainest way? What would you have to store?
3. Show `six-wide` at its start and read the colours together. Why is the last column green, and the one headed 3 orange?
4. Step through it. Why does going down a row never change the colour?
5. So what single test could replace the two?
6. To get an average at the end, what do you need to remember about the numbers you have passed?
7. Show `one-pass`, then step through it. What changes when a number is skipped?
8. At the last step the average isn't a whole number. Which way do we round?
9. What if the count is still zero at the end? What would the division do?
10. Show `forgets-even`, then step through it. Which test is missing, and what should the count have been?

## Traps

- **Forgetting the even test.** Ask: "Is 9 even?" Let them run `odd-multiples-of-three`.
- **Forgetting the test for 3.** Ask: "Is 8 divisible by 3?" Let them run `even-not-three`.
- **Dividing when no number qualifies.** Ask what the count is for the list 5, 7, 11. Let them run `example-2`.
- **Rounding up.** Ask what the statement says about 19.5. Let them run `round-down-remainder`.

## Prerequisites

- A single loop with a running total and a count.
- Remainders, and what it means for one number to be divisible by another.
- Whole-number division, which rounds a positive result down.
