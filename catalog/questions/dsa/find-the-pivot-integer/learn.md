## Pattern

Two totals that share one number. Add them together, and the search for x becomes one check on the grand total.

## Key insight

The left total, taken twice, is x times x, plus x. The left and right totals together are the grand total, plus x. So the two totals are equal exactly when x times x is the grand total.

## Questions that lead there

1. Show `question`. Which numbers are in the left total, and which are in the right? Which number is in both?
2. What would you do with no cleverness at all? Show `every-x`, then step through it. What does each row add up again?
3. When x moves up by one, how does the left total change?
4. If you know the grand total and the left total, how do you get the right total without adding it up? What must you put back?
5. Show `running-totals`, then step through it. Once left is larger than right, can a later x still match?
6. Can the left total pass the right total and never equal it? Show `crossing`, then step through it.
7. At a pivot the two totals are the same size. Add them together. Which number did you count twice?
8. Show `pivot-square`, one part at a time. How many boxes are left once the extra column goes?
9. So which x is worth trying, if you know only the grand total?
10. What if no whole number fits? Show `root-check`, then step through it.

## Traps

- **Stopping when left passes right.** Ask: "Are the two totals equal at that x, or did they only pass each other?" Let them run `overshoot-trap`.
- **Leaving x out of the right total.** Ask which totals include x. Let them run `three`, where this returns 2, and `excluded-x-trap`, where it misses the pivot.
- **Returning the root without checking it.** For n = 10 the root of 55 rounds down to 7. Ask what 7 times 7 is. Let them run `example-2`.
- **Ending the loop before n.** For n = 1, the only x to try is n itself. Let them run `one-entry`.

## Prerequisites

- The sum of the integers from 1 through n is n times (n plus 1), divided by 2.
- Keeping a running total in a loop.
- A square root, rounded down.
