## Pattern

Find the shortest distance between many pairs of points in a network, then count the points that fall within a limit. The answer depends on every pair, not just on the roads.

## Key insight

A trip may pass through other cities, so the roads alone do not decide who is a neighbour. Once the shortest distance for every pair is known, the question becomes a simple count.

## Questions that lead there

1. What decides whether two cities are neighbours: the roads between them, or any trip between them?
2. If a trip can pass through a third city, what does that change for a pair with no road?
3. How many roads can a shortest trip use at most? What does that say about how many rounds of searching you need?
4. Once you know the shortest trip for every pair, how do you count each city's neighbours?
5. When two cities have the same count, which one does the question want?

## Traps

- **Counting roads.** Ask: "Is a road of length 6 close when the limit is 2?" Let them run `hops-trap`.
- **Ties.** Ask: "Which of the tied cities does the question return?" Let them run `tie-path`.
- **One-way roads.** Ask: "Can city 2 reach city 0 along the road between them?" Let them run `one-way`.

## Prerequisites

- Graphs as lists of roads, and breadth-first or depth-first search.
- Shortest paths from one start, and why a path can use other cities as stops.
