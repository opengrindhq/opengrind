## Pattern

Try every set of three once, with an area formula that needs only the coordinates.

## Key insight

Two steps from one corner give the area: half the size of `dx1 × dy2 − dx2 × dy1`. The order of the corners changes only the sign, so each set of three needs measuring once.

## Questions that lead there

1. Show `question`. How many points make a triangle, and which ones may we choose?
2. How would you find the largest one with no cleverness at all?
3. Show the first stage of `box`. No side is flat. What do we still know from the coordinates?
4. Draw a box around the triangle. Which pieces are left empty, and why are they easy to measure? Show the next stage.
5. What is left for the triangle? Show the last stage, and compare it with the sum made from the two steps.
6. What happens to that sum if we pick the same corners in another order? Show `every-order`, then step through it.
7. How many times did we measure that one triangle? How many were needed?
8. How can the loops reach each set of three in only one order?
9. Show `each-once`, then step through it. Which sum belongs to the largest triangle?
10. How many sets of three do 50 points make? Is that fast enough?

## Traps

- **Keeping the sign.** Ask: "What is the sum when the corners go round clockwise?" Let them run `signed-area-trap`.
- **Halving with integer division.** Ask what half of 29 is. Let them run `example-2`.
- **Starting every loop from the first point.** The answer is still right, but each triangle is measured six times. Ask how many picks four points give, and how many triangles.
- **Looking for something cleverer.** Ask them to count the triangles for 50 points before they try.

## Prerequisites

- Nested loops over a list.
- The area of a triangle with a square corner: half of a box.
- Points on a plane, with negative coordinates.
