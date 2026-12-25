## Scan the level for each node

A node's new number comes from nodes in other branches, and a tree gives no direct way to reach them. A node links only to its own children.

The simplest way is to make a list. Walk the tree once and record every node with its level and its parent. Then take each node in turn and look through the whole list for its cousins. They have the same level and a different parent.

Each total must use the old numbers. So we note every new number down first, and write them into the tree at the end.

The picture below runs this on the third example. Watch how few blue nodes each step finds, although it looks at the whole list.

<figure data-figure="scan-each-node"></figure>

This is correct, because every pair of nodes is checked. But 100,000 nodes make 10 billion checks. That is O(n²) time, which is too slow. The list takes O(n) space.

Much of that work is repeated. Two siblings have exactly the same cousins, and all nodes on a level add up numbers from the same level.

## Walk level by level with each sibling group's total

Finding the cousins is slow, but finding everyone else is easy. **A level holds only a node's cousins and its own group of siblings, the node included.** So we never look for the cousins at all:

> new number = total of the level − total of the node's sibling group

A sibling group is the children of one parent, so its total is quick to read from the parent. Adding up all the groups gives the level's total.

This is a breadth-first search: we hold one level of nodes in a list and use it to handle the level below. For each level there are two passes:

1. **Read.** For every parent, add up its children. Note that group's total, and add it to the level's total.
2. **Write.** For every group, subtract its total from the level's total. Give the result to each child in the group.

The picture below shows each write on the same example. The left tree keeps the old numbers, so you can check each sum. The row below it holds the totals noted in the read pass.

<figure data-figure="take-out-siblings"></figure>

The root has no parent, so no group ever writes to it. We set it to 0 at the start.

### Why the reading comes first

Suppose we skip the noted totals and add up a group just before each write. The first child is fine. Then its number has changed, and its sibling's group total includes the new one. The picture below runs that version on the tree 1 to 7.

<figure data-figure="read-too-late"></figure>

Both totals must be fixed before the first write on that level. Changing the parents' own numbers is safe, because we no longer need them. We only follow their links.

Another near-miss subtracts only the node's own number. That counts its sibling as a cousin. On the tree `[1, 2, 3, 4, 5]`, node 4 would get 5, but the right answer is 0.

### Cost

Each node is read once as a child, written once, and visited once as a parent. That is O(n) time. The lists hold the nodes of at most two levels, and a level can hold about half the tree, so it is O(n) space.
