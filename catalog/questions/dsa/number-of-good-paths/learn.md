## Pattern

Union-find over edges sorted by their bigger end, with a count of each value kept for every group.

## Key insight

Shut every node above a limit, and two nodes holding the limit make a good path exactly when they share an island. Raising the limit only joins islands, so each join adds the count on one side times the count on the other.

## Questions that lead there

1. Show `question`. Nodes 1 and 2 hold the same value. Is the path between them good? What about nodes 1 and 6?
2. How many good paths do you have before you look at any pair?
3. How would you find every pair with no cleverness? Show `search`, then step through it.
4. Which nodes did the searches from 3, 4 and 5 enter? What does that cost when all 30,000 values are equal?
5. Suppose you only care about pairs of 2s. Which nodes can you shut? Show `islands` up to the low limit.
6. What do two 2s on one island tell you? What do two 2s on different islands tell you?
7. Raise the limit to 3. Can an island ever split? Now show the high limit.
8. At what limit does an edge open? So in what order should the edges join?
9. One side has 2 nodes holding the limit and the other has 1. How many new good paths is that?
10. Show `joins`, then step through it. At edge 0–3, two groups with 2s in them meet. Why does nothing count?

## Traps

- **Counting every equal pair.** Ask what lies between the two nodes. Let them run `blocked-pair`.
- **Joining edges in the order given.** A group may then already hold nodes from beyond a bigger one. Let them run `example-4`: it returns 13, not 11.
- **Multiplying the counts of every value at a join.** Only the limit counts, since smaller equal values have the limit between them. Let them run `blocked-pair`.
- **Taking the smaller end as the limit.** Ask which end decides when the edge opens. Let them run `valley-chain`.
- **Counting only when both ends of the edge match.** The two ends of a good path can be far from the edge. Let them run `valley-chain`.
- **Forgetting the single nodes.** Let them run `example-3`.
- **Searching from every node.** It is correct but too slow. Let them run `equal-star-big`.

## Prerequisites

- Union-find: a root for each group, and joining two groups.
- Walking a tree from its list of edges.
- Counting with a hash map.
