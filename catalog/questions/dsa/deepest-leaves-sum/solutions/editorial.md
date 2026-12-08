## Walk the tree once per depth

Pick a depth, walk the whole tree, and add up the nodes at that depth. Do this for depth 0, then 1, then 2, and keep the sum from the last depth that had any nodes. This is correct, and it needs no queue. But a tree of 10,000 nodes can be 10,000 levels deep, and then the whole tree is walked about 10,000 times. Time O(n × h), where h is the height.

## Sum each level, keep the last one

Start with the root as the current level. Add up its values, then gather the children of every node in the level into the next level. Repeat. When the next level is empty, the current level is the deepest one, and its sum is the answer.

Each node is visited once, so the time is O(n). The space is the width of the widest level, because only the current and next levels are held at a time.

Here is the second example, `[2, 5, 7, 1, null, null, 3]`:

| Level | Nodes | Sum | Next level |
|---|---|---|---|
| 0 | 2 | 2 | 5, 7 |
| 1 | 5, 7 | 12 | 1, 3 |
| 2 | 1, 3 | 4 | none, so stop |

The answer is the sum of the last level, 4. The 5 and the 7 are not leaves, so they never count.

Adding the leaves across all depths is wrong, because a leaf higher up is not at the greatest depth. Returning only the last node's value is wrong, because the deepest level can hold several nodes that all count.
