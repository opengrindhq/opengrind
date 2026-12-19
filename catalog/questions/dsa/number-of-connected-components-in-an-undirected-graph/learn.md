## Pattern

Start with every node a group of its own, then let the edges join groups one at a time, counting the joins.

## Key insight

Every edge either joins two separate groups, which leaves one fewer, or links two nodes that are already together, which changes nothing. So the answer is `n` minus the edges that really join. Union-find tells the two cases apart by comparing the roots of the edge's ends.

## Questions that lead there

1. Show `question`. If there were no edges at all, how many groups would there be?
2. What does one edge do to that number? Can an edge ever do nothing? Look at the last edge of `question`.
3. Give every node a label, and let a group be the nodes that share one. What must happen to the labels when an edge links two groups? Show `relabel`, then step through it.
4. On the last step of `relabel`, why does nothing change? How do you get the answer from the labels at the end?
5. How many labels does one join read? With 2,000 nodes, how much work is that?
6. What if each node only pointed at a parent in its group, and one node, the root, named the group? How would you find a node's group?
7. With roots, how do you join two groups in one write? Show `join`, then step through it.
8. Watch `groups` in `join`. Why does it start at `n`, and when does it drop?
9. On the last step of `join`, the parent of node 0 changes even though nothing is joined. Why is that safe, and what does it save?

## Traps

- **Counting every edge as a join.** Ask: "What does the third side of a triangle do?" Let them run `triangle`.
- **Counting only groups that have an edge.** Ask what happens to a node with no edges. Let them run `loose-tail`.
- **Starting the count at zero.** Ask how many groups a graph with three nodes and one edge has. Let them run `one-link-two-loose`.
- **Joining the two ends, not their roots.** Setting the parent of one end to the other end cuts that end away from its old group. Ask what happens to the nodes whose parents led to it.

## Prerequisites

- Lists of pairs and a single pass over them.
- Following a chain of references until it stops.
