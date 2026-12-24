## Pattern

0/1 knapsack with two limits: dynamic programming over both budgets, with each string used at most once.

## Key insight

Which strings were picked doesn't matter later. Only the budgets left and the count do. So keep the best count for every pair of budgets. A new string is left out, for the same count, or taken, for one more than the best count for the budgets left after paying. One grid is enough, updated from the largest budgets down.

## Questions that lead there

1. Show `question`. What makes a group of strings allowed, and what makes it good?
2. Would you take the shortest string first? Can you find three strings where that loses?
3. How would you find the best group with no cleverness at all? Show `groups`, then step through it.
4. Each string can double the paths. What does that mean for 600 strings?
5. At the last step, compare the two orange boxes. Would any later string treat them differently? So what is worth remembering, and what isn't?
6. There are two limits. What shape do the saved answers need, so that every pair of budgets has a place?
7. Show `table` at its start. What does one box mean? For a new string, what are the two cases, and which box does each one read?
8. Step through `table`. Before each step, ask which case will win. Why does 00 reach up two rows and 01 reach up one row and left one column? Which boxes can't pay for the string?
9. Each grid reads only the one before. Could one grid do? In which order should we visit the boxes?
10. Let them guess the order, then step through `up`. Which string is already in the box that the last step reads?
11. Step through `down`. Why is every box it reads safe?

## Traps

- **Taking the shortest string first.** Ask what 00 costs, and which two strings it blocks. Let them run `greedy-trap`.
- **Visiting the budgets from small to large.** Ask who wrote the count they just read. Step through the picture that goes up, then let them run `reuse-both-limits`.
- **Turning only one loop around.** With the zeros going down but the ones going up, a string of only ones is counted again. Let them run `example-2`. The other way round, let them run `single-string-repeat`.
- **Swapping the zero and one counts.** Ask which budget 000 is paid from. Let them run `swapped-counts`.
- **Adding the two budgets into one.** Ask whether 11 fits when there is one zero and one one to spend. Let them run `nothing-fits`.

## Prerequisites

- Grids stored as lists of lists, and nested loops that count down.
- Taking the larger of two numbers.
- The 0/1 knapsack with one limit helps, but isn't needed.
