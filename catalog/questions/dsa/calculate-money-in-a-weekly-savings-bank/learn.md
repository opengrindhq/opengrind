## Pattern

A growing sequence that resets its pattern every few steps, summed by splitting it into whole cycles and a leftover part.

## Key insight

Each full week has the same shape, and only its starting value changes from one week to the next. So you can write the total of all full weeks as one formula in the number of weeks. Only the leftover days need separate handling.

## Questions that lead there

1. Inside one week, how does the amount change from day to day?
2. What is the first amount of week two, compared with week one?
3. Does every full week have the same total, or does it change? How?
4. How many full weeks fit into 15 days, and how many days are left?
5. For the leftover days, what is their first amount?

## Traps

- **Restarting each week at 1.** Ask what the first day of week two should put in. Let them run `restart-trap`.
- **Forgetting the step up at the start of a week.** Ask what happens on day 8, the first day of week two. Let them run `week-boundary`.

## Prerequisites

- Summing a run of consecutive numbers.
- Integer division and remainders, to split days into weeks and leftover days.
- Recognising a formula that fits a repeating shape.
