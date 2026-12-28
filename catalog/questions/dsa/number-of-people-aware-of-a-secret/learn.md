## Pattern

Dynamic programming over the days, with prefix sums, so each day's sum over a window of earlier days is one subtraction.

## Key insight

Everyone who hears the secret on the same day acts the same, so one number per day is enough. The people who tell today are those who heard it at least `delay` days ago, less those who heard it at least `forget` days ago. Both are counts of everyone so far, up to an earlier day.

## Questions that lead there

1. Show `question`. On which days does A tell someone? Who still holds the secret when the last day ends?
2. The crowd can double every day. Do we need to follow each person? What do two people who hear it on the same day have in common?
3. So what one number would you store for each day? Show `add-groups`, then step through the first two days.
4. On day 5, which groups tell? How do their sizes give the size of the new group? Step on.
5. On day 6, why is the first group no longer blue? Step to the end. Which groups make the answer, and why does the waiting group count?
6. Look along one row of the grid. How many times is the same size added?
7. On day 6, how many people heard it at least 2 days ago? How many of those have forgotten? What is left?
8. What count would you keep so that both numbers are ready to read? Show `ready-less-forgotten`, then step through it.
9. How does the same subtraction give the answer after the last day?

## Traps

- **Telling on the day they forget.** Ask: "A hears it on day 1 and forgets on day 3. Does A tell anyone on day 3?" Let them run `minimal-chain`, where the mistake gives 3, not 2.
- **Returning everyone who ever heard it.** Ask: "Who has forgotten by the end of the last day?" Let them run `example-1`, where five people heard it and only two still hold it.
- **Counting people who forget on the last day.** Ask: "In the second example B hears it on day 3 and forgets on day 6, the last day. Does B count?" Let them run `example-2`, where the mistake gives 2, not 1.
- **Going below zero after the modulo.** Ask: "Both counts are remainders. Is the later one always the larger?" In C++, Java or JavaScript, let them run `large-short-memory`, where a missing add-back returns a negative number. Python's remainder is never negative here.

## Prerequisites

- Filling a list from left to right, where each value uses earlier ones.
- Prefix sums: the sum of a range as the difference of two totals.
- Remainders, and what a language does with a negative one.
