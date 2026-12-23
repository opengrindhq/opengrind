## Pattern

Counting shortest paths: Dijkstra's algorithm on roads with positive times, with a count of ways kept beside each best time.

## Key insight

The unsettled intersection with the smallest time is final, and so is its count of ways. Pass that count along each of its roads: a quicker arrival replaces the count there, and an equal one adds to it.

## Questions that lead there

1. Show `question`. Which routes tie for the least time, and which road do they share?
2. How would you count with no cleverness at all? Show `every-route`, then step through it. What happens to the count when a quicker route turns up?
3. How does the number of routes grow when every pair of intersections has a road?
4. In the finished tree, find the two quickest ways into intersection 2. What work is done twice after them?
5. What two numbers would you keep for each intersection, so its routes never need walking again?
6. An intersection may pass its numbers on only once they are final. Is the one with the fewest roads final first? Show `fewest`, then step through it.
7. Show `carry` and take the first step. Which of the three new times can never fall, and why? Could another route still tie it?
8. Step on. The road from 1 reaches 2 at the same time as the direct road. What happens to the ways of 2?
9. In the same step, 1 reaches 3 sooner than the direct road did. What happens to the 1 way that 3 had?
10. Intersection 2 has 2 ways and its road ties at 3. Do you add 1 or 2? Step and check.
11. The last entry in the queue says 12 for intersection 3. What should happen to it?

## Traps

- **Counting the fewest roads.** Ask: "Does the quickest route always use the fewest roads?" Let them run `fewest-roads-trap`.
- **Replacing the count on a tie.** Ask: "If two routes tie, is there one route or two?" Let them run `diamond`.
- **Adding 1 on a tie instead of all the ways.** Ask how many quickest routes come along the road from 2 to 3 in `example-4`.
- **Leaving out the modulo.** Ask how many routes 30 diamonds in a row have. Let them run `layered-diamonds`.
- **Times in 32-bit integers.** Ask how long a route of 199 roads can take. Let them run `past-32-bits`.

## Prerequisites

- A graph stored as a list of neighbours for each intersection.
- A priority queue: putting an item in, and taking the smallest out.
- Dijkstra's algorithm helps, but the pictures build it from the start.
