## Pattern

A single pass that carries one running count: it grows on a 1 and goes back to zero on a 0.

## Key insight

The run ending at this box is the run ending at the box before, plus one. A 0 makes it zero. So one count and one best are enough, and no box is read twice.

## Questions that lead there

1. Show `question`. Which 1s count together, and which don't?
2. How would you find the longest run with no cleverness at all? Show `every-start`, then step through it.
3. Look down the last column of that grid. How many walks read the same box?
4. How many reads is that for a list of 100,000 ones?
5. Can a walk that starts in the middle of a run ever be the longest? Why not?
6. Say the run ending at the box before has length 4. This box is a 1. How long is the run ending here? What if this box is a 0?
7. So what do you need to remember, and what can you forget? Show `one-pass`, then step through it.
8. When should you compare the current run with the best one?
9. What happens if the list ends while a run is still going? Show `late-record`, then step through it.

## Traps

- **Adding up all the 1s.** Ask: "Are two separate groups of 1s one run?" Let them run `mixed-trap`.
- **Comparing only at a 0.** Ask: "Which 0 ends the last run here?" Let them run `trailing-run`.
- **Resetting the best too.** Ask: "The longest run came first. Who remembers it now?" Let them run `long-first`.
- **Restarting from every position.** Ask how long a list of all 1s takes that way. Let them run `large-all-ones`.

## Prerequisites

- Loops over a list, and keeping a running value.
- Comparing a value with the largest so far.
