## Pattern

Dijkstra's shortest path on a grid, where the cost of a move includes a wait and depends on how many steps came before.

## Key insight

You may wait anywhere, so an earlier arrival can do all that a later one can. For one room and one next cost, only the earliest arrival matters. Taking the smallest waiting arrival makes it final.

## Questions that lead there

1. Show `question`. You step down first. When can that step start, and when does it end?
2. What does the second step cost? What about the third?
3. How would you find the answer with no cleverness? Show `every-route`, then step through it.
4. Look at the two orange circles. Which room are they, and what does the next step cost from each?
5. Can the later one ever win? What could the earlier one do instead?
6. So what do we need to remember for each room?
7. Of all the arrivals waiting, which one can no longer be beaten? Why?
8. Say you are in a room at second 6 and the next one opened at 1. When does the step start? What if it opens at 9?
9. Show `earliest-first`, then step through it. Before each step, ask which arrival is taken next.
10. Does any room get a number in both lower grids? Show `one-kind` to see why not.

## Traps

- **Not waiting for the room to open.** Ask: "The last room opens at 25. Can you be in it at second 3?" Let them run `door-closed-trap`.
- **Adding the step first and waiting after.** Ask: "When may the step start, and how long does it take from there?" Let them run `example-3`: this mistake gives 10, not 12.
- **Every step costs 1.** Ask what the second step costs. Let them run `two-by-two-zeros`: this mistake gives 2, not 3.
- **Taking the cost from the clock.** Whether the second is even or odd says nothing about the number of steps taken. Let them run `example-2`: this mistake gives 5, not 4.
- **Using a plain queue and keeping the first route to each room.** Fewest steps is not earliest. Let them run `spread-values`.

## Prerequisites

- Walking a grid by its four neighbours, with bounds checks.
- A min-heap, which hands back its smallest item.
- Dijkstra's shortest path with fixed costs.
