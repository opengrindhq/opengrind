## Pattern

Fix two points as a side, work out the corners they need, and look those corners up in a hash set.

## Key insight

One side, and a choice of which way to turn, leave one place for each of the other two corners. So we look up two places and never search for them.

## Questions that lead there

1. Show `question`. Can you see a square? Do its sides run along the axes?
2. How could you test four points with distances alone? Show `every-four`, then step through it.
3. How many groups of four is that for 500 points?
4. Suppose two of the corners are already chosen, and they make a side. How much freedom is left? Show `one-side` up to the side.
5. A side goes 2 right and 1 up. How does the next side go, if you turn left? Now show the corners.
6. For a step of `(dx, dy)`, what is the turned step? Try `(2, 0)` and `(0, 2)` to check the signs.
7. How do you ask whether a place holds a point, without reading the whole list?
8. Now try every walk from one point to another. Show `walks`, then step through it.
9. Which walks found the square, and which did not? What happens when a side is walked the other way?
10. So how many times is each square counted?

## Traps

- **Forgetting to divide by four.** `example-1` gives 4, not 1. Ask which walks found the square.
- **Counting only upright squares.** Let them run `diamond-negative`, where the one square is tilted.
- **Looking up one corner only.** Let them run `lattice-minus-centre`. Ask which three points passed for a square.
- **Pairing a point with itself.** Its step is `(0, 0)`, so both corners are the point itself. Let them run `near-square`, which has no square but gives 1.
- **Turning both ways and still dividing by four.** Each square is then found eight times. `example-1` gives 2.

## Prerequisites

- Points on a plane, and the step from one to another as `(dx, dy)`.
- A hash set, with a pair of coordinates as one item.
