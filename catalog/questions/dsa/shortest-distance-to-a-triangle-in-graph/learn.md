## Pattern

Remove leaves until only the cycle is left, then one breadth-first search that starts from every cycle node at once.

## Key insight

A triangle node always keeps its two triangle neighbours, so it never becomes a leaf. Everything else comes apart from its ends.

## Questions that lead there

1. Show `question`. Which nodes are the triangle, and how did you see it? Does the input tell you?
2. If you walked outward from each node on its own, what would a line of 100,000 nodes cost?
3. What does every triangle node have at least two of? Is a node with two neighbours always on the triangle? Show `count-fooled`, then step through it.
4. Look at the far end of the line. How many neighbours does that node have? Can it be on the triangle?
5. We remove it. What changes for the node next to it?
6. Show `remove-leaves`, then step through it. Why does node 3 go, when it started with two neighbours, as nodes 0 and 1 did?
7. Why does the removing stop at the triangle?
8. Now the triangle is known. Do we need one walk for each node, or can one walk serve them all?
9. Which nodes are at distance 0? So what waits in the queue at the start? Show `walk-outward`, then step through it.
10. Which nodes never get a distance, and what do they return?

## Traps

- **Taking every node with two neighbours.** Let them run `straight-tail`. Ask what the middle of a line has on each side.
- **Starting from one triangle node.** The other two then get 1 instead of 0. Let them run `single-source-trap`. Ask how far a triangle node is from the triangle.
- **Taking every node that was not removed.** A node with no edges is never a leaf, so it is never removed. Let them run `isolated-nodes`. Ask how many neighbours that node has.
- **Removing leaves only once.** The next node in the line becomes a leaf after the first pass. Let them run `deep-branch`. Ask what node 7 looks like once node 8 is gone.
- **Starting distances at 0.** Then a node that is never reached looks like a triangle node. Let them run `unreachable-path`. Ask how they would tell the two apart.

## Prerequisites

- A graph stored as the list of neighbours of each node.
- Breadth-first search with a queue.
- Counting the neighbours of a node.
