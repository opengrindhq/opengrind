## Pattern

Find the cheapest way from one point to every other point in a network where each link has a cost. The next town to settle is always the cheapest one still open.

## Key insight

Every road takes zero minutes or more, so the nearest unfinished town can't be reached any cheaper later. Finish it, then use its roads to improve its neighbours. Doing this in order of distance finishes every town exactly once.

## Questions that lead there

1. From the source, which town is definitely at its final distance first? Why can't a later road beat it?
2. If a town's time drops after you have looked at it, what does that tell you about the order you should visit towns in?
3. Scanning every open town for the nearest one each step is correct. How much work is that over the whole run?
4. Where would you like to keep the open towns so the nearest is quick to find?
5. A town can be pushed more than once as its time drops. What do you do with the older entries?
6. Does it matter that a road has a larger time but fewer roads on the way?

## Traps

- **Reading roads in one direction only.** Ask: "Can you walk the road from town 0 to town 1 in both directions?" Let them run `one-way-trap`.
- **Counting roads instead of minutes.** Ask: "Is the path with fewer roads always the quickest?" Let them run `weights-ignored-trap`.

## Prerequisites

- Graphs as lists of neighbours.
- A priority queue or min-heap.
- Breadth-first search, which is the same idea with every road costing one.
