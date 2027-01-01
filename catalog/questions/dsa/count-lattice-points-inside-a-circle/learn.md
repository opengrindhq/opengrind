## Pattern

Sweep the grid row by row. Turn each circle into one run of columns, mark the run's two ends, and read the row with a running sum.

## Key insight

In one row, a circle covers points that stand side by side. Two writes hold the whole run, and a running sum above zero means the point is covered.

## Questions that lead there

1. Show `question`. Which points do both circles hold, and how often should each count?
2. Why not count each circle's points and add the counts?
3. How do you test one point against one circle without a square root? Show `every-point`, then step through it.
4. Two circles hold each green point there. Why does the count go up by only one?
5. How many tests is that for 200 circles on a grid 201 points wide and 201 high?
6. Look at one row of `question`. What shape do circle A's points make in it?
7. You are 1 row from the centre of a circle with radius 2. How far can you go to each side? Show `runs`, then step through it.
8. Which two boxes change for one run, and why is the second one just past the end?
9. Walk the boxes from left to right and add them up. What does the sum tell you? Show `count-row`, then step through it.
10. What do you add to the count when the sum is 2?

## Traps

- **Adding up the circles' own counts.** Shared points count twice. Let them run `overlap-trap`.
- **Leaving out the edge.** Testing with `<` instead of `<=` loses the points exactly `r` away. Let them run `example-1`.
- **Comparing the squared distance with `r`.** It passes `example-3`, because 1² is 1. Let them run `example-1`.
- **Rounding the root to the nearest number.** The root of 3 becomes 2, and the run is too long. Let them run `example-1`.
- **Taking 1 away at the last point of the run.** That point is then left out. Let them run `example-1`.

## Prerequisites

- The distance between two points, and why comparing squares gives the same answer.
- A running sum over a list.
- Nested loops over a grid.
