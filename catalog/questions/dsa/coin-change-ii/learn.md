## Pattern

Counting combinations with a table, where the order of the loops decides whether you count combinations or orderings.

## Key insight

Decide the coin values one at a time, finishing with one value before moving to the next. Then every combination is built exactly once, in one fixed order, and never counted again as a different ordering.

## Questions that lead there

1. Write out the combinations for a small case by hand. How do you make sure you don't list 1 + 2 and 2 + 1 separately?
2. If you go through the coin values in a fixed order, what are your choices at each value?
3. What question does the recursion keep asking? What two numbers describe it?
4. How many different such questions are there?
5. Which answers does each one need, and in what order can you fill them in?
6. Can one row of the table do the job?

## Traps

- **Amounts in the outer loop.** That counts every ordering. Ask whether 1 + 2 and 2 + 1 are different. Let them run `permutation-trap`.
- **Returning the fewest coins.** That's the other coin problem. Let them run `fewest-vs-count`.
- **Zero ways to pay nothing.** Paying 0 is one combination, the empty one. Let them run `amount-zero`.
- **Sweeping the amounts downward.** Each coin can then be used only once. Let them run `reuse-one-coin`.

## Prerequisites

- Recursion with a memo, and turning it into a table.
- The difference between combinations and orderings.
