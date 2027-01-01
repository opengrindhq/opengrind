## Pattern

A running sum: carry one total through the list and check it after every entry.

## Key insight

The ant's position after a move is its last position plus that move. It is on the boundary exactly when that position is 0.

## Questions that lead there

1. Show `question`. After the first two moves, where is the ant?
2. How did you work that out? So what does a position come from?
3. How would you check every move with no cleverness at all? Show `add-again`, then step through it.
4. Compare two rows that are next to each other. What is new in the lower one?
5. So what is the least you need to remember between two moves?
6. Show `one-walk`, then step to the second move. Did the ant touch the boundary? Does this move count?
7. Step to the end. When in the loop do we check the position, before or after adding the move?
8. How many additions is that for 100 moves, compared with adding every walk again?

## Traps

- **Counting a move that passes over the boundary.** Ask: "Where is the ant when that move ends?" Let them run `jumps-over-boundary`.
- **Counting the start.** A count that begins at 1, or a check before the move is added, is wrong when the ant never returns. Let them run `one-move`.
- **Looking only for a move that undoes the one before it.** Several moves together can bring the ant back. Let them run `three-then-back`.
- **Stopping at the first return.** The ant can come back many times. Let them run `alternating-pairs`.

## Prerequisites

- A single loop over an array.
- Adding negative numbers.
