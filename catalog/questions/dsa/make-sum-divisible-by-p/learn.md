## Pattern

A running total from the front of the list, kept as a remainder, and a table of the latest start for each remainder.

## Key insight

The run to remove must be as far past a multiple of `p` as the total is. A run's sum is the running total at its end minus the one just before it. So each end wants one known remainder before its run, and the latest start with that remainder gives the shortest run.

## Questions that lead there

1. Show `question`. What do the values add up to, and how far is that past a multiple of 5?
2. How would you find the shortest run with no cleverness? Show `every-run`, then step through it.
3. How many runs is that for 100,000 values?
4. The total is 1 past a multiple of 5. What must be true of the sum of the run you take out? Does it have to be 1?
5. Keep a running total from the front of 4, 8, 3, 1. What remainder does it leave after each value?
6. The remainder at a run's end is 2. What must it have been just before the run, so that the run is 1 past a multiple of 5?
7. What if that subtraction goes below zero?
8. Two starts have the remainder you want. Which one gives the shorter run?
9. So what is worth writing down as you go? Show `latest-start`, then step through it.
10. At the last value, why does the top row not count, though its labels match?
11. What goes wrong if the table never moves a remainder? Show `first-start`, then step through it.

## Traps

- **Matching the exact sum.** Ask: "Must the run add up to the extra itself, or only be that far past a multiple of p?" Let them run `exact-trap`.
- **Keeping the first start.** Ask: "Two starts fit this end. Which one is nearer?" Let them run `first-index-trap`, then show the picture of the first start and step through it.
- **Removing everything.** Ask: "What is left if this run goes?" Let them run `whole-trap`.
- **A negative wanted remainder.** Ask: "The remainder is 0 and the extra is 1. What do you look up?" Let them run `below-zero-trap`. Python's remainder operator has no such trap.

## Prerequisites

- Arrays and a single pass over them.
- Division with a remainder.
- Looking a value up in a hash map.
