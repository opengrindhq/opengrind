## Pattern

Test a shape by its lengths: measure every pair of points, sort the squared lengths, and check that they fit.

## Key insight

The six lengths between four points are enough to spot a square, whatever order the points come in. In a square, the four shortest squared lengths are equal, and the two longest are both twice that.

## Questions that lead there

1. Show `question`. Is this a square? How would you prove it to somebody who can't see the drawing?
2. The points come in no order. How many pairs can you make from four points?
3. In a square, which of those pairs are sides, and what are the others?
4. How do you get the length of a pair from its coordinates? What do you gain by leaving out the square root?
5. Show `six-pairs`, then step through it. Before each step, ask whether the new pair will be long or short.
6. If you put the six lengths in order, where do the sides land?
7. Two sides meet at a right angle. What is the squared length of the diagonal across them?
8. Show `check-lengths`, then step through it. Which step proves the right angles?
9. Can a shape have four equal sides and still not be a square? Show `rhombus`, then step through it.
10. What do the six lengths look like when all four points are the same?

## Traps

- **Checking the four sides only.** Ask: "Can four equal sides lean?" Let them run `leaning-rhombus`.
- **Allowing a side of length 0.** Ask: "What is twice zero?" Let them run `all-same-point`.
- **Taking the order given as the order round the shape.** Ask: "Is the second point next to the first?" Let them run `example-4`.
- **Expecting the sides to run along the axes.** Ask: "Does a tilted square count?" Let them run `tilted-square`.

## Prerequisites

- Distance between two points, from the difference in x and in y.
- In a right triangle, the squares of the two short sides add up to the square of the long one.
- Sorting a short list.
