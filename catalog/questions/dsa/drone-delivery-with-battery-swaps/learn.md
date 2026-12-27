## Pattern

Breadth-first search where a state is more than a position: the cell, the battery left and the vouchers left. Steps that cost nothing go to the front of the queue.

## Key insight

The same cell with more battery is a different situation, because it can lead further. So visit each combination of cell, battery and vouchers once, not each cell once. Spending a voucher takes no move, so its state joins the front of the queue, and the queue stays in order of moves.

## Questions that lead there

1. Show `question`. Which of the three actions counts as a move: going to the next cell, filling up at a kiosk, or spending a voucher?
2. With an endless battery, how would you find the fewest moves?
3. Now carry the battery along, and still visit each cell once. Show `one-visit`, then step through it.
4. The kiosk leads back to the cell above it. How does this arrival differ from the first one, and which one did the search keep?
5. So what must the search remember besides the cell?
6. Give each cell a square for every battery level. Which way in the table does a move go, and where does the kiosk lead? Show `battery-squares`, then step through it.
7. The customer comes off the queue. Why can't a shorter route turn up later?
8. Now the drone has a voucher. What changes when it is spent, and what stays the same?
9. Some squares waiting already took more moves. Where in the queue does the voucher step belong? Show `free-voucher`, then step through it.
10. How many squares are there on a 30 by 30 grid with a battery of 40 and 4 vouchers?

## Traps

- **Visiting each cell once.** Ask which arrival above the kiosk can still finish. Let them run `example-4`.
- **Never spending a voucher.** Ask what the drone can still do on an open cell with an empty battery. Let them run `voucher-trap`.
- **Counting a voucher as a move.** Ask how many cells the drone entered. Let them run `voucher-both-ways`.
- **Putting the voucher step at the back.** The count is right, but the queue is out of order. Ask who is taken off first. Let them run `voucher-order-trap`.
- **Treating a kiosk as an ordinary cell.** Ask what the battery reads just after entering one. Let them run `kiosk-midway`.

## Prerequisites

- Breadth-first search with a queue, and why the first arrival takes the fewest moves.
- Checking that a neighbour is inside the grid and not a wall.
- Using several values together as one key, or turning them into one array index.
