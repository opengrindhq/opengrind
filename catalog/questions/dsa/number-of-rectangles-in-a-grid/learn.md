## Pattern

Counting with combinations. A rectangle is fixed by a pair of horizontal edges and a pair of vertical edges, so the total is the product of two pair counts.

## Key insight

Whatever the bottom and top edges are, the same pairs of left and right edges work. So every pair of horizontal edges gives the same number of rectangles, and one multiplication replaces the loops.

## Questions that lead there

1. Show `question`. The blue cells are one rectangle and the orange cell is another. How would you be sure to count every rectangle once?
2. An edge is a line of the grid, and the border counts. How many horizontal edges does a grid of four rows have?
3. Which edges do you need to name to fix one rectangle? Show `every-rectangle`, then step through it.
4. How many rectangles would that visit on the largest grid?
5. Now take one size. In how many rows can a rectangle of height `h` start? Show `every-size`, then step through it.
6. How many sizes are there on the largest grid?
7. Go back to the edges. Fix a bottom and a top. Which pairs of left and right edges work? Now pick another bottom and top. What changes? Show `same-column`, then step through it.
8. So what is the total, given the two pair counts?
9. How many pairs can you pick from six edges, with no loop? Show `count-pairs` one table at a time.

## Traps

- **Counting only squares.** Ask whether two cells side by side are a rectangle. Let them run `tiny-strip`: the answer is 3, and counting squares gives 2.
- **Leaving out a border edge.** Ask how many horizontal edges a column of two cells has. Let them run `tall-strip`: with one edge too few each way the formula gives 0, not 3.
- **Losing the last place.** Ask in how many rows a height of 1 can start when there are seven rows. Let them run `seven-by-two`: without the `+ 1` down and across it gives 21, not 84.
- **A 32-bit total.** Ask how big the answer gets, and whether 32 bits can hold it. Let them run `thousand-square`.

## Prerequisites

- Loops inside loops, and how their steps multiply.
- Multiplying two counts when each choice of one goes with every choice of the other.
