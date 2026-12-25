## Pattern

Breadth-first search for distances in a tree, run only from the few marked nodes that can be the farthest from some node.

## Key insight

A node counts when its worst distance, the one to its farthest marked node, is less than `k`. In a tree, one of the two marked nodes that are farthest apart is always a farthest marked node, so those two give every worst distance.

## Questions that lead there

1. Show `question`. Which nodes count here, and why doesn't node 3?
2. Is it enough to be close to one marked node? Show `near-one`, then step through it.
3. For one node, which marked node decides? Call that distance its worst distance.
4. How would you find every worst distance with no cleverness? Show `every-search`, then step through it.
5. Cover the row of the last search. Which worst distances change?
6. How many visits is that for 40,000 marked nodes in a tree of 100,000?
7. Take the two marked nodes that are farthest apart. Could a third one be farther from some node than both? Show `third-one`, then step through it.
8. How can we find that pair with two searches? Show `find-ends`, then step through it.
9. You now have two distances for each node. Which one decides? Show `larger-of-two`, then step through it.
10. What do the searches do when only one node is marked?

## Traps

- **Using the nearest marked node.** Ask whether being close to one marked node makes a node close to all of them. Let them run `two-marked-leaves`.
- **Searching only from the first marked node.** Ask what happens to the other marked nodes. Let them run `path-two-ends`.
- **Stopping after the first search.** Ask whether the start has to be one of the two farthest-apart marked nodes. Let them run `many-marked-large`.
- **Taking the farthest node of all.** Ask whether an unmarked node can decide anything. Let them run `chain-middle-marked`.
- **Counting nodes exactly k away.** Ask whether k is less than k. Let them run `deep-path-two-marked`.
- **Leaving out the marked nodes, or always counting them.** A marked node is judged like any other. Let them run `star-centre-marked`, then `spider-three-marked`.

## Prerequisites

- Breadth-first search for distances.
- Building lists of neighbours from a list of edges.
- A tree has exactly one path between any two nodes.
