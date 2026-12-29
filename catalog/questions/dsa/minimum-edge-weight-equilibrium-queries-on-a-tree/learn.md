## Pattern

Counts kept from the root for every node, then combined for any path: add the two ends, and take the node where they meet away twice. Doubling jumps find that node.

## Key insight

A path's answer depends only on how many edges it has of each weight. Those counts come from three stored rows, because everything above the meeting node is counted once from each end and cancels.

## Questions that lead there

1. Show `question`. For the query from 4 to 6, which weights are on the path?
2. If you may keep one weight on that path, which one do you keep? How many changes does that leave?
3. Does the order of the edges matter? What is the least you need to know about a path?
4. How would you walk from 4 to 6 if each node only knows its parent? Which end should climb first? Show `walk`, then step through it.
5. How many climbs is that for 20,000 queries on a chain of 10,000 nodes?
6. What never changes between two queries? What could you count for every node before the first query?
7. If you know the counts for a node, how do you get them for a child? Show `root-counts`, then step through it.
8. Add the rows of nodes 4 and 6. Which edge is in both, and is it on the path? Show `combine`, then step through it.
9. What does the same sum give when one end is above the other? And when both ends are one node?
10. Climbing to the meeting node is still slow in a deep tree. If you knew where a jump of 1, 2 or 4 lands, how would you use it? Show `meeting`, then step through it.
11. When both ends would land on the same node, why not jump there?

## Traps

- **Adding the two root rows and stopping there.** Ask: "Which edges do both rows include?" Let them run `root-counts-trap`.
- **Using the two depths as the path length.** Ask how long the way from 3 to 4 is in the second example. Let them run `example-1`.
- **Keeping the largest weight, or the first one met.** Ask how many edges would stay as they are. Let them run `example-2`.
- **Not stopping when both ends are level on the same node.** The code then returns a node one edge too high. Let them run `alternating-chain`.
- **Jumping when both ends land on the same node.** That can go past the meeting node. Let them run `branching-binary`.
- **Walking the whole path for each query.** It gives the right answers, but on a long chain it can take seconds. In Python, `chain-max` runs out of time. Ask how many edges one query can cross there.

## Prerequisites

- Breadth-first search on a tree, storing the parent and depth of each node.
- Prefix sums: a total up to one place minus a total up to another.
- Powers of two: any number is a sum of different ones.
