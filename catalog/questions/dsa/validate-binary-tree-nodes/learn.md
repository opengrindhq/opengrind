## Pattern

Check the shape of a structure before trusting it. Count the arrows into each node, then walk once from the only node with none.

## Key insight

A tree has exactly one node with no parent, and every other node has exactly one. Parent counts check that and find the root. A loop cut off from the root passes the counts too, so walk down from the root and check that it reaches all n nodes.

## Questions that lead there

1. Show `question`. Which node is the root here, and how can you tell?
2. With no cleverness at all, how would you find the root? Show `every-root`, then step through it.
3. What are the two ways a start can fail? Show `no-root`, then step through it.
4. How much work is that for a chain of 10,000 nodes?
5. How many arrows point at the root? How many point at every other node?
6. How could you get those numbers from the two child lists? Show `count`, then step through it.
7. What does a count of 2 tell you? Do you need a walk to be sure? Show `two-parents`, then step through it.
8. In `count`, one node has no parent and the rest have one each. Is that enough to say it is one tree?
9. Where would you start a walk, and what would you check at the end? Show `walk`, then step through it.
10. Why does this walk not need to remember which nodes it has met? Show `whole-tree`, then step through it.

## Traps

- **Stopping after the parent counts.** Ask: "Can a group of nodes point only at each other?" Let them run `cycle-with-extra-root` and `self-loop`.
- **Assuming node 0 is the root.** Ask: "Could the root be any node?" Let them run `root-not-zero`.
- **Skipping nodes already seen, with no check for two parents.** The walk still reaches every node, so the shared child goes unnoticed. Let them run `double-claimed-child` and `same-child-twice`.

## Prerequisites

- Walking a tree or graph with a stack or a queue.
- Counting with an array indexed by node number.
