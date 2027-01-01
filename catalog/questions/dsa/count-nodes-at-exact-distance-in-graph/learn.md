## Pattern

Breadth-first search from one start node, which gives the fewest steps to every node it can reach.

## Key insight

Handle nodes in the order they were reached. Then nearer nodes always come first, so the first distance a node gets is its shortest.

## Questions that lead there

1. Show `question`. Which nodes are one edge from the start? Which are two?
2. Node 5 can be reached directly, or through nodes 1 and 2. Which route gives its distance?
3. If you know every node at distance 1, how do you find the ones at distance 2?
4. How could you do that with only the list of edges? Show `rounds`, then step through it.
5. In the last round, how many of the seven edges told you something new? What would happen on a chain of 3,000 nodes?
6. Which nodes can lead to a new node next? What would you store to get their neighbours quickly?
7. In what order should the reached nodes be handled, so that nearer ones come first? Show `walk`, then step through it.
8. At node 5, every neighbour already has a distance. Why is it safe to skip them?
9. Node 7 never gets a distance. What should its entry hold, so that no query counts it?
10. What if you followed one path to its end instead? Show `long-way`, then step through it. What number does node 5 get?

## Traps

- **Following one path to its end.** Ask: "Is the first route you find always the shortest?" Let them run `short-cut-trap`.
- **Giving unreached nodes distance 0.** Ask what a query with `T = 0` counts then. Let them run `isolated-source`.
- **Storing each edge in one direction only.** Ask whether you can go back along an edge. Let them run `star-hub`.
- **Counting a node each time it leaves the line, without marking it when it joins.** Ask how many neighbours can add the same node. Let them run `example-1`.

## Prerequisites

- A graph as a list of neighbours for each node.
- A queue: the first item in is the first item out.
