## Pattern

Trial division in pairs: test only the small numbers, and let each factor you find bring in its larger partner.

## Key insight

If d is a factor of x, so is x divided by d. Both can't be above the square root of x, so testing up to there finds every pair.

## Questions that lead there

1. Show `question`. Why is the sum for 7 equal to 8, and why is the sum for 1 just 1?
2. How would you find every factor of 12 with no cleverness at all? How many tests is that?
3. How many tests is that for 100 numbers near 100,000?
4. You find that 2 divides 12. Which other factor do you now know?
5. Show `partners` and go through its stages. Could both numbers of a pair be 4 or more?
6. So when can the tests for 12 stop? Say it with d and x.
7. Show `pair-walk`, then step through it. Before each step, ask what will be added. When the rest of a row is crossed out, ask why none of those numbers can be a factor.
8. What is the partner of 1 in the row of 1? How many factors is that?
9. Show `added-twice`, then step through it. Why are 2 and 3 right, and 4 wrong?
10. How many tests does 100,000 need now?

## Traps

- **Adding a factor twice when it is its own partner.** Ask: "When 2 divides 4, how many different factors have you just found?" Let them run `square-trap`.
- **Stopping when d times d equals the number.** Then the factor that is its own partner is never tested. Ask which test finds the 3 in 9. Let them run `squares-trap`.
- **Adding only d and forgetting its partner.** Ask which factors of 12 are above 3. Let them run `mixed-small`.
- **Leaving out the number itself.** Ask for every factor of 2. Let them run `single-prime`.
- **Keeping one total for the whole list.** Each number starts again from 0. Ask what the second 1 should give. Let them run `repeats`.

## Prerequisites

- Remainders, and what it means for one number to divide another.
- A loop inside a loop.
