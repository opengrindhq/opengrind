## Read each level into a list

The values that must trade places are far apart in the tree. The first and last nodes of a level have only the root in common, so no node can reach its partner through its own children.

The direct way is to lay each level out flat. Keep the level's nodes in a list, left to right. Read their values. On an odd level, turn the list of values around. Then write the values back into the same nodes, and gather the children for the next level. Walking a tree this way is called level order, or breadth-first search.

The picture below runs it on the third example. Watch the two rows under the tree: they differ only on odd levels.

<figure data-figure="by-level"></figure>

This is correct because the values move and the nodes don't. Each node keeps its place and its children, so the next level is gathered left to right as before.

**Time** is O(n) for n nodes, since each is read and written once. **Space** is O(n). The last level of a perfect tree holds just over half of all the nodes, and the list holds that whole level.

The list is the waste. We only need it to find each node's partner, and there is a way to reach the partner directly.

## Swap mirrored pairs on odd levels

Reversing a level makes its first and last values trade places, then the second and the last but one, and so on inwards. So each node trades with the one facing it, at the same distance from the middle.

Facing pairs lead to facing pairs. The root's two children face each other. Below any pair, there are two more:

- The **outer pair**: the left child of the left node, and the right child of the right node.
- The **inner pair**: the right child of the left node, and the left child of the right node.

So walk the tree with two nodes at a time, and pass the level number down. On an odd level, swap the two values. On an even level, change nothing. Either way, go on to the outer pair and the inner pair. The rule calls itself, so the code is a short recursion.

The picture below runs it on the same tree. Watch the bottom level: each swap settles one place from each end.

<figure data-figure="facing-pairs"></figure>

### Why it's correct

Every node below the root has exactly one partner, and the recursion reaches each pair once. So every value on an odd level moves once, to the place the reversal gives it. The swap changes values and no links, so the pairs below are still the right ones.

Three mistakes come close:

- **Swapping whole subtrees.** If every node's two children trade places, the even levels are reversed too. On the test `seven-ascending`, level 2 comes back as 7, 6, 5, 4 and should stay 4, 5, 6, 7.
- **Stopping at an even level.** It has nothing to swap, but the level below it does. On `fifteen-deep`, level 3 would never change.
- **Counting the root as level 1.** Then level 2 is reversed and level 1 is not.

### Cost

**Time** is O(n): each node is in one pair, and each pair takes constant work. **Space** is O(log n), because one call stays open for each level, and a perfect tree of n nodes has about log n levels. The largest tree here has 14 levels.
