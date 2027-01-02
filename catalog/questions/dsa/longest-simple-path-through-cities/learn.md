## Pattern

Depth-first search with backtracking: build one plan at a time, and undo each step on the way back.

## Key insight

A mark means "on the plan right now", not "seen before". Release a city once every route out of it has been tried, so another plan can use it.

## Questions that lead there

1. Show `question`. What makes a list of cities a valid plan?
2. Name one plan here. Is there a longer one?
3. How would you find the longest with no cleverness at all? Show `every-order`, then step through it.
4. Look at the orders that failed. When could you have known each one was hopeless?
5. So build a plan one city at a time, along routes that exist. What do you do when you get stuck? Show `walk-tree`, then step through it.
6. City 2 was a dead end the first time. Why is it not one the second time?
7. How does the walk know which cities it may not enter? Show `mark-and-release`, then step through it.
8. When must a mark come off? What would the next plan lose if it stayed on?
9. Now leave every mark on. Which plan goes missing? Show `never-released`.

## Traps

- **Never releasing a city.** Ask which cities the next plan is still allowed to use. Let them run `dead-branch-trap`.
- **Stopping at the first plan found.** Ask whether the first way to the goal must be the longest. Let them run `example-3`.
- **Counting a dead end as a plan.** Adding 1 for every city on the way back counts walks that never reached the goal. Let them run `sealed-goal`.
- **Counting routes instead of cities.** Ask how many cities one route joins. Let them run `two-cities`.
- **Using no marks at all.** The walk goes round in circles for ever. Let them run `back-and-forth`.

## Prerequisites

- Lists of neighbours for a directed graph.
- Recursion, and what each call still has to do when the call below it returns.
