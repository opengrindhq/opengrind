## Walk with a visited grid

Start at the top-left cell, facing right. Take the cell, mark it visited, then look at the next cell in the current direction. If that cell is outside the grid or already visited, turn clockwise first. Repeat until every cell has been taken.

The turn rule is all the spiral needs. The walk never has to know which lap it is on. Time is O(mn) and the visited grid takes O(mn) space.

## Walk one layer at a time

Keep four limits: the top row, bottom row, left column and right column that are still unvisited. Each lap walks four sides of the outer layer:

1. the top row, left to right, then move the top limit down;
2. the right column, top to bottom, then move the right limit left;
3. the bottom row, right to left, then move the bottom limit up;
4. the left column, bottom to top, then move the left limit right.

Sides 3 and 4 only run if a row or column is still left. That check is what stops a single row or column from being walked twice.

Walk through `[[1, 2], [3, 4], [5, 6]]`, which has 3 rows and 2 columns:

| Side | Walked | Limits after |
|---|---|---|
| Top row | 1, 2 | top 1, bottom 2, left 0, right 1 |
| Right column | 4, 6 | top 1, bottom 2, left 0, right 0 |
| Bottom row | 5 | top 1, bottom 1, left 0, right 0 |
| Left column | 3 | top 1, bottom 1, left 1, right 0 |

The limits now cross, so the walk stops. The answer is 1, 2, 4, 6, 5, 3.

Each cell is visited once, so the time is O(mn). Apart from the output, the space is O(1).
