## Pattern

Dijkstra's shortest path on a grid, where the cost of a move includes the wait for the next room to open.

## Key insight

You may wait anywhere, so an earlier arrival can do all that a later one can. Each room needs only its earliest arrival. Taking the smallest waiting arrival makes it final.

## Questions that lead there

1. Show `question`. You step down first. When can that step start, and when are you in the room?
2. Is the route with the fewest steps always the quickest? What could go wrong?
3. How would you find the answer with no cleverness? Show `every-route`, then step through it.
4. Look at the two orange circles. Which room are they, and when is each one reached?
5. Can the later one ever win? What could the earlier one do instead?
6. So what do we need to remember for each room?
7. Of all the rooms waiting their turn, which one can no longer be reached sooner? Why?
8. Say you are in a room at second 7 and the next one opened at 0. When are you in it? What if it opens at 9?
9. Show `earliest-first`, then step through it. Before each step, ask which room is taken next.
10. What if we add the step first and wait afterwards? Show `step-too-soon`, then step through it.
11. Does a room's number ever change after its first one? Why not?

## Traps

- **Adding the step first and waiting after.** Ask: "The room opens at second 2. When does your step start, and when does it end?" Let them run `step-after-wait`: this mistake gives 3, not 4.
- **Not waiting at all.** Counting steps alone also fails `step-after-wait`: it gives 2, not 4.
- **Treating a closed room as a wall.** It opens if you wait. In `step-after-wait` both ways out of the start are closed at second 0, so this finds no route.
- **Taking rooms in the order they were found.** Fewest steps is not earliest. Let them run `wide-gaps`: keeping the first number each room gets returns 703, not 5.
- **Stepping only right and down.** Ask whether going back up could ever help. Let them run `long-way-round`: this mistake gives 52, not 10.
- **Starting at the start room's own value.** You are already inside at second 0. Let them run `start-value`: this mistake gives 11, not 2.

## Prerequisites

- Walking a grid by its four neighbours, with bounds checks.
- A min-heap, which hands back its smallest item.
- Dijkstra's shortest path with fixed costs.
