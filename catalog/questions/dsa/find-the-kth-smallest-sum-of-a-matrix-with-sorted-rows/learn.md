## Pattern

Merge the rows one at a time, and after each row keep only the k smallest sums so far.

## Key insight

Later rows add the same numbers to every sum so far. A sum that already has k others no larger will always have them, so it can be thrown away at once.

## Questions that lead there

1. Show `question`. How many sums are there here? How many with forty rows of forty numbers?
2. How would you find the answer with no cleverness? Show `every-choice`, then step through it.
3. At the last step, how many sums did we work out, and how many did we want?
4. Suppose we have used one row and hold four sums, with k of three. Show `cut-one` up to what each sum grows into. Look down one column. What was added to each cell?
5. So can the order in a column ever change? Show the three sums ahead.
6. What does that say about the largest of the four sums? Would a later row change it? Now show the row that is out.
7. When can you do this: only at the end, or after every row?
8. Show `keep-k` at its start. Before the second step, ask: "How many new sums will this row make?" Then step.
9. In the second step, two sums are equal. Do we keep one or both? Why? Show `drop-repeats` to see what goes wrong with one.
10. Step to the end. Why does the work for each row stop growing?

## Traps

- **Dropping equal sums.** Ask: "If two choices give the same total, how many places do they take?" Let them run `repeat-sums-trap`.
- **Keeping every sum.** It is right, but the list grows n times longer with each row. Ask how long it is after five rows of forty. Let them run `random-square-grid`.
- **Keeping only the smallest sum after each row.** That finds the first sum, not the kth. Let them run `last-of-two-rows`.
- **Reading one place too far.** The kth smallest is at index k - 1. Let them run `one-cell`.

## Prerequisites

- Nested loops over two lists.
- Sorting a list and taking its first k items.
- Why adding the same number to two values keeps their order.
