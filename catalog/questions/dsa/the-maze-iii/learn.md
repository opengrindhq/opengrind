## Pattern

A shortest-path search where each place keeps two things, the distance and the route's letters, and the letters settle a tie.

## Key insight

Compare routes by distance, then by letters. Every roll adds at least one cell, so a route still waiting only leads to longer ones. When the hole is taken, its route is the shortest, and the first in the alphabet among the shortest.

## Questions that lead there

1. Show `question`. Roll right from the ball, then down. Where does that second roll end, and why there?
2. On which cells does the ball ever get to choose a direction?
3. How many cells does that route cover? Can you find another route that covers just as many?
4. Which of the two should we return? Which letter decides it?
5. What if a cell gives up its route only for a shorter one? Show `first-kept`, then step through it.
6. At the fourth step, what does the search do with the second route to the hole?
7. So what must each cell remember, and in what order do you compare it? Show `best-route-first`, then step through it.
8. At the third step the hole has a route. Why not return it now?
9. At the last step one route is still waiting. Why can't it lead to a better answer?
10. Two routes tie on a cell, and you add the same rolls to both. Can the worse one end up first?
11. How many cells can the four rolls from one place cross? What does it cost to compare two routes?

## Traps

- **Rolling on over the hole.** Ask whether the ball needs a wall to stop it there. Let them run `passes-hole`.
- **Keeping the first route when two tie.** Ask which one comes first in the alphabet. Let them run `route-order`.
- **Comparing only the last letters.** Ask at which letter the two routes first differ. Let them run `example-1`.
- **Returning when the hole first gets a route.** Ask which routes are still waiting, and how long they are. Let them run `tied-routes`.
- **Counting rolls.** Ask what a long roll costs compared with a short one. Let them run `tied-routes`.

## Prerequisites

- Shortest paths with a heap that hands back its smallest item.
- Alphabetical order of strings: the first letter that differs decides.
