## Pattern

A sweep over the vertical lines that remembers the last point at each height, with a segment tree to find the latest point in a range of heights.

## Key insight

A right side has at most one possible left side: the last line where both of its heights were seen. The rectangle is empty exactly when every height strictly between was last seen before that line.

## Questions that lead there

1. Show `question`. Pick four corners you like. What else must you check before the area counts?
2. How would you do it with no cleverness at all? Show `check-rectangles`, then step through it. Why is the rectangle of area 50 red, although nothing is strictly inside it?
3. How many pairs of corners is that for 200,000 points?
4. Fix one right side, two points on the same vertical line. Can there be a third point between them on that line?
5. Look left from the bottom corner, along its height. You meet a point. Could the left side stand further back than that point?
6. So what must be true of the nearest points at the two heights?
7. Go through the lines from left to right. What would you remember, so that you never have to look back?
8. The two corners agree on a line. How can the same memory tell you whether a point is in between? Show `sweep`, then step through it. Before each step, ask whether the rectangle is empty.
9. There can be thousands of heights between the two corners. What could you keep ahead of time, so you don't read them all? Show `read-range`, then step through it.
10. A line is stored at its heights. Which circles change? Show `store-line`, then step through it.

## Traps

- **Forgetting the edges.** A point on an edge spoils the rectangle too. Let them run `border-blocks`.
- **Trying every two points on a line.** Ask what happens to a third point between them. Let them run `example-3`.
- **Taking the nearer or the further line when the two heights disagree.** Ask where the other point would be. Let them run `border-blocks`.
- **Not looking between the heights.** The corners can line up with a point in the middle. Let them run `centre-blocks`.
- **Allowing a point on the left line itself.** "Not before the left line" includes the line. Let them run `example-4`.
- **Refusing any point seen between the heights, however old.** One behind the left side does no harm. Let them run `two-boxes`.
- **Storing a line before checking its own pairs.** It then finds itself as its left side. Let them run `example-1`.
- **A 32-bit area.** The largest area needs 64 bits. Let them run `extremes-square`.

## Prerequisites

- Sorting points by x, then by y.
- A binary tree kept in a list, with the parent of place `p` at `p // 2`.
- The area of a rectangle from the coordinates of its corners.
