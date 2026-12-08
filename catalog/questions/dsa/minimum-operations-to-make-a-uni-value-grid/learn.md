## Pattern

Reduce the problem to one-dimensional distances, then pick the point that minimises the total distance.

## Key insight

Moves keep every cell's remainder fixed, so the grid is solvable only if the remainders match. Once they do, each cell is a step count, and the cheapest common target among step counts is the middle one.

## Questions that lead there

1. What does one move do to the remainder of a cell?
2. If two cells have different remainders, can any sequence of moves make them equal?
3. Once the remainders match, how many moves does a single cell need to reach a given target?
4. If you had to pick one target for a row of step counts, how would you pick the best one?
5. What happens to the total when you move the target one step toward the middle of the values?
6. Where does that leave the target? How would you find it quickly?

## Traps

- **Averaging the cells.** The mean is pulled by outliers. Let them run `skewed-row`.
- **Forgetting the remainder check.** Some grids can never become uniform, and the answer is -1. Let them run `mixed-remainders`.
- **Counting distance in raw values.** The cost of a move is one, not x, so the distances must be divided by x first. Let them run `wide-gaps-row`.

## Prerequisites

- Remainders and integer division.
- Sorting a list and reading its middle element.
- Why the sum of absolute distances is smallest at a middle value.
