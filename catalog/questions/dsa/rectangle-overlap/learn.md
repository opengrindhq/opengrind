## Pattern

Split the plane into two separate questions, one for each axis, and combine the answers.

## Key insight

Two rectangles share positive area exactly when their spans overlap by a positive length on the x-axis and also on the y-axis. Two spans overlap by a positive length when each starts strictly before the other ends. That gives four strict comparisons, and no area or intersection needs to be built.

## Questions that lead there

1. What does it mean for two spans on a line to overlap by some length?
2. If one span is entirely left of the other, what is true about their ends?
3. How do you say "neither span is entirely to one side of the other" in terms of ends?
4. Why does the test have to be strict? What happens when two spans only share an end point?
5. Do the same check on the y-axis. Why do you need both checks?

## Traps

- **Counting edge touching as overlap.** Ask: "Is a shared edge a region with positive area?" Let them run `edge-touch`.
- **Missing a cross.** Ask: "Can two rectangles overlap if no corner of one lies inside the other?" Let them run `cross-shape`.
- **Corners at the limit.** Ask: "What happens at the largest coordinates when two rectangles only touch at a corner?" Let them run `limit-corner-touch`.

## Prerequisites

- Comparing numbers on a line.
- Reasoning about open and closed intervals, at least informally.
