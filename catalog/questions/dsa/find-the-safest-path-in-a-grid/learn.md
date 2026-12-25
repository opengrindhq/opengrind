## Pattern

Two searches, one after the other. A breadth-first search from every thief at once gives each cell its distance. Then Dijkstra's algorithm, taking the highest score first, finds the route whose smallest distance is largest.

## Key insight

Going on along a route can lower its score or keep it, but never raise it. So the reached cell with the highest score is final, and we can always go on from there.

## Questions that lead there

1. Show `question`. What is the blue route's safeness, and which cells decide it?
2. Can you find a route in that grid with a higher score?
3. How far is one cell from its nearest thief? Show `measure`, a part at a time.
4. How many measurements is that for a 400 by 400 grid with a thief in every cell?
5. A cell is next to a thief. What can you say about its neighbours? What if the search started from the thieves instead?
6. Show `spread`, then step through it. Why do both thieves go into the queue before anything else?
7. When a cell gets its number, why can it never get a smaller one later?
8. Now each cell has a number. If a route scores 1 so far, can its next step make that 2?
9. Several cells are waiting. Which one is safe to go on from, and why?
10. Show `best-first`, then step through it. Ask what the middle cell will score before you show it.
11. Can the best route ever step left or up? Show `detour`, a part at a time.

## Traps

- **Not counting the start.** Ask: "Which cell is on every route?" Let them run `thief-at-start`.
- **Not counting the finish.** Ask whether the last cell is part of the route. Let them run `thief-at-end`.
- **Starting from one thief only.** Ask what happens to a cell beside the other thief. Let them run `corner-thieves-diagonal`.
- **Moving only right and down.** Ask them to draw a grid where the way through goes left. Let them run `needs-backtrack`.

## Prerequisites

- Grids and neighbouring cells.
- Breadth-first search with a queue.
- A heap, which hands back its largest item first.
