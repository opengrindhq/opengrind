## Pattern

Count the paths one step at a time, keeping one total for each position.

## Key insight

Walks that stand on the same cell after the same number of steps can be counted together, because the rest of their future is the same. And a pointer that gets more than half the steps away from cell 0 can never come back in time, so only the cells near the start need tracking.

## Questions that lead there

1. With three choices at each step, how many walks are there for 500 steps? Could you list them?
2. Which walks stand on the same cell after the same number of steps? Does it matter how they got there?
3. So what can you remember after each step, instead of each walk?
4. How far from cell 0 can the pointer be, with some steps left, and still return?
5. So how many cells need tracking, and where does the row's length come in?

## Traps

- **Forgetting the right edge.** Ask: "What stops the pointer moving right from the only cell?" Let them run `one-cell-two-steps`.
- **Off by one on the reach.** Ask: "Two steps, right and then left: which cell did the pointer reach?" Let them run `even-steps-middle`.
- **Dropping the stay move.** Ask: "How many choices does the pointer have at each step?" Let them run `one-step-wide`.

## Prerequisites

- Counting paths by building a table, one row per step.
- Taking remainders with a large modulus.
