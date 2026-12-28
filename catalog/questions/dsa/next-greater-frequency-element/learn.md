## Pattern

Count every value, then go from right to left with a stack of the positions that can still be an answer. The nearest one is on top.

## Key insight

A position is ruled out once a nearer one has a count at least as high. Everyone further left meets the nearer one first, so they never need the one behind it. The counts left on the stack rise from top to bottom, and the first higher count is on top once the lower and equal ones are off.

## Questions that lead there

1. Show `question`. The orange value appears twice. Why is the next copy of it not the answer?
2. What do you need to know about the whole list before you can answer even one position?
3. Now turn each value into a bar as high as its count. Show `scan-each`, up to its start. What are we looking for, in terms of bars?
4. Step through `scan-each`. Which positions look at everything on their right and find nothing?
5. If every value appears equally often, how many looks is that for 100,000 values?
6. Positions 1 and 2 have counts 3 and 2. Say a bar further left had count 1. Could position 2 ever be its answer? Why not?
7. What if the nearer bar is only equal, not taller? Is the one behind it still ruled out?
8. Which direction lets you rule positions out before anyone asks about them? Show `ruled-out`, then step through it, asking why each column can go.
9. Go back to position 3 in `ruled-out`. Look at the orange, green and blue bars, from left to right. What do you notice about their heights?
10. So which of them should a new position check first, and when can it stop? Show `stack-walk`, then step through it.
11. Why must a position read its answer before it goes on the stack?
12. How many times can one position go on, and come off, in the whole run?

## Traps

- **Comparing the values, not their counts.** Ask: "Is 10 better than 7 if 7 appears four times?" Let them run `falling-counts`.
- **Letting an equal count answer.** Ask what strictly greater means for two bars of the same height. Let them run `equal-counts-trap`.
- **Taking off only one position.** Ask: "The one under it is now on top. Have you checked it?" Let them run `single-pop-trap`.
- **Going on the stack before reading the answer.** Ask who is on top at that moment. Let them run `pair-distinct`.
- **A count table that is too small.** Ask what the largest value can be. Let them run `limit-values`.
- **Calling it quadratic.** There is a loop inside a loop. Ask how many positions can come off in the whole run.

## Prerequisites

- Counting values with a hash map.
- Using a stack: push, pop and look at the top.
