## Pattern

Flood a grid from its edge. Mark everything the flood reaches, and treat everything it misses as surrounded.

## Key insight

A region escapes only through a cell on the edge. So one flood that starts from every O on the edge marks every region that can escape. Any O with no mark is surrounded.

## Questions that lead there

1. Put up `question`. Why does the pair in column 3 change, when the O at row 1, column 2 touches it at a corner?
2. Can you tell whether an O is surrounded by looking only at its four neighbours?
3. What one fact about a region decides whether it is captured?
4. How would you check that for one O? Put up `each-cell` and step through it.
5. Look at the three searches in the top region. What work do they repeat? What would a long snake of O cells do to this?
6. Which O cells do you know are safe before any search?
7. If an O is safe, what can you say about an O beside it? Put up `flood`. Before each step, ask which cells will join.
8. The stack is empty. What do you know about each O with no mark?
9. How do you get from the marks to the answer? Put up `settle` and step through it.
10. How many times can one cell go on the stack?

## Traps

- **Checking the four sides of each O.** Ask: "Does an O with an O neighbour always escape?" Let them run `pair-trap`.
- **Forgetting an edge.** Ask: "Is the bottom row an edge too?" Let them run `bottom-edge-trap`.
- **Leaving the marks in the grid.** Ask what each marked cell should be at the end. Let them run `ring-touching-edge`.

## Prerequisites

- The four side neighbours of a grid cell, and checking that a cell is inside the grid.
- A search with a stack or a queue that never adds a cell twice.
