## Pattern

One depth-first walk, with a stack of the nodes that have no group yet. Each node keeps a low, which says how far back its part of the walk can get. This is Tarjan's algorithm. Each group is then tested for a cycle as it closes.

## Key insight

When a node finishes with its low equal to its number, it is the first node reached in its group. Everything above it on the stack can get back to it, so the stack down to that node is the whole group. The group is cyclic when it has two or more nodes, or when its only node has an edge to itself.

## Questions that lead there

1. Show `question`. Pick two nodes. How would you decide whether they belong to the same group?
2. Node 2 has an edge to 3. Why is that not enough? Show `there-and-back`, one stage at a time.
3. Node 5 is a group too. Why doesn't it count?
4. How would you find every group with no cleverness at all? How much work is that for 100,000 nodes and 200,000 edges?
5. Now walk the graph once, going deeper first. When you meet an edge to a node you came through, what have you found?
6. Give each node a number when it is first reached. What single number could a node keep to say how far back its part can get?
7. Show `one-walk`, then step through it. At each new node, ask what its low starts as. Each time a group comes off, ask which two numbers were compared.
8. Node 2 has low 0 and number 2. Why does it stay on the stack when node 3 comes off?
9. Node 0 finishes with its low equal to its number. Who is in its group, and how do you know each of them can get back?
10. A group of one comes off. What do you check before you count it? Show `edge-to-itself`.
11. What would go wrong if you kept only the largest group? Show `size-alone`.
12. An edge leads to a node that already left the stack. What should the walk do with it, and why?

## Traps

- **Counting a node that stands alone.** Ask: "You are at this node. Can you leave it and come back?" Let them run `dag-singletons`, then show the picture "The wrong idea, looking only at size".
- **Counting only groups of two or more.** Ask what an edge from a node to itself makes. Let them run `example-3`.
- **Forgetting to pass a low back when a node finishes.** Ask how node 1 learns that node 2 found a way back. Let them run `example-1`.
- **Treating an edge into a closed group as a way back.** Ask what a node can learn from a group that has already closed. Let them run `random-graph`.
- **Ignoring directions.** Ask whether a chain of one-way edges is one group. Let them run `dag-chain`.
- **Walking from node 0 only.** Ask what happens to a node that 0 can't reach. Let them run `loop-loses-to-ring`.
- **Recursing on a long path.** Ask how deep the calls go when one cycle holds every node. Point them to `big-ring`.

## Prerequisites

- Depth-first search on a directed graph, written with a loop.
- Stacks, and taking several items off one at once.
- Edge lists: storing, for each node, the nodes its edges lead to.
