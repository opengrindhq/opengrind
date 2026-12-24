## Pattern

Keep a tally for each player on each line, and update only the lines the new mark sits on.

## Key insight

A move can only complete a line that runs through its own cell, and there are at most four of those. If we know how many cells of each line a player holds, the move wins exactly when one of those numbers reaches `n`.

## Questions that lead there

1. Show `question`. What does a player need to win? Which kinds of line are there?
2. How would you spot a win with no cleverness at all? Show `every-line`, then step through it.
3. A 3 by 3 board has 8 lines. How many does a board with `n` rows have? How many cells is that to read after each move?
4. Stop on the fourth move, at row 1, column 2. Which lines hold the new mark? Could any other line have just become full?
5. What is the largest number of lines one cell can sit on? How do you tell from `row` and `col` that a cell is on a diagonal?
6. For one of those lines, what is the least you must remember to know it is full? Do you need to know which cells are marked?
7. Two players can share a line. Whose marks should the number cover?
8. Show `tallies`, then step through it. Before each step, ask which numbers will go up.
9. Do we still need the board?

## Traps

- **Forgetting the diagonals.** Ask: "Can a player win without a full row or column?" Let them run `diagonal-win-3`.
- **One tally for both players.** Ask who wins a row that holds one mark from each. Let them run `mixed-players`.
- **Adding to a diagonal every time.** Only cells with `row == col` are on the main one, and only cells with `row + col == n - 1` on the other. The centre of an odd board is on both, so use two separate checks.
- **A full board with no winner.** Every call returns 0. Let them run the test `full-draw`.

## Prerequisites

- Rows, columns and diagonals of a square grid, numbered from 0.
- Arrays used for counting: add one, compare with a target.
