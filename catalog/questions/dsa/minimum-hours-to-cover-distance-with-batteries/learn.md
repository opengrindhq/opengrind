## Pattern

Dynamic programming over states: go mile by mile, and for each run length and number of charges keep the least total drop.

## Key insight

Two plans with the same miles, the same charges and the same current run pay the same from here on. So only the one that has dropped less matters.

## Questions that lead there

1. Show `question`. What does the third walk in a row cost? What does it cost just after a charge?
2. Every plan has the same number of walking hours. So what are we really trying to make small?
3. How would you find the best plan with no cleverness at all? Show `plans`, then step through it.
4. How many charges could a plan ever need, at most? Why?
5. A simple rule: walk while the battery can pay, and charge only when it can't. Do you trust it? Show `too-greedy`, then step through it. Which walk was the costly one?
6. Two plans have walked the same miles with the same number of charges, and their runs are equally long. Which one would you keep? Why is it safe to forget the other?
7. So what do we have to remember about a plan? What can we forget?
8. Show `miles` at the start. What does a column mean, and what does a row mean?
9. Step through `miles`. Before each charge, ask which number a column passes on. Before each walk, ask what each row pays.
10. Why does the column with no charges empty at the third mile?
11. The last mile is walked. Where in the grid is the answer?

## Traps

- **Letting the drop keep growing after a charge.** Ask what the first walk after a charge costs. Let them run `no-reset-trap`.
- **Charging only when the battery can't pay.** Ask whether one earlier charge would do. Show too-greedy at its last step. Let them run `walk-till-empty-trap`.
- **Forgetting the run length.** Ask whether two plans with the same charges and the same drop are always equally good. Let them run `zero-battery-ten`.
- **Checking the battery before the walk, not after it.** Ask what the battery holds once the drop is paid. Let them run `typical-six`.

## Prerequisites

- Grids, and loops inside loops.
- Building the answer for one more step from the answers for the step before.
