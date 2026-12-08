## Pattern

Turn the tree into a set of two-way links, then spread from one node and count the rings.

## Key insight

Infection passes both ways along each parent and child link, so the tree is really an undirected network. From the start, the minute a node is infected is the number of links on the way to it. The answer is the largest of those.

## Questions that lead there

1. Which nodes does the infection reach in minute 1? Can it reach the parent of the start?
2. From the parent of the start, can it go down into a sibling's branch?
3. Does a parent-to-child walk and a child-to-parent walk count the same way?
4. If every link counts as one minute, how would you find the farthest node from the start?
5. Once you have all the links, which search finds nodes in order of their distance?

## Traps

- **Going down only.** Ask what happens when the start has a long path to another branch through its parent. Let them run `down-only-trap`.
- **Measuring from the root.** Ask whether the far end of the tree is the same as the far end from the start. Let them run `far-leaf-trap`.

## Prerequisites

- Walking a binary tree with a stack or a queue, without recursion.
- Distances in a graph, and counting rings from one node.
- Why a node should be marked as seen before its neighbours are queued.
