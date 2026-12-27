## Pattern

Adding up a score over every range where a value is the smallest. A monotonic stack finds the ranges, and prefix sums of prefix sums add them up.

## Key insight

A wizard stays the weakest until the run meets its stop on either side. Any start it can use goes with any end, so its runs form a block. A run's sum is one running total minus another. So the block's sums need each end's total once per start, and each start's total once per end.

## Questions that lead there

1. Show `question`. How many runs does this row have, and what does each one score?
2. How would you add up the scores with no cleverness at all? Show `every-run`, then step through it.
3. How many runs is that for 100,000 wizards?
4. Look at the finished grid of weakest strengths. What shape do the cells holding 2 make, and why?
5. For one wizard, what stops the run from growing while that wizard stays the weakest?
6. Someone weaker arrives. What does that settle for the wizards still waiting? Show `stops`, then step through it.
7. Two equal wizards are the weakest in one run. Who should count it?
8. Now one whole block. How do you get the sum of a run from running totals? Show `block-sum`, then step through it.
9. In that block, how many times is each blue total added, and each orange one taken away?
10. A block may be huge. How do you add up neighbouring running totals in one go? Show `slice-sums`, then step through it.
11. Put it together. What does each wizard add? Show `add-blocks`, then step through it.
12. How do you know no cell is missed or tinted twice?

## Traps

- **Counting ties twice.** Both stops look for someone strictly weaker. Ask who counts a run with two equal weakest wizards. Let them run `three-equal`: it gives 320 where 160 is right.
- **Dropping ties.** Both stops accept an equal wizard, so nobody counts that run. Let them run `two-equal-low`: it gives 2 where 4 is right.
- **Multiplying by the sum of the whole reach.** The runs inside have different sums. Ask what the shortest one adds up to. Let them run `example-1`: strength times the number of runs times the whole sum gives 10, not 8.
- **Forgetting how often each total counts.** Taking the start totals from the end totals just once leaves out the two counts. Let them run `example-2`: it gives 34 where 43 is right.
- **A negative remainder.** Outside Python, a later remainder can be smaller than an earlier one, so the difference is below zero. Let them run `huge-around-weak`.
- **A product that is too big.** With 32-bit integers, `two-huge` already goes wrong. In JavaScript, plain numbers lose digits in the last product. Let them run `max-all-huge`.

## Prerequisites

- Running totals, and the sum of a range as one subtraction.
- A stack, and why each item is pushed and popped at most once.
- Working modulo a number.
