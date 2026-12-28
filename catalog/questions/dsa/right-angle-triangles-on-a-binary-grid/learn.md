## Pattern

Count by the corner. Fix the one cell that makes a triangle unique, count the choices for each of the other two cells, and multiply.

## Key insight

Every right triangle has exactly one corner, the cell with the right angle. Any other 1 in the corner's row can go with any other 1 in its column. So the corner needs only two numbers: how many ones share its row, and how many share its column.

## Questions that lead there

1. Show `question`. Which of the three cells is different from the other two, and why?
2. Can one triangle have two such cells? So what happens if we count triangles by that cell?
3. How would you list every triangle of one corner, with no cleverness? Show `every-triangle`, then step through it.
4. Some corners made no triangle. What was missing each time?
5. Look at one corner with two partners each way. Show `one-corner`. How many boxes does the table have, and could you know that without filling it in?
6. So what do you need to know about a row and a column: where the ones are, or how many?
7. How do you get those numbers for every row and column while reading each cell once? Show `count` and step through it.
8. Row 0 has three ones. How many row partners does a corner in row 0 have?
9. Show `multiply` and step through it. Where does the answer come from at the end?

## Traps

- **Leaving the corner in its own count.** Ask: "A 1 is alone in its column. How many column partners does it have?" Let them run `lonely-column-trap`.
- **Adding the two numbers instead of multiplying.** Ask: "There are two partners in the row and none in the column. Can you build a triangle?" Let them run `example-2`.
- **Using a 0 as the corner.** Ask what the two numbers are for a 0 in an empty row and an empty column. Let them run `empty-of-ones`.
- **Multiplying while still counting.** Ask what a later row can do to a column's count. Let them run `example-4`.
- **A 32-bit total in C++ or Java.** Ask how many triangles a full grid of 1000 by 1000 has. Let them run `large-all-ones`.

## Prerequisites

- Walking a grid with two nested loops, by row and column number from 0.
- Keeping counts in an array, one place for each row or column.
- Counting pairs: 2 choices and then 3 choices make 6 pairs.
