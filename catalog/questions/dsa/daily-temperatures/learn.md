## Pattern

Keep the days that are still waiting on a stack, and let each new day answer the ones it is warmer than.

## Key insight

A day still waiting has met no warmer day yet. So the waiting days never get warmer from oldest to newest, and the newest is the coldest. A new day checks the newest first and stops at the first one that isn't colder.

## Questions that lead there

1. Show `question`. How long does day 0 wait? How did you find out?
2. What is the simplest way to do that for every day? Show `scan-each-day`, then step through it.
3. Look at column 4 of the grid. How many days find day 4, each on its own?
4. If the temperatures never rise, how many looks is that for 100,000 days?
5. Turn it round. When day 4 arrives, which earlier days can it answer?
6. Days 0, 1 and 2 are all still waiting. Could day 1 be warmer than day 0? Why not?
7. So which waiting day should a new day check first, and when can it stop? Show `waiting-days`, then step through it.
8. Day 3 is as warm as day 2. What should happen?
9. How many times can one day go on the stack, and come off? Show `skipped-looks`, and ask why each cross is safe.
10. Which days are on the stack at the end, and what are their answers?

## Traps

- **Counting an equal day as warmer.** Ask: "Does an equal day end the wait?" Let them run `ties-trap`.
- **Looking only at tomorrow.** Ask what happens when the warmer day comes two days later. Let them run `next-day-trap`.
- **Storing only temperatures.** Ask how they would work out the gap. A day number gives the gap and the temperature.
- **Calling it quadratic.** There is a loop inside a loop. Ask how many days can come off the stack in the whole run.

## Prerequisites

- Using a stack: push, pop and look at the top.
- Walking an array while keeping something from earlier items.
