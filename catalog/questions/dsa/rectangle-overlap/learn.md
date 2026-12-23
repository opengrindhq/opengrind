## Pattern

Test for the opposite. Overlapping has many shapes, but being apart has only four, so rule those out one direction at a time.

## Key insight

Two rectangles are apart only when one lies wholly left, right, below or above the other. If none of the four holds, they share a stretch across and a stretch up, and the block where the two meet is shared area.

## Questions that lead there

1. Show `question`. Which part of the plane is in both rectangles?
2. How would you spot an overlap in code? If they say "a corner inside the other", show `corners-tried`, then step through it.
3. How many different shapes can an overlap have? Now, how many ways can two rectangles be apart?
4. Show `rule-out` at its start. If orange is wholly to the left of blue, which two edges tell you that?
5. Step through `rule-out`. At each grey strip, ask whether orange fits wholly inside it.
6. After the left and right checks, what do the two rectangles share across? Is that enough to say they overlap?
7. After all four checks, why must there be a block with area?
8. What if orange starts exactly where blue ends? Show `touching`, then step to the right side.

## Traps

- **Counting a shared edge as overlap.** Ask: "How much area does a line have?" Let them run `edge-touch`.
- **Looking only for corners.** Ask: "Can two rectangles overlap with no corner of either inside the other?" Let them run `cross-shape`.
- **Checking one direction only.** Ask: "Two boxes are stacked with a gap between them. What does your check say?" Let them run `stacked-gap`.
- **Comparing left with left.** Ask which edge of the other rectangle orange has to stay clear of. Let them run `identical-boxes`, where the left edges are equal.

## Prerequisites

- Reading points on an x and y plane.
- Joining comparisons with "and".
