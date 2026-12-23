## Pattern

A monotonic stack that keeps a count with each entry. A new price takes in every run it covers, and each run becomes part of one entry.

## Key insight

If today's price is at least the newest run's price, today covers that whole run. Add its days to today's span in one step. No later price needs to look at that run again.

## Questions that lead there

1. Show `question`. What is the span of the last price, and which day stops it?
2. How would you find it with no cleverness? Show `scan-back`, then step through it.
3. Which days get counted by more than one call?
4. How many steps is that over 10,000 calls if prices never fall?
5. Day 4 has a price of 4 and a span of 3. What do you know about the prices on days 2 and 3?
6. A later price of 4 reaches day 4. Does it need to look at days 2 and 3?
7. So what two things must you remember about a run? Show `runs`, then step through it.
8. After today takes in some runs, where does it stop, and what goes on the stack?
9. How many times can one day go on the stack, and come off it?

## Traps

- **Comparing with yesterday only.** Ask what lies just before yesterday's run. Let them run `chain-breaks-yesterday-only`.
- **Stopping at an equal price.** Ask what "at most" says about a price equal to today's. Let them run `ties-break-streak`.
- **Counting back on every call.** Ask how many days a call looks at when prices keep rising. Let them run `rising-big`.
- **Putting today on with a span of 1.** Ask what the next higher price would add. Let them run `example-4`, where day 4 takes in day 3's run.

## Prerequisites

- Stacks: push, pop, and the top entry.
- Adding up work over all the calls, not one call at a time.
