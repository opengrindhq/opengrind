## Pattern

Interval dynamic programming. Fix the two walls of a stretch, choose the balloon that bursts last between them, and build long stretches from short ones.

## Key insight

The first burst makes its two sides neighbours, so they can't be worked out apart. The last burst keeps its two sides apart until both are gone. So each side is a shorter stretch of its own, and the last balloon pays its number times the two walls.

## Questions that lead there

1. Show `question`. Which balloons decide what the middle one pays? Does that change later?
2. How would you find the best order with no cleverness at all? Show `every-order`, then step through it.
3. Both first bursts pay the same there. Why are the totals different?
4. How many orders do ten balloons have? And 300?
5. Show `first-or-last` with only the rows. If the middle balloon bursts first, what happens to its two sides? Now show that stage.
6. If it bursts last instead, can its two sides ever meet? Show the last stage.
7. When the last balloon goes, what is beside it?
8. Take any two walls. If you know the best for every shorter stretch, how do you find the best between these two?
9. Which stretches can you solve first? Show `stretches`, then step through it. Before each step, ask which two cells will be read.
10. Which cell holds the answer, and why is every cell it needs already filled?

## Traps

- **Bursting the biggest payout now.** Ask whether a burst that pays nothing could make a later one bigger. Try `example-3`, then let them run `trap-greedy-now`.
- **Using the original neighbours.** Ask who is beside a balloon at the moment it bursts, once the others in its stretch have gone. Let them run `trap-original-neighbours`.
- **Splitting on the first burst.** Ask which walls the two sides have after it. They have each other, so they aren't separate questions.
- **Forgetting the ends.** Ask what a missing side counts as. Let them run `single-balloon`.
- **Filling the table row by row from the top.** Ask what the top right cell needs. The rows below it must be there first, so go from short stretches to long.

## Prerequisites

- Filling a table from small cases to large ones.
- Two-dimensional arrays indexed by a start and an end.
- Recursion that tries every choice.
