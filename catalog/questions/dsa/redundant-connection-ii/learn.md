## Pattern

Repair a graph that is one edge away from a tree. First find the spot where the tree rule breaks, then find the loop.

## Key insight

A rooted tree gives every node exactly one parent, except the root. The extra edge breaks that in one of two ways. Either some node gets two parents, or no node does and a loop forms. In the first case, the answer is one of its two parent edges, and the check is whether a loop remains. In the second case, the answer is the loop edge that closes last in the list.

## Questions that lead there

1. In a rooted tree, how many parents does each node have? Which node can have none?
2. After adding one edge, what can change: a node with two parents, or a loop, or both?
3. If one node has two parents, which of its two edges can you remove without leaving a loop?
4. What happens if you remove the later edge and a loop is still there?
5. If no node has two parents, which edges sit on the loop, and which of them comes last in the list?
6. How can you find a loop quickly as you add edges one at a time?

## Traps

- **Always dropping the later parent edge.** Ask: "Does the loop still exist after you remove the later edge?" Let them run `cycle-under-first-parent` and `later-edge-cycle`.
- **Ignoring the two-parent case.** Ask what the loop check finds first if you only look for loops. Let them run `cycle-under-first-parent`.

## Prerequisites

- Directed graphs, parents and children.
- Union-find: joining groups and checking whether two nodes are already joined.
- Reasoning about which edge a loop check should skip.
