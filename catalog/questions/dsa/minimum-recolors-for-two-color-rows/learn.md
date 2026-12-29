## Pattern

Count by position parity: split each row into the balls at even positions and the balls at odd positions, then choose one color for each group.

## Key insight

A finished row takes turns between two colors. So the even positions share one color, and the odd positions share a different one. The cost depends only on those two choices, and the counts of each group give it at once.

## Questions that lead there

1. Show `question`. Does recoloring one row ever change what another row needs?
2. Write down a finished row of five balls. What do balls 0, 2 and 4 have in common? And balls 1 and 3?
3. If you already knew the two colors and which one goes first, how would you count the recolors?
4. What would you have to count in each group, so that you never walk the row again? Show `two-groups`, then step through the upper row.
5. Step through the lower row. Both groups hold only one color, and it's the same one. Can both keep it?
6. So how should we choose the two colors? Show `pick-two`, then step to the third row. Before the step, ask which group should give up B, and why.
7. What happens in the last row, where no other color is there to keep?
8. Would it be enough to find the two most common colors in the whole row? Show `wrong-side`, then step through it.
9. How many pairs of colors are there, and does that number grow with the grid?

## Traps

- **Always putting the most common color first.** Ask where most of its balls sit. Let them run `most-common-trap`: this code returns 2, not 1.
- **Letting both groups take the same color.** Ask what the neighbors would look like. Let them run `one-color-row`: this mistake returns 0, not 3.
- **Always making the same group give way when one color leads both.** Ask what each group would keep instead. Let them run `twin-rows`: this returns 3, not 2, whichever group always gives way.
- **Trying only the colors the row already has.** Ask what the second color of a row of equal balls could be. Let them run `two-by-two-same`: there is no pair to try, so there is no answer.
- **Counting only equal neighbors.** Ask what a third color does to the row. Let them run `far-letters`: no neighbors match, but one ball still has to change.

## Prerequisites

- Counting letters with an array of 26 numbers.
- Telling even positions from odd ones with the remainder by 2.
