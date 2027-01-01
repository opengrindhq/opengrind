## Pattern

Spread through a grid from its edge, with one search that has many starts, and count what it gets to.

## Key insight

Every coin you can collect is joined to the edge by a chain of side-by-side coins. So one search that starts from all the edge coins together collects exactly those coins, and looks at each one once.

## Questions that lead there

1. Put up `question`. Which coins can you collect before you have any other coin?
2. The coin at row 2, column 1 touches the coin at row 3, column 0 at a corner. Does that help you collect it?
3. Can you tell whether a coin can be collected by looking only at its four sides?
4. How would you check one coin for certain? Put up `each-coin` and step through it.
5. Look at the searches that start on the right-hand chain. What do they walk again and again? What would a grid full of coins with an empty edge do to this?
6. Where does every successful search end? Could you begin there instead?
7. Put up `spread`. Before each step, ask which coin will join the queue, and why it is allowed to.
8. The queue is empty. How do you know that no coin left in the grid can be collected?
9. Why is no coin counted twice?

## Traps

- **Stopping after the edge coins and their neighbours.** Ask: "You just collected that inner coin. What does it let you collect?" Let them run `interior-chain`.
- **Stepping across corners.** Ask whether a corner counts as next to. Let them run `diagonal`.
- **Counting every coin in the grid.** Ask whether a group with empty cells all round it can be started. Let them run `interior-island`.
- **Checking only the first row and first column.** Ask which cells make up the whole edge. Let them run `two-blobs`.
- **Marking a coin only when it is taken off the queue.** Ask what happens when two waiting coins touch the same new coin. Let them run `full-3x3`.

## Prerequisites

- The four side neighbours of a grid cell, and checking that a cell is inside the grid.
- A search with a queue that never adds a cell twice.
