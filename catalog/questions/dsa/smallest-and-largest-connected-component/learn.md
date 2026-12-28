## Pattern

Union-find with a size at each root: every edge merges two groups or changes nothing.

## Key insight

One node, the root, stands for its whole group and holds its size. A merge is then one new link and one addition. At the end, only the roots' sizes are true, and a root of size 1 doesn't count.

## Questions that lead there

1. Show `question`. Which nodes belong together, and how big is each group?
2. Which node is left out of the answer, and why?
3. Read the edges one at a time. What can one edge do to the groups you have so far?
4. Say every node carries its group's label. What does a merge cost, with 100,000 nodes in the group?
5. What if one node spoke for the whole group? What would have to change when two groups merge?
6. Where would you keep the group's size, and what happens to it in a merge? Show `merge`, then step through it.
7. Stop at the edge 3–0. Both ends lead to one root. Why must the size stay the same?
8. All the edges are read. Which stored sizes can you trust? Show `read-sizes`, then step through it.
9. Node 2 still holds a size of 2. Where did that number come from?

## Traps

- **Counting a node that is alone.** Ask: "What does a node with only a loop do to the smallest?" Let them run `only-loops-but-one`.
- **Reading every stored size, not only the roots'.** A node that went under another keeps its old size. Let them run `example-4`.
- **Adding sizes when both ends already share a root.** The group is added to itself. Let them run `repeated-edges`.
- **Linking the two nodes instead of their roots.** The rest of one group is left behind. Let them run `example-4`.
- **Sizing an array by the largest label.** Labels go up to a billion. Ask how many different nodes there can be, then let them run `far-ids`.

## Prerequisites

- Maps from a key to a value.
- What an undirected graph is, and what it means for two nodes to be connected.
