## Pattern

Dynamic programming over moves and cells: keep how many paths stand on each cell, and work out the numbers after each move from the ones before it.

## Key insight

Paths that stand on the same cell after the same number of moves have the same moves ahead of them. So keep one number per cell and forget the paths. A path that leaves the grid is added to the answer once and dropped.

## Questions that lead there

1. Show `question`. Which first moves take the ball off the grid? What happens to the paths that stay on?
2. How could you count every path with no cleverness? Show `every-path`, then step through it. At each box, how many moves leave at once, and how many paths leave later?
3. How many paths could there be with 50 moves?
4. Look at the last step of the tree. Which boxes ask the same question? Would anything after that point differ between them?
5. So what is the least you must remember about each cell?
6. Show `spread` at its start. No move is made yet. What does each cell hold?
7. Step through the first move. Where does the one path go, and where does it end?
8. Step on. Three cells send paths to the same cell. What do you do with them?
9. The last move is made, and some paths are still on the grid. Do they count?

## Traps

- **Adding only the exits of the last move.** Ask: "Can a path leave before its moves run out?" Let them run `one-cell-spare-moves`.
- **Stopping one move early.** Ask: "Is the last move ever made?" Let them run `strip-last-move`.
- **Writing into the grid being read.** Ask: "Could a path move twice in one move?" Let them run `example-4`.
- **Following every path on a big grid.** Ask: "How many times can the number of paths grow with each move?" Let them run `random-max`.
- **Taking no remainder.** Ask: "How large can one number get?" Let them run `overflow-middle`.

## Prerequisites

- Two-dimensional arrays, and a loop over the four neighbours of a cell.
- Recursion, for the version that follows every path.
- Keeping a running total modulo a fixed number.
