## Pattern

A knapsack with two shared limits: one smallest sum for each pair of counts used so far.

## Key insight

Two ways that used the same number of halvings and subtractions have the same moves left. Only the smaller sum can lead to the best answer.

## Questions that lead there

1. Show `question`. The list is 9 and 5, `k` is 6, and each move is allowed once. Which value would you spend the moves on?
2. Forget the limits for a moment. What can one value become? Show `one-value`, then step through it.
3. When a value takes both moves, which order never ends higher? Why does the subtraction lose half its worth when it goes first?
4. Is halving first always allowed? Try the 9 with `k` as 6.
5. Now bring the limits back. How would you try every way? Show `every-way`, then step through it.
6. How many ways could 100 values have, with four options each?
7. In the last step, look at two rows with the same counts. Could the larger sum ever win if more values followed?
8. So what is the least you need to remember after each value? Show `table`, then step through it.
9. When a sum reaches a box that already has one, what happens?
10. Where in the last grid is the answer?

## Traps

- **Halving the largest values first.** Halving can push a value below k, so the subtraction is lost. On `halve-before-subtract` this gives 2, and the answer is 1.
- **One move per value.** Both moves may land on the same value. On `single-value-both` this gives 5, and the answer is 2.
- **Only subtracting first.** Halving first never ends higher when it is allowed, and often ends lower. Without it, `single-value-both` gives 4, and the answer is 2.
- **Only halving first.** A halved value may be too small to subtract from. Without the other order, `spread-values` gives 53, and the answer is 52.
- **Subtracting from a halved value below k.** The value goes negative. On `halve-before-subtract` this gives 0, and the answer is 1.
- **Rounding a half down.** Half of 9 is 5 here, not 4. Rounding down on `example-1` gives 9, and the answer is 10.
- **Reading only the last corner.** On `below-k` no subtraction is possible, so that corner is never reached. The answer is the smallest sum in the whole grid.
- **Writing new sums over the old grid.** An old sum doesn't include this value yet, so it looks smaller and stays. On `two-values` this gives 0, and the answer is 6.

## Prerequisites

- A grid stored as a list of lists.
- Trying every choice with recursion.
- The knapsack idea: each item is decided once, under a limit.
