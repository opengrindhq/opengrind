## Pattern

A grid where each cell's value depends only on its position, so every cell can be filled on its own.

## Key insight

A cell's position gives both distances with two subtractions: `abs(i - mid)` rows to the middle row and `abs(j - mid)` columns to the middle column. The smaller one decides the cell, plus 1. So the middle row and the middle column are all 1, and values grow towards the corners.

## Questions that lead there

1. How many rows and columns does the grid have for n = 3, and where is its middle? Show `question`.
2. Take the green cell in `question`. How far is it from the middle row, and how far from the middle column?
3. How could you count those distances by walking, and how many steps would that take for every cell of a large grid?
4. What do the cell's row and column numbers already tell you, so that no walk is needed?
5. Which of the two distances decides the top middle cell? Show `row-by-row`, then step through it, asking for each row before it is filled.
6. Why do row 0 and the last row come out the same?
7. What grid would the larger distance give? Let them say, then show `smaller-or-larger`.
8. What is the largest value for n = 10, and does it fit in one digit? Show `ten-in-one-cell`.

## Traps

- **Taking the larger distance.** The middle row is no longer all 1. Let them run `example-1`, then look at the middle row of the wrong grid.
- **Forgetting the plus one.** The centre should hold 1, not 0. Let them run `single-cell`.
- **Measuring from the nearest edge.** That puts the 1s round the outside and the largest value in the centre. Let them run `n-five`.
- **Using n as the middle.** Counting from 0, the middle is n - 1. Let them run `single-cell`, where the only cell is the middle.
- **Expecting every value to be one digit.** From n = 10 on, the corners take two digits. Let them run `n-ten`, then read the start of the top row.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Absolute values and the minimum of two numbers.
