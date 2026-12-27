## Pattern

Fix one part of the answer, here how many ones there are. Then binary search the other part, because the total only grows with the base.

## Key insight

For a fixed number of ones, a bigger base always gives a bigger total. So each row length has at most one matching base, and the longest row that matches has the smallest base.

## Questions that lead there

1. Show `question`. How would you check whether one base works?
2. How would you find the smallest base with no cleverness at all? Show `peel-digits`, then step through it.
3. For 100, the answer is 99. How many bases would that try? What about a number near 10^18?
4. What do five ones in base 3 add up to? Show `ones-grid` up to the totals.
5. Read along one line of the grid. What happens to the total as the base grows? How often can `n` appear there?
6. `n` appears in two lines. Which of the two has the smaller base, and will that always be so? Show the rest of `ones-grid`.
7. You know there are three ones, and `n` is 31. Which base do you try first, and what does one try rule out? Show `halve-bases`, then step through it.
8. That search found base 5. Why is it not the answer?
9. So which row length should you search first? Show `longest-first`, one stage at a time.
10. How many ones can a number up to 10^18 have? Which base gives the most?

## Traps

- **Searching only rows of three ones.** Ask: "Could a longer row match in a smaller base?" Let them run `five-digit-ones-trap`.
- **Starting from the shortest row.** Two ones always match, in the base one below n, so the search stops there. Let them run `example-1`: it returns 6, not 2.
- **Starting from too few ones.** Ask how long a row in base 2 can get. Let them run `two-to-the-59`, which needs 59 ones.
- **Stopping when one base is left.** The last base still has to be tried. Let them run `example-2`, where the match is the last base left.
- **Adding up the whole row.** In C++ and Java the total passes 64 bits and wraps around. Let them run `round-square-base`.
- **Reading n as a floating-point number.** In JavaScript a plain number can't hold every value this large. Let them run `nearly-max-lower`.

## Prerequisites

- What a digit is worth in a base other than ten.
- Binary search on a sorted range.
- The largest value a 64-bit integer can hold.
