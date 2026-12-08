## Pattern

Counting walks on a small graph, where the count after each step depends only on the counts after the step before.

## Key insight

Three of the four vertices are interchangeable, so the state stays small. Two counts per step are enough: the walks at O, and the walks at one other vertex. Each step's pair is built from the previous pair.

## Questions that lead there

1. How many walks of n steps are there in total? What does that do to the idea of trying them all?
2. Which vertices differ from each other, if any?
3. If you know how many walks stand at X after k steps, how many reach O at step k plus 1?
4. How many reach X at step k plus 1? Count the ways in from O, Y and Z.
5. So which two numbers describe step k, and how does step k plus 1 follow from them?

## Traps

- **Trying every walk.** Ask how many branches there are at twenty steps. Let them run `twenty-steps`.
- **Overflow on 32-bit counts.** Ask how large the count at O gets at 22 steps. Let them run `twenty-two-steps`.
- **Rounding the closed formula.** Ask what the sign term does when the number of steps is even. Let them run `eight-steps`.
- **Leaving out the reduction.** Ask what the counts look like at fifty steps. Let them run `fifty-steps`.

## Prerequisites

- Counting by hand on a small graph.
- Modular arithmetic on running totals.
- Recursion, and why a tree of choices grows quickly.
