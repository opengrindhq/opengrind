## Pattern

Bitmask enumeration: when there are few yes-or-no choices, try every set of them, with each set stored as one number.

## Key insight

A cell changes only if it is flipped an odd number of times. So the order of the presses doesn't matter, and pressing a cell twice does nothing. A plan is just a set of cells, and nine cells have only 512 sets.

## Questions that lead there

1. Show `question`. Press the top-left cell. Which cells change, and what does the grid hold now?
2. Would you press each 1 as you meet it? Show `press-each`, then step through it. What happened to cell 0?
3. A cell is flipped three times in all. What does it hold at the end? What about four times?
4. So does the order of the presses matter? What does pressing the same cell twice do?
5. Each of nine cells is pressed or not. How many plans is that?
6. How could one number say which cells a press flips? Show `effects`, then step through it. Why can 7 only mean cells 0, 1 and 2?
7. Two presses both flip cell 1. How do you combine their numbers so that cell 1 drops out?
8. When does a set of presses clear the grid? Show `try-sets`, then step through it. Why does pressing cells 1 and 2 work, when neither holds the 1?
9. When is the answer -1, and how does the code know?

## Traps

- **Pressing each 1 as the scan meets it.** Ask what the second press does to the first cell. Let them run `single-row`.
- **Never pressing a cell in the top row.** Clearing each row from the row below leaves the first row's own presses out. Ask what can clear a grid of one cell. Let them run `one-cell`.
- **Stopping at the first set that works.** Ask whether a later set could use fewer presses. Let them run `wide-several-answers`.
- **Letting a neighbour wrap to the far side.** In a list, index -1 is the last item, so a press can flip a cell it doesn't touch. Ask which cells the left end of a row of three flips. Let them run `single-row`.
- **Returning 0 when no set works.** Ask how a caller would tell that from a grid that is already clear. Let them run `stripe-no-answer`.

## Prerequisites

- Reading a grid by row and column, and staying inside its edges.
- Bits of a number, shifts, and what XOR does to two equal bits.
- Why nine yes-or-no choices make 512 combinations.
