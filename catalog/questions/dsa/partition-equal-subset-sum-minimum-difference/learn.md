## Pattern

Subset sum, a form of 0/1 knapsack: dynamic programming over the sums a group can have, with each element used at most once.

## Key insight

The gap is the total minus twice the smaller group's sum. So only a group's sum matters, not which elements make it. One mark for each sum covers every group that has it, and the best split is the largest marked sum up to half the total.

## Questions that lead there

1. Show `question`. If you know one group's sum and the total, what else do you know?
2. How would you find the best split with no cleverness at all? Show `every-split`, then step through it. Which rows have the same sums, and why?
3. How many splits is that for 100 elements? How many different sums can a group have?
4. A new element can stay out or go in. What does each choice do to the sums we had? Show `sums`, then step through it.
5. In the last row, which mark gives the smallest gap? Let them say, then step through `closest`.
6. Why is there no need to look past half the total?
7. Each row reads only the one above. Could a single row do? Which sums should we visit first? Let them guess, then step through `downward`, then `upward`.

## Traps

- **Putting each element in the lighter group, largest first.** Ask whether the two largest elements may belong in the same group. Let them run `greedy-trap`.
- **Checking only whether the total is even.** Ask which elements would make exactly half. Let them run `equal-only-trap`.
- **Visiting the sums from small to large.** Ask which element marked the sum they just read. Step through the picture that goes up, then let them run `reuse-trap`.
- **Returning the lighter group's sum.** Ask what the gap is once both sums are known. Let them run `two-unequal`.
- **Taking the total minus one group's sum as the gap.** Ask what that number is: the other group's sum. Let them run `two-unequal`.

## Prerequisites

- Lists and nested loops.
- A list of true and false marks, indexed by a sum.
- The idea of a greedy choice, and that it can fail.
