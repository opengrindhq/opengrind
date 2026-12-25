## Pattern

Topological order, then one pass that adds each node's count to the nodes its edges point at.

## Key insight

The ways to reach a node are the ways of all the nodes pointing into it, added together. If every node is taken after the nodes pointing into it, that sum is final when we use it. Start with one way at the source, use each edge once, and add up every node's count at the end.

## Questions that lead there

1. Show `question`. Which paths stop at node 1? Which ones stop at node 3?
2. How could you count every path without missing one? Show `every-walk`, then step through it.
3. Look at the two boxes for node 3. What is the same below both of them? What was the second walk good for?
4. Suppose you knew the ways to reach node 1 and node 2. How many ways are there to reach node 3?
5. When is it too early to use node 3's count?
6. Which nodes wait on nothing? What changes for the others when one of them is taken? Show `line-up`, then step through it.
7. Show `pass-on` and take the first step. Why is node 3's count of 1 not final yet?
8. Step on to node 4. What does its 0 tell you?
9. When node 3 is taken, why can nothing be added to its count any more?

## Traps

- **Counting only where the walk ends.** Ask whether a path that stops halfway is a path. Let them run `middle-node-trap`, then show the ends-only picture.
- **Starting from every node with no edge into it.** Ask which nodes the source can reach. Let them run `unreachable-branch`, then show the extra-starts picture.
- **Skipping a node that was reached before.** Ask whether a second path to the same node counts. Let them run `example-1`.
- **Going by node number.** Ask what happens when an edge goes from a larger number to a smaller one. Let them run `reverse-chain`.
- **Ordering only from the source.** Ask who ticks off an edge that comes from a node the source can't reach. Only the large test `random-dag` checks this.
- **Taking the remainder too late.** Ask how large a count can get after many splits. Only the large test `mod-wrap` checks this.

## Prerequisites

- Graphs given as a list of edges, and the list of edges out of each node.
- A walk that calls itself.
- Remainders: taking one after each addition gives the same result as taking it once at the end.
