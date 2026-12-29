## Pattern

Dynamic programming on a grid: each cell keeps a count for each diagonal direction, built from its neighbour's count. Then two counts are joined at the cell where the run turns.

## Key insight

The value you stand on says what must come next, so a leg's length doesn't depend on how the run got there. Count each leg once. A run is one leg that arrives at the corner plus one that leaves from the next cell, one turn clockwise.

## Questions that lead there

1. Show `question`. A run goes down-right and turns. Which direction must it take now?
2. What three choices fix a run completely? Show `every-turn`, then step through it.
3. Which cells are walked again for a different run?
4. You stand on a `2`. What must come next? Do you need to know where the run started?
5. A run of 2 cells arrives at a cell from up-left, and the pattern goes on down-right. How long is the run at the next cell?
6. Show `arriving`, then step through it. Why do the upward directions start from the bottom row?
7. Now count the leg that leaves a cell. Which neighbour does that count need first? Show `leaving`.
8. A run of 3 arrives at a corner. Which count do you add, and from which cell? Show `joining`, then step through it.
9. Where does a straight run show up in those sums?

## Traps

- **Turning the wrong way.** Ask: "You were going up-left. Which direction is one turn clockwise?" Let them run `clockwise-only-trap`.
- **Counting the corner twice.** Ask: "Both counts include their own cell. Which cell should the second leg start from?" Let them run `one-row`.
- **Starting the pattern again after the turn.** The cell after the corner follows the corner's value, not always a 2. Let them run `short-v`.
- **Going through the rows in one order for all directions.** For the upward directions, the cell behind has no count yet. Let them run `corner-to-corner`.
- **Counting a run that has no 1.** A cell with no run behind it must count 0 on arrival. Let them run `mixed-three`: it returns 2, and the answer is 1.

## Prerequisites

- Grids as lists of rows, and walking them from the top or from the bottom.
- Moving along a diagonal by adding a row step and a column step.
