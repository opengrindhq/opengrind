## Pattern

Dynamic programming down a grid, with one smallest sum for each cell a path can end at. Then a shortcut: the smallest of a row with one column left out needs only the row's two smallest values.

## Key insight

A cell is blocked from only one column of the row above. So it adds the smallest sum above, and only the cell straight below that sum adds the runner-up. No other sum can matter.

## Questions that lead there

1. Show `question`. If you take the 2 in row 0, which cell of row 1 is ruled out? Does it rule out anything in row 2?
2. Would you take the cheapest allowed cell in each row? Show `greedy`, then step through it. What did the pick in row 1 cost later?
3. If no cell is safe to pick by its own value, what do you have to know about the rows above it?
4. Two paths end at the same cell with different sums. Can the larger one ever end up better?
5. Show `every-column`, and step to row 1. Which sums above may the new cell use, and why add the smallest?
6. Step through the rest. Where in the last picture is the answer, and why there?
7. How many checks does that take for a 200 by 200 grid?
8. Look at row 1 again. Which sum above did most of its cells add? Which cell couldn't?
9. So how many sums from a row does the next row need? What else must you remember about the smallest one?
10. Show `two-sums`, then step through it. Why is a crossed-out sum safe to forget?
11. How long does each row take now?

## Traps

- **Taking the cheapest cell in each row.** Ask: "What does that column cost the next row?" Let them run `two-by-two-trap`.
- **Adding the smallest sum to every cell.** Ask: "Which column did that sum end in? Can this cell come from there?" Let them run `same-column-trap`.
- **Wanting the runner-up to be strictly larger.** Ask: "What if two columns have the same sum?" Let them run `tied-cheapest-above`.
- **Losing the old smallest in a one-pass scan.** Ask: "When a smaller sum turns up, what happens to the one it replaces?" Let them run `example-4`.
- **Forgetting the single-cell grid.** Ask: "With one column, what is the runner-up?" Let them run `one-cell-negative`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Keeping a running smallest value across a loop.
- Finding the smallest and second smallest of a list.
