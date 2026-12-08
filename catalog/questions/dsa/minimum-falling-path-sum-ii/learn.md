## Pattern

Build the answer one row at a time, where each row's choice depends only on the row above.

## Key insight

Each cell needs one number from the row above: the cheapest sum outside its own column. Only the two cheapest sums of the row above matter, so you never need to compare against the whole row.

## Questions that lead there

1. Start with just the top row. What is the cheapest total after taking one cell?
2. Add the second row. For one of its cells, which cells above may it use?
3. How many checks would scanning the whole row above for every cell take, for a 200 by 200 grid?
4. If the cheapest cell above is in your column, what do you do instead?
5. Besides the cheapest sum, what other single number above would help?
6. So how much must each row remember from the row above?

## Traps

- **Picking the cheapest cell in each row.** Ask: "What does this pick do to the row below?" Let them run `two-by-two-trap`.
- **Ignoring the column rule.** Ask: "Can the same column appear in two adjacent rows of your picks?" Let them run `same-column-trap`.
- **Forgetting the single-cell grid.** Ask what the answer is when there is only one cell. Let them run `one-cell-negative`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Keeping a running best value across steps.
- Comparing a value with the best and the runner-up when a choice is blocked.
