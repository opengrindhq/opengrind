## Pattern

Walking up a tree from a node, one parent at a time, to find where two nodes' routes to the root meet.

## Key insight

Every node has exactly one parent, so each node has exactly one route up to the root. The two routes can meet only once and share everything above that point. The path is the part of the first route up to the meeting node, then the part of the second route back down.

## Questions that lead there

1. How many parents does a node have? How many routes up to the root does that give?
2. If you wrote both routes out, where would they first look the same?
3. The route above that point is shared. Does the answer need any of it?
4. How do you find that point when the two nodes are at different depths?
5. Once the depths match, what happens to the gap if you climb both nodes one step?
6. What do you keep on the way up, and how do you join the two halves?

## Traps

- **Going through the root.** Ask: must the route pass through the root? Let them run `cousins-trap`.
- **Dropping an end node.** Ask: is the first node itself on the path? Let them run `two-nodes`.
- **Equal nodes.** Ask: how many nodes lie on the path from a node to itself? Let them run `same-node-trap`.

## Prerequisites

- Arrays used as parent links, following one index to the next.
- Following a chain of pointers until it ends.
