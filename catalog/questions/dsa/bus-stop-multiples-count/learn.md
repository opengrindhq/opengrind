## Pattern

A sieve: settle the numbers from small to large, and let each one update its own multiples.

## Key insight

When we reach a stop, every smaller stop has already taken its buses away. So what is left started here. It is final, and can be taken away from this stop's later multiples.

## Questions that lead there

1. Show `question`. Which stops does a bus from stop 2 reach? And one from stop 1?
2. Stop 1 has 2 buses. Could any of them have started somewhere else?
3. Stop 4 has 6 buses. Which stops could they have started at?
4. How would you work out each stop with no cleverness? Show `by-column`, then step through it.
5. How many of the shaded cells were dots? What happens to that waste with 100,000 stops?
6. You know how many buses start at stop 2. Can you list the stops they reach without searching?
7. So what can you do for those stops as soon as stop 2 is settled? Show `by-row`, then step through it.
8. When you reach a stop, why can its leftover number never change again?
9. Stop 1 has about `n` multiples, stop 2 about half as many. Roughly what does it all add up to?

## Traps

- **Looking only at the stop before.** Ask whether a bus from stop 2 reaches stop 3. Let them run `sparse-stops`, where the gap at stop 3 is -2.
- **Taking away the original number instead of the leftover.** The buses from stop 1 are then removed twice at stop 4. Let them run `all-ones`.
- **Starting at the stop itself.** Its count is taken away from itself, and every answer is 0. Let them run `two-stops`.
- **Going from the last stop to the first.** The leftovers are not final yet when they are used. Let them run `rising-counts`.

## Prerequisites

- Arrays, and moving between a stop's number and its index.
- Multiples and divisors.
- A loop that moves forward by more than one.
