## Pattern

A small, fixed set of candidates. Check every one, keep only the valid ones, and keep the best.

## Key insight

Four digits can fill the four slots of a clock time in at most 24 ways, so the search can cover every case. Each candidate is valid only if its hour is at most 23 and its minute is at most 59. The text of a time is written with two digits per part, so comparing the text gives the same order as comparing the clock.

## Questions that lead there

1. Which digits can go in the tens place of an hour, and what limit does that set?
2. How many ways are there to fill four slots with four different digits?
3. Once a candidate is written as a time, how do you know it is valid?
4. If you have every valid time, how do you pick the latest?
5. Why does comparing the text of two times give the same answer as comparing the clock?
6. What should you return when no candidate passes the checks?

## Traps

- **Putting the biggest digits first.** Ask: "Does the largest digit always belong in the hour?" Let them run `descending-trap`.
- **Allowing minute 60.** Ask: "What is the largest minute an hour can have?" Let them run `minute-trap`.
- **Dropping the leading zero.** Ask: "How would you print the time for midnight?" Let them run `zero-padding-trap`.

## Prerequisites

- Nested loops over small ranges.
- Formatting numbers with leading zeros.
- Comparing strings in order.
