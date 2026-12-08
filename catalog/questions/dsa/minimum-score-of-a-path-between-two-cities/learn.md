## Pattern

Explore everything that can be reached from one starting point, and track a single value over every edge you touch.

## Key insight

Routes may repeat roads, so any road a route can reach from city 1 can be used. The best score is therefore the shortest road in the part of the map that city 1 can reach. Roads elsewhere do not count, and the route does not have to follow any particular path.

## Questions that lead there

1. Which cities can you reach from city 1 at all?
2. Does a route have to go in a straight line from city 1 to city n?
3. If a route may go back over a road, what can it use on the way?
4. Which roads can a route touch, if it can wander anywhere it reaches?
5. Which single number do you need from that set of roads?

## Traps

- **Looking only at the roads at the ends.** Ask: "Could the shortest road be in the middle of the map?" Let them run `shorter-in-the-middle`.
- **Following the route with the fewest roads.** Ask: "Would a longer route avoid a short road?" Let them run `direct-road-first`.
- **Counting roads cut off from city 1.** Ask: "Can city 1 ever reach that road?" Let them run `cut-off-short-road`.

## Prerequisites

- Adjacency lists for a graph.
- Breadth-first or depth-first search, and the seen marks that stop it from looping.
- Reading a rule carefully, such as whether a route may repeat roads.
