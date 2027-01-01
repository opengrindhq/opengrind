## Pattern

Simulation on a grid: start from the pieces, mark what each one attacks, and count the empty squares left without a mark.

## Key insight

One walk out from a piece settles every square on that line at once. The walk ends at the first piece or the edge. A square that is only marked never ends it.

## Questions that lead there

1. Show `question`. Which squares does the rook attack? What ends its line to the right?
2. How would you decide whether one empty square is safe? Show `square-by-square`, then step through it.
3. Look at the square to the right of the knight. Why doesn't the rook attack it?
4. The last square is on the rook's diagonal. Does that matter?
5. On a board of 1000 by 1000 with 1000 pieces, how many questions is that?
6. Squares in one column all ask the same rook, and repeat much the same walk. Where could you start instead?
7. What should stop a walk, and what shouldn't? Show `every-line`, then step through it.
8. What goes wrong if a walk ignores the other pieces? Show `passes-through`, then step through it.
9. How much walking can one piece cause? And 1000 pieces?

## Traps

- **Passing through a piece.** Ask: "What is between the rook and that square?" Let them run `rook-behind-knight`.
- **Stopping at a marked square.** Ask: "The knight attacks this square. Does that block the rook?" Let them run `example-4`.
- **Counting occupied squares.** Ask: "Can the king stand where a piece already is?" Let them run `rook-row`.
- **Jumping off the board.** Ask: "The knight is in a corner. Where do its eight jumps land?" Let them run `knight-corner`.

## Prerequisites

- Reading and writing a grid by row and column.
- Walking in a straight line until something stops you, without leaving the grid.
- How the knight, rook, bishop and queen move.
