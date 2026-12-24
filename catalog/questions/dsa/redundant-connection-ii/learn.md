## Pattern

A graph one edge away from a rooted tree. The way the tree rule is broken cuts the choice to two edges or to one loop, and union-find looks for the loop.

## Key insight

If a node has two parents, one of its two edges must go. Leave out the later one: if the rest still has a loop, the earlier one is the answer, and if not, the later one is. If no node has two parents, the edge that closes the loop is the answer.

## Questions that lead there

1. Show `question`. How many parents does each node have in a rooted tree? Which node here breaks that rule?
2. How would you test one edge with no cleverness? Which edge would you test first, and why? Show `take-out`, then step through it.
3. In `take-out`, three edges had to stay for the same reason. What was it?
4. When `[1, 2]` was taken out, no node had two parents. Why was the rest still not a tree?
5. If a node has two parents, how many edges are worth testing? Show `two-parents`, then step through it.
6. Which of the two would you test first, given the tie rule?
7. With the later edge left out, what could still be wrong with the rest?
8. How can you tell, as you read edges, that a new one closes a loop? Show `test-later`, then step through it.
9. On its last step a loop closes at `[3, 4]`. Why isn't `[3, 4]` the answer?
10. What if no loop had closed? Show `later-can-go`, then step through it.
11. Can the graph be broken with no node having two parents? Where must the extra edge point? Show `no-second-parent`, then step through it.

## Traps

- **Always returning the later of the two edges.** Ask: "Is there still a loop once that edge is out?" Let them run `later-edge-cycle`.
- **Returning the edge that closes a loop, whatever the parents.** Ask how many parents node 2 has once that edge is gone. Let them run `cycle-under-first-parent`.
- **Looking for a loop with the later edge still in.** `n` edges on `n` nodes always join two nodes twice somewhere, so this always finds a loop and returns the earlier edge. Let them run `min-triangle`.
- **Checking parents but not the walk from the root.** Every node can have at most one parent while a loop sits apart from the rest. Let them run `later-edge-cycle` on the version that tries each edge.
- **Trying the edges from the top of the list.** The first edge that can go isn't always the last. Let them run `tiny-cycle`.

## Prerequisites

- Directed graphs, parents and children.
- Union-find: joining groups, and checking whether two nodes are already joined.
