## Flood each ship from its first cell

Scan the board. When you reach a ship cell you have not seen, count one battleship, then walk every ship cell connected to it side to side, using a stack and a grid of seen flags. The rule that ships never touch side to side means each connected group of ship cells is exactly one battleship, so no group is counted twice.

This is O(m·n) time, since each cell is pushed once, and O(m·n) space for the seen flags.

## Count the first cell of each ship

Scan the board in reading order. A ship cell that has no ship cell above it and no ship cell to its left must be the first cell of its battleship. A battleship runs across or down from that cell, so every other cell of the ship has a ship cell above it or to its left. Count the first cells and nothing else.

This is O(m·n) time and O(1) extra space, and the board is never changed. It answers the follow-up as well.

On the first example, a 3-by-4 board:

| Cell (row, column) | Ship above? | Ship to the left? | Counted |
|---|---|---|---|
| (0, 0) | no | no | yes: the top row's ship starts here |
| (0, 1) | no | yes | no |
| (0, 2) | no | yes | no |
| (1, 3) | no | no | yes: a ship of one cell |
| (2, 0) | no | no | yes: a ship of one cell |

The count is 3.
