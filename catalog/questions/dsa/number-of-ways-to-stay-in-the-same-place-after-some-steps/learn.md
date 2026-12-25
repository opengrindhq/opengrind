## Pattern

Dynamic programming over steps and position: one count for each cell, rebuilt at every step.

## Key insight

Walks on the same cell after the same number of steps have the same future, so one count stands for all of them. A cell further than `steps // 2` from cell 0 can't be reached and left again in time, so it needs no count.

## Questions that lead there

1. Show `question`. What can the pointer do from cell 0, and what can it do from the last cell?
2. How would you count the walks with no cleverness at all? Show `every-walk`, then step through it.
3. About how many walks is that for 500 steps?
4. Look at the boxes tinted alike in the last step. What do they have in common, and why must they agree?
5. So what could you keep for each cell, instead of each walk?
6. Where can the walks on one cell go next? Show `hand-on`, then step through it.
7. Why does it need a second list, and not one list changed as you go?
8. The row can hold a million cells. A walk stands on cell 3 with two steps left. Can it still count?
9. Which cells are never any use? Show `no-way-home`, step through it, and look at the last two columns.
10. How many cells does that leave, and what if the row is shorter? Show `short-row`, then step through it.

## Traps

- **Forgetting the row's end.** Ask: "What stops the pointer moving right from the only cell?" Let them run `one-cell-two-steps`.
- **One cell too few.** Ask: "Right, then left: which cell did the pointer reach?" Let them run `even-steps-middle`.
- **Dropping the stay move.** Ask: "How many choices does the pointer have at each step?" Let them run `one-step-wide`.
- **Changing the counts while reading them.** Ask: "Can a walk reach the third cell in one step?" Let them run `three-steps-three-cells`.

## Prerequisites

- Recursion that adds up the answers of smaller questions.
- Lists, and taking a remainder after each addition.
