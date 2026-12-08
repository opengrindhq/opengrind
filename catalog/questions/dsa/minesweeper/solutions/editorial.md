## Open cells from a queue

Start a queue with the clicked cell. Take a cell off the queue. If it is no longer `E`, skip it, because a blank opened earlier already handled it. Otherwise, count the mines among its eight neighbours. If the count is above zero, write the digit and stop there. If it is zero, write `B` and add every unrevealed `E` neighbour to the queue. A clicked mine just becomes `X`.

Each cell is opened once and looked at once, so the time is O(m n) and the extra space for the queue is O(m n). At 50 by 50 this is small.

A recursive version is shorter, but it nests one call per cell along a chain of blanks. On an open board that chain can run deeper than Python allows, so the queue is the safer choice.

On example 1, with the click at the bottom right of a 3 by 3 board that has a mine at the top middle:

1. Take `(2,2)`. It touches no mine, so it becomes `B`. Add `(1,1)`, `(1,2)` and `(2,1)`.
2. Take `(1,1)`. It touches the mine at the top middle, so it becomes `1`.
3. Take `(1,2)`. It touches the same mine, so it becomes `1`.
4. Take `(2,1)`. It touches no mine, so it becomes `B`. Add `(1,0)` and `(2,0)`.
5. Take `(1,0)`. It touches the mine diagonally, so it becomes `1`.
6. Take `(2,0)`. It touches no mine and no new cell, so it becomes `B`.

The top corners never join the queue, so they stay `E`.
