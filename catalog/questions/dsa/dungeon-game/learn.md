## Pattern

Work out what each cell needs from the cells after it, starting at the last cell. This is dynamic programming on a grid, filled from the end.

## Key insight

The least health needed on arriving at a room depends only on the rooms still ahead. So it is one number: the smaller need of the next two rooms, minus this room's value, and never less than 1.

## Questions that lead there

1. Show `question`. Why does the tinted route need a start of 4? Which room decides it?
2. Add up one route's rooms from 0. How does the lowest total give you the start?
3. What if the hero always steps to the better room? Show `better-step`, then step through it. What did the rule not see?
4. If no single step is safe, how can you be sure? Show `every-route`, then step through it. Why does the route with the highest final total lose?
5. Look at room 1, 1 in that picture. Why can't the second visit reuse the first?
6. Two routes enter the last room, one with total 3 and lowest -2, the other with total 4 and lowest -3. Which is better? What does it depend on?
7. Turn it round: how much health must the hero have on arriving at the last room? Does it matter how he got there?
8. What does a room need, once you know the needs below it and to its right? Show `need`, then step through it.
9. What happens at a big potion? Why can the need never go below 1?
10. In which order must the rooms be filled, and why?

## Traps

- **Stepping to the better room.** Ask whether a room that looks better now stays better over the whole route. Let them run `greedy-trap`.
- **Forgetting the floor of 1.** Ask whether a hero with -1 health can walk in and drink the potion. Let them run `potion-only-room`, then `example-4`.
- **Applying the floor only at the end.** Ask what a need below 1 does to the rooms before it. Let them run `example-4`.
- **Keeping one best route into each room, going forwards.** Ask which is better, more health now or a milder low point so far. Let them run `example-1`.
- **Judging a route by its final total.** Ask whether a potion at the end can save a hero who died on the way. Let them run `dip-then-potion`.

## Prerequisites

- Two-dimensional arrays and nested loops, including loops that count down.
- Running totals, and the lowest point of one.
- A function that calls itself, and where it stops.
