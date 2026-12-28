## Pattern

Breadth-first search from the start to get every distance, then a sort on several numbers in the order of the rules.

## Key insight

One walk outward gives every reachable cell its fewest steps. After that, the four ranking rules are just the order in which a sort compares steps, price, row and column.

## Questions that lead there

1. Show `question`. Which of the four rules can you check from the grid alone, and which one needs work?
2. Why can't you get the distance from the row and column numbers?
3. What if you searched separately for each item? How much ground would be covered again and again?
4. In what order could one walk visit the cells, so that each cell's first number is its smallest?
5. Show `outward`, then step through it. At each step, what is noted and which cells join the queue?
6. In that run, why doesn't the cell below the middle item join a second time?
7. One cell that is not a wall never gets a number. Why?
8. The walk already gives items in order of steps. Is sorting by steps and price enough? Show `two-rules`, then step through it.
9. What should the sort compare, and in what order? Show `four-rules`, then step through it.
10. Which part costs more, the walk or the sort?

## Traps

- **Leaving ties in the order of the walk.** Ask: "Two items have the same steps and the same price. What decides now?" Let them run `tie-break-trap`. If it passes, their directions happen to suit it: let them run `all-equal-prices` and `same-price-scattered`. A few orders that try up first pass all three, so read what their sort compares too.
- **Measuring straight through walls.** Ask how you would really walk there. Let them run `detour`.
- **Stopping at an item.** Items can be walked through. Let them run `column-run`.
- **Marking a cell when it leaves the queue.** Ask how many neighbours could add it before then. Let them run `all-equal-prices`.
- **Forgetting the start.** Ask whether the start itself can be an item. Let them run `start-is-item`.
- **Counting on k items being there.** Ask what to return when none is in range. Let them run `out-of-range`.

## Prerequisites

- Breadth-first search with a queue.
- Moving on a grid without leaving it.
- Sorting a list by more than one number.
