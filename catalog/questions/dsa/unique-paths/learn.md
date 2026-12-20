## Pattern

Count the routes into each cell by adding the counts of the cells one move before it. This is dynamic programming on a grid. A shortcut counts the orders of the moves directly.

## Key insight

Every route into a cell ends with a move down from the cell above or a move right from the cell to its left, never both. So a cell's count is the sum of those two counts, and each cell needs counting only once.

## Questions that lead there

1. Show `question`. How many moves does every route make? How many of them are downs?
2. Ask how many routes run from a cell to the finish. What can the first move be? So how does a cell's count follow from its neighbours'?
3. Show `every-route`, then step through it. Which cell is asked twice, and what happens under it each time? How many green boxes are there, and why do they match the answer?
4. How would the calls grow on a 16 by 16 grid? What would save the work?
5. Turn it around: what can the last move into a cell be? How many routes reach a cell on the top row, or the left column?
6. Show `table`, then step through it. Which two cells does each new cell read? Why are they always filled already?
7. Which counts does the table still need once a row is done? Show `one-row` and step through it. Why must the row be filled left to right?
8. Show `orders`. What is the same in every row, and what differs? So how many routes are there, as a choice of places?
9. How can that count be built one factor at a time, and why is each division exact?

## Traps

- **Starting the left column at zero.** Ask how many routes reach the cell one step down from the start. Let them run `forgotten-column`.
- **Trying every route.** Ask how many calls a grid 100 rows tall would make. Let them run `large-wide`.
- **Overflow before the division.** Ask how large the running count times the next factor can get. Let them run `large-balanced`.
- **Dividing before multiplying.** Ask whether `ways / i` is always a whole number on its own. Let them run `square-five`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- A function that calls itself, and where it stops.
- Choosing places: how many ways there are to pick 2 places out of 4.
