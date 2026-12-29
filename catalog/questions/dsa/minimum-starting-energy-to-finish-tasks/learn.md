## Pattern

Sort by what makes waiting costly, then walk the sorted list with a running total. A swap of two neighbours shows that the order is right.

## Key insight

The costs add up to the same total in any order. Of two neighbours, the second needs the cost of both plus its own margin, the energy it must have but doesn't spend. So wide margins go first, and narrow ones wait.

## Questions that lead there

1. Show `question`. Pick any order. How much energy must you start with for the first task alone?
2. Some energy is spent by the time the second task comes. What start does that task ask for?
3. Each task asks for some start. Which of those numbers does the whole order need?
4. How would you find the best order with no cleverness at all? How many orders do 10 tasks have?
5. Suppose the task with the highest minimum goes first. Show `highest-minimum-first`, then step through it. Which task pushed the start up, and why?
6. Does the order change how much all the tasks cost together? Then what part of a task does the order matter for?
7. Take two tasks that are done one after the other. Show `swap-two` with the narrow margin first. What does the second one need?
8. Now show the swapped order. Did anything change for the tasks before or after the pair?
9. What order do you reach when no such swap is left?
10. Show `widest-margin-first`, then step through it. Why is the answer not what the last task needed?

## Traps

- **Doing the highest minimum first.** Ask how much of that minimum is really spent. Let them run `cheap-start-trap`.
- **Doing the cheapest task first.** It sounds like it saves energy. Ask what a cheap task with no margin does to a wide one after it. Let them run `example-2`.
- **Adding the cost before measuring the need.** Ask whether the minimum already covers the cost. Let them run `one-task-tight`.
- **Returning what the last task needed.** Ask whether an earlier task could have asked for more. Let them run `example-3`.
- **Returning the total cost.** Ask whether the last task can start with exactly its cost in hand. Let them run `twins`.

## Prerequisites

- Sorting a list of pairs by a value worked out from each pair.
- Keeping a running total and a running maximum in one pass.
- Saying why a greedy choice is safe, at least informally.
