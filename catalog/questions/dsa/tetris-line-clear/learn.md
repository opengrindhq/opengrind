## Pattern

Try every choice when there are few of them, and make each try cheap by working out column heights and row counts first.

## Key insight

The piece moves as one, so the first cell to touch stops all four. Each cell allows the bottom of the piece no lower than the height of its column minus how far up the cell is. The largest of those four numbers is the landing row.

## Questions that lead there

1. Show `question`. Where would you drop this piece, and which way up?
2. What do you get to choose in one drop? How many different drops is that at most?
3. How would you store the piece so that turning it is a small sum? Where does a cell at `(up, right)` go after a quarter turn to the left?
4. Show `turning`, then step through it. Why does the piece need to slide back after the turn?
5. Now fix one turn and one left column. What stops the piece from falling?
6. What do you need to know about a column of the board? Does a covered gap matter?
7. Show `landing` up to the first turn. What does each cell's number mean, and why does the largest one win?
8. Step to the second turn. Which cells touch first? Are they the lowest ones?
9. The piece has landed. Which rows can be full now, and how can you tell without reading the whole row?
10. Show `every-drop`, then step through it. Which line and column hold the answer?
11. What does the cost depend on? Does a taller board make one drop slower?

## Traps

- **Never turning the piece.** Ask: "Which way up does an I fit a gap one cell wide?" Let them run `four-rows-left-gap`.
- **Looking only at the lowest cells of the piece.** Ask: "Could a higher cell touch first?" Let them run `example-4`.
- **Flipping the piece instead of turning it.** Without the minus sign, the J becomes an L. Let them run `example-4`.
- **Using the first empty cell as the height of a column.** Ask: "Can a falling piece get under a filled cell?" Let them run `buried-hole`.
- **Stopping one left column too early.** Ask: "How many left columns are there for a piece two cells wide?" Let them run `two-rows-right-gap`.
- **Checking only the bottom row of the piece.** Ask: "How many rows can an upright I fill?" Let them run `example-2`.

## Prerequisites

- Grids, and naming a cell by its row and column.
- Taking a largest value over a few candidates.
