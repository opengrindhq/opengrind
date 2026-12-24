## Pattern

One scan of a grid that counts each object at a single cell, found by checking only the neighbours the scan has already passed.

## Key insight

A battleship is one straight line, so it has exactly one cell with no ship cell above it and none to its left: the cell where it starts. Every other cell has the ship's previous cell in one of those two places. Counting only the starts counts each ship once, with no marks to store.

## Questions that lead there

1. Show `question`. How many battleships are there, and why aren't the two that meet at a corner one ship?
2. If you count every ship cell, how many times is a three-cell ship counted?
3. How could you remember that a ship was already counted? Show `flood`, then step through it.
4. What does the second grid cost on a board of 200 rows and 200 columns?
5. A ship is always a straight line. Which one of its cells could stand for the whole ship?
6. The scan is on a ship cell. Is looking to its left enough to know that the ship starts there? Show `left-only`, then step through it.
7. Which other neighbour has to be checked? Show `starts`, then step through it.
8. Why does every later cell of a ship fail one of the two checks?
9. What do you do in the top row and the first column?

## Traps

- **Checking only the cell to the left.** Ask: "A ship runs down a column. Which of its cells has a ship cell to its left?" Let them run `pair-down`.
- **Checking only the cell above.** Ask: "A ship runs across a row. Which of its cells has a ship cell above it?" Let them run `pair-across`.
- **Reading past the edge of the board.** In Python, `board[-1]` is the last row, so a start in the top row can be missed. Let them run `example-1`.
- **Joining ships that meet at a corner.** A flood that also steps diagonally joins two ships into one. Let them run `diagonal-pair`.

## Prerequisites

- Nested loops over a grid, with care at the first row and column.
- For the first approach only: following connected cells with a stack.
