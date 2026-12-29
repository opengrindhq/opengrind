## Pattern

Counting in place of simulating: the order of the steps doesn't matter, so three counts are enough.

## Key insight

A left step and a right step undo each other, so the fixed steps alone finish as far from 0 as the difference of their counts. Every wildcard can go the way they lean and add one. On a tie, all the wildcards go the same way, either one.

## Questions that lead there

1. Show `question`. Which steps are already decided, and which are yours to choose?
2. How would you find the answer with no cleverness at all? Show `every-walk`, then step through it.
3. Two of those walks finish on the same point. What is different about them, and what is the same?
4. How many walks would fifty wildcards make?
5. Leave the wildcards out. What do a left step and a right step do together, even with other steps between them?
6. So where do the fixed steps alone finish? Show `pair-off`, then step through it up to the left step.
7. How much can one wildcard add to the distance, at most? Can every wildcard add that much at once?
8. Finish the steps of `pair-off`. Which boxes make up the answer?
9. What if there are as many left steps as right steps?

## Traps

- **Sending every wildcard right.** Ask which way the fixed steps lean. Let them run `left-then-wildcard`, and show the picture of a wildcard sent the wrong way.
- **Adding the wildcards to the larger count.** Ask where one left step and one right step leave the walker. Let them run `left-right-cancel`.
- **Leaving the wildcards out.** Ask what a walk of one wildcard can reach. Let them run `single-wildcard`.
- **Returning the finish and not the distance.** Ask how far a finish left of 0 is. Let them run `single-left`.

## Prerequisites

- Reading a string one character at a time.
- Counting with a few variables.
- The absolute value of a number.
