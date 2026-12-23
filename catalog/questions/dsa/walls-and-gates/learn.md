## Pattern

Breadth-first search from many starts at once, on a grid with walls.

## Key insight

Turn the search around: every gate starts in the same queue at distance 0. Cells leave the queue in order of distance, so the first one to reach a room gives it its smallest number. Each cell joins once.

## Questions that lead there

1. Show `question`. Pick the room in row 2, column 1. Why is its distance 3?
2. How would you find one room's distance with no cleverness at all? Show `each-room`, then step through it.
3. The last two searches reached the same cells. What did the first of them learn that the second could have used?
4. Which cells have a distance before any search starts?
5. If you know a room is d steps from a gate, what can you say about the rooms beside it?
6. Suppose we leave the gate and follow one path as far as it goes. Show `long-way`, then step through it. Where do the numbers go wrong, and why?
7. So in what order should rooms get their numbers? What structure keeps that order?
8. Which cells should be in the queue at the start? Show `spread`, then step through it.
9. Look at the colours in the queue. Why can no cell taken off later give a smaller number?
10. The queue is empty and a room has no number. What does that tell you? Show `cut-off`, then step through it.

## Traps

- **Going deep first and never changing a room.** Ask whether the first path to a room is always the shortest. Let them run `single-gate-open`.
- **Walking through walls.** Ask what the search may step onto. Let them run `example-2`, where the shut-in room must stay as it is.
- **Starting from one gate only.** Ask: "What if this room is closer to a different gate?" Let them run `two-gates-meet`.
- **Expecting a gate.** Ask what the queue holds when there is none. Let them run `no-gate`.
- **A search for each room.** It gives the right answers, but too slowly. Let them run `one-gate-corner`.

## Prerequisites

- A queue: cells join at the back and leave from the front.
- Reading a grid as cells with up to four neighbours, and checking the edges.
