## Record the depth and parent of x and y in one walk

Whether two nodes are cousins depends on what is above them. But a tree node links only down to its children, never up.

The question asks for two things: the same depth, and different parents. It is tempting to check just one. Each one fails alone.

### One fact is not enough

Say we compare only the depths. The picture below does that on the first example. Watch the last step: `1` and `4` are equally deep, but they share a parent.

<figure data-figure="depth-only"></figure>

Now compare only the parents. On the tree below, `40` and `30` have different parents, so this shortcut says true. But `40` is one step lower.

<figure data-figure="parents-only"></figure>

So we need both facts, for both nodes.

### Hand both facts down

When we step from a node to its child, we already know both facts about the child. Its parent is the node we are on. Its depth is this node's depth plus one.

So walk the tree once from the root, and hand each child its depth and its parent. When the walk reaches `x` or `y`, write down what it was handed. At the end, compare the depths and the parents.

The picture below runs this on the second example. Watch the notes beside the tree. They fill only when the walk reaches `x` or `y`.

<figure data-figure="one-walk"></figure>

This order, going all the way down one branch before the next, is called depth-first search.

### Why it's correct

The walk visits every node, so it always meets both `x` and `y`. No two nodes share a value, so each match is the right node, and comparing parents by value is safe.

The root is at depth 0, and every step down adds one. So the depth handed to a node is its real depth. The final check is then exactly the question's rule.

Two details are easy to get wrong:

- **The root has no parent.** In the third example, `y` is the root. Give it a parent value no node can have, such as `None` or `-1`. No other node is at depth 0, so the answer is false whenever `x` or `y` is the root.
- **Cousins here need not share a grandparent.** In a family tree they would. In the test `far-cousins`, `8` and `15` have different grandparents, `2` and `3`, and the answer is still true.

### Cost

Each of the `n` nodes is visited once, with constant work, so the time is O(n).

The notes hold two entries. The rest of the space is the recursion, one waiting call for each node on the path down. That is O(h), where `h` is the height of the tree. When every node has one child, `h` is `n`.
