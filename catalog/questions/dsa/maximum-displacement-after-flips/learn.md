## Pattern

Greedy choice toward each of two goals: push the end point as high as it goes, then as low as it goes, and compare.

## Key insight

Each flip moves the end point by exactly 2. Flip the letters that help while any are left. The flips still owed must go the wrong way.

## Questions that lead there

1. Show `question`. Where does this walk end before any flip? How did you work it out?
2. How would you find the answer with no cleverness at all? Show `every-choice`, then step through it.
3. Three of the walks end on the same point. What do they have in common?
4. So what do we need to know about the string, if not the order of its letters?
5. Turn one R into an S. How far does the end point move, and why isn't it 1?
6. We want the end point as high as possible. Which letters do we flip, and what if they run out?
7. Could the best end point be below 0? How would we find the lowest one?
8. Show `two-ends`, then step through it. Why does the pink side turn back after one flip?
9. Why can no other choice end farther away than both of these?
10. What if we had only pulled up? Show `up-only`, then step through it.

## Traps

- **Only pulling up.** Ask: "This walk already leans forward. What happens once both R are used?" Let them run `skewed-flip`.
- **Leaving out flips that don't help.** The count is exact. Ask how many flips they have really made, and let them run `all-forward-two-flips`.
- **Comparing positions, not distances.** The lowest end point can be negative. Ask how far −3 is from 0, and let them run `forced-backward-trap`.
- **Moving the end point by 1 for each flip.** One step back is lost and one step forward is gained. Let them run `example-1`.

## Prerequisites

- Counting letters in one pass over a string.
- Absolute value as a distance from 0.
