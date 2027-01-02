## Pattern

Choose two items that fix the answer, look the rest up in a hash set, then check that nothing else blocks it.

## Key insight

A lower-left and an upper-right corner fix the whole box. The other two corners have only one place each, so two lookups find them. Then one pass over the points tells you whether any of them blocks the box.

## Questions that lead there

1. Show `question`. Pick four points that make a box. What else must you check before its area counts?
2. How would you do it with no cleverness at all? How many groups of four do ten points make?
3. Suppose I give you only two corners. Which two would tell you where the whole box is?
4. Where are the other two corners then, in terms of `x1`, `y1`, `x2` and `y2`?
5. How do you find out whether a point is there, without reading the whole list?
6. Show `two-corners`, then step through it. Before the last two stages, ask where the corner would be and whether a point is there.
7. Suppose all four corners are there. Are you done? Does a point on an edge block the box? What about the four corners?
8. Which comparison keeps the edges in and the corners out?
9. Show `every-box`, then step through it. Before each step, ask whether anything blocks the box. Why does the largest one not win?
10. Could any box be missed? Could one be met twice?
11. What if the code only looked strictly inside? Show `edge-ignored`, then step through it.

## Traps

- **Looking only strictly inside the box.** Ask: "Where exactly is this point, inside or on an edge?" Let them run `edge-point-skipped`.
- **Letting the corners block their own box.** Then no box ever counts. Let them run `plain-box`.
- **Looking up only the upper-left corner.** Ask: "Is there really a point at the lower-right one?" Let them run `point-on-edge`.
- **Letting pairs that line up through.** With the same x or the same y, the two lookups find the pair itself, and an area of 0 counts. Let them run `one-point`.
- **Starting the best area at 0.** Ask: "What comes back when no box counts?" Let them run `point-on-edge`.
- **Taking points in the order given.** The first point of a pair is not always the lower-left one. Let them run `decreasing-x`.

## Prerequisites

- Hash sets: asking whether an item is present.
- Going through every pair with two loops.
- The area of a box from the coordinates of two corners.
