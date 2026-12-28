## Pattern

Dynamic programming over a grid, where each cell keeps the set of states that some path can bring to it.

## Key insight

From a cell, what can happen next depends only on the balance, brackets opened minus brackets closed, not on the path. So a cell keeps every balance that some path can have there, each once. The set comes from the cell above and the cell to the left, moved by one for this bracket, without any balance below zero. The answer is whether zero is in the last cell's set.

## Questions that lead there

1. Show `question`. How would you check one string of brackets with a single number? When does it fail?
2. How would you answer for the grid with no cleverness? Show `every-path`, then step through it.
3. Look at the two orange boxes. What is the same about them, and what does the walk do twice?
4. Could we mark each cell as seen and never enter it again? Show `one-visit`, then step through it.
5. So what must we remember about a cell? Do we need to know which path brought each balance?
6. Which cells can a path come from? If you had their sets, how would you make this cell's set? Show `balances`, then step through it.
7. When does a balance get left out, and why is that safe?
8. Where is the answer when the grid is full?
9. Every balance in a set moves by the same one step. How could one integer hold the set, so it moves in one go? Show `bits`, then step through it.
10. Why is one row of integers enough?

## Traps

- **Letting the balance go below zero.** Ask what a later open bracket would do to a balance of minus one. Let them run `dips-first`.
- **Marking a cell as seen.** Ask whether two paths can reach a cell with different balances. Let them run `two-balances-one-cell`.
- **Keeping only the lowest and the highest.** Ask whether every balance between them must be possible. Let them run `missing-middle`.
- **Accepting any balance at the end.** Ask what a balance of two at the finish means. Let them run `all-open-then-one-close`.
- **One 64-bit integer for the bits.** Ask how high the balance can go in the largest grid. Let them run `diagonal-split`.

## Prerequisites

- Checking a string of one kind of bracket with a single running number.
- Filling in a grid row by row from the cells above and to the left.
- OR and shifts on integers, for the last step.
