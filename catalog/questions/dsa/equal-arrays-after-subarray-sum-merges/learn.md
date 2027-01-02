## Pattern

Running totals (prefix sums) as cut positions, matched between two arrays with a set.

## Key insight

A merge keeps the total and only removes cuts. So the arrays can keep exactly the cuts they share, and a cut's position is its running total.

## Questions that lead there

1. Show `question`. What does one merge do to an array's total?
2. So what must be true of the two totals before anything else matters?
3. Show `cuts` with only the blocks. Where are the cuts in each array, and what number does each sit at?
4. When you merge two neighbours, what happens to the cut between them? Can a move ever add one?
5. If the two arrays end up equal, what can you say about their cuts? Now show the shared cuts, then the merged arrays.
6. How would you find the shared cuts with no cleverness at all? Show `every-cut`, then step through it.
7. How many comparisons could that take for two arrays of 100,000 elements?
8. What is each search really asking? What could answer it in one step?
9. Show `lookup`, then step through it. Before each step of `b`, ask whether the line will be green.
10. Could the same total appear twice in one array? Why not?

## Traps

- **Skipping the check on the totals.** Ask whether any move can change a total. Let them run `sum-mismatch`, where the count is 1 but the answer is -1.
- **Comparing elements instead of running totals.** Let them run `reversed-blocks`: the arrays hold the same four values, yet the answer is 1.
- **Leaving out the last cut.** The end of both arrays counts as one shared cut. Let them run `min-size`, which would return 0.
- **Comparing the two lists position by position.** A shared cut can be third in one array and second in the other. Let them run `example-1`, which would return 0.

## Prerequisites

- A running total over an array.
- Adding to a set and looking a value up in it.
