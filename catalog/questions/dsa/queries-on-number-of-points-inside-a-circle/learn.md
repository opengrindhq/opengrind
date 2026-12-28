## Pattern

Checking every pair, with a distance test that stays in whole numbers.

## Key insight

A point is in a circle when dx × dx + dy × dy is at most r × r. No square root is needed, and with 500 points and 500 circles, every pair can be tested.

## Questions that lead there

1. Show `question`. Take circle A alone. What makes a point count for it?
2. You know the center and the point. Which two gaps can you work out straight away?
3. Show `one-point` with only the two gaps. Both are less than the radius. Is the point inside?
4. How long is the straight line from the center to the point? Show the line.
5. Do you need the length itself, or can you compare something easier? Show the last part of `one-point`.
6. What should happen when the two numbers are equal?
7. Circle A is counted. What does that tell you about circle B?
8. So how many tests are there in all? Show `every-pair`, then step through it.
9. At the largest input, how many tests is that? Is it fast enough?

## Traps

- **Leaving the edge out.** Less than, in place of at most, loses a point exactly on the edge. Let them run `border-counts`, then show edge-lost and step through it.
- **Checking each gap by itself.** That tests a square box, not the circle. Let them run `example-4`: circle A gets 4 when the answer is 3.
- **Comparing with the radius, not its square.** The left side is a square, so the right side must be one too. Let them run `grid-corners`.
- **Carrying the count over.** The count must go back to zero for each circle. Let them run `example-4`: the second answer becomes 5 when it should be 2.
- **Dropping repeated points.** Each copy counts. Let them run `three-copies`.

## Prerequisites

- A loop inside a loop.
- The Pythagorean theorem for a right triangle.
