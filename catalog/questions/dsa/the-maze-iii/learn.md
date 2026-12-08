## Pattern

A shortest-path search whose states also carry the route taken, with ties broken by the route's letters.

## Key insight

Routes are compared by distance first and then by their letters. A queue ordered that way reaches the hole with the best route, so the first time the hole comes out is the answer. A roll that passes over the hole drops the ball, so the roll ends there.

## Questions that lead there

1. When the ball rolls over the hole, what happens to the roll?
2. What decides which of two routes to the same place you keep?
3. Two routes have the same distance. What breaks the tie, and why must you compare the whole route?
4. If the queue is ordered by distance and then letters, why is the first arrival at the hole final?
5. What does a roll that ends at the hole look like in the search?

## Traps

- **Ignoring the hole in mid-roll.** Ask what happens when the ball passes over the hole. Let them run `passes-hole`.
- **Keeping the first route found.** Ask what happens when two routes tie on distance. Let them run `route-order`.

## Prerequisites

- Shortest paths with a priority queue, and a state that holds more than the cell.
- Comparing strings lexicographically.
