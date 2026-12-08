## Pattern

A referee for a game where a win is a full line. Track counts per line instead of checking the whole board.

## Key insight

A move can only finish a line it lies on. So if each line keeps a count of one player's marks, the move that makes a count reach n is the winning move, and every other line can be ignored.

## Questions that lead there

1. What makes a line a win for one player?
2. Which lines does a single move lie on?
3. If you scan the whole board on every move, how much work is that across a full game?
4. Is there a win that is not a row, a column or a diagonal?
5. Whose marks should a line count?

## Traps

- **Forgetting the diagonals.** A win can finish on a diagonal. Let them run `diagonal-win-3`.
- **Counting both players together.** A line only wins for one player. Let them run `mixed-players`.
- **A full board with no winner.** Ending with no win is a valid result. Let them run `full-draw`.

## Prerequisites

- Rows, columns and diagonals of a square grid.
- Counting with arrays: add one, compare with a target.
