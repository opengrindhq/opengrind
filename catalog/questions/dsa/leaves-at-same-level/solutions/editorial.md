## Climb from every leaf

The list holds no depths and no links. It holds values and `-1` marks, so we first need a way to move around the tree.

The statement says where a node's children are: real node `k` has its children at entries `2k + 1` and `2k + 2`. Turn that around. The parent of entry `j` is real node `(j - 1) / 2`, rounded down. So any node can find its parent.

That gives a simple plan. Keep a list `reals` of the entries that hold real nodes. For each leaf, climb from parent to parent until the root, and count the steps. That count is the leaf's depth. Then see whether the leaves gave one depth or several.

The picture below climbs from each leaf of the fourth example. Watch the last two climbs, from 50 and 90: both go through 75 and 60.

<figure data-figure="climb"></figure>

It is correct, but it climbs the same links again and again. Picture a chain of 50,000 nodes with a full tree of 49,999 more at its end. About 25,000 leaves would each climb 50,000 steps or more. That is over a billion steps, so the worst case is O(n²) time.

## Depth from the parent

A leaf doesn't need the whole climb. It needs one number, the depth of its parent.

In level order, a parent always comes before its children. So go through the real nodes in list order and write down each depth. When a node asks for its parent's depth, that depth is already there. Add one, and the node is done.

The picture below does this on the same example. Watch 90 in the last step: it reads the depth of 75 and climbs nothing.

<figure data-figure="give-depths"></figure>

Now go through the nodes once more and look at the leaves. A node is a leaf only when both of its entries are `-1`. Put the depth of each leaf in a set, which keeps every different value once.

<figure data-figure="check-leaves"></figure>

If the set holds one depth, all the leaves agree, and the answer is `true`. Here it holds 2 and 3, so the answer is `false`. This way of going through a tree, one level after another, is breadth-first order. The list already comes in that order.

### Why it is correct

The root's depth is 0 by definition. Every other node is one deeper than its parent, and that parent's depth was written earlier. So every depth is right. The second pass looks at every node, so no leaf is missed.

Three slips are common:

- **Using the entry as the node's number.** The children of entry `j` are not at `2j + 1` and `2j + 2`, because the `-1` entries before it aren't counted. In the fourth example, 75 is entry 6 but node 4. That slip never reaches 50 or 90, and wrongly returns `true`.
- **Calling a node with one child a leaf.** In the first example, 2 has one child. Counting it as a leaf adds depth 1 to the set, and the answer comes out `false` instead of `true`.
- **Comparing only the leftmost and the rightmost leaf.** A leaf between them can be deeper. The test `first-last-trap` has leaves at depths 2, 3 and 2.

### Cost

Finding the real nodes, writing the depths and checking the leaves are three passes over the list. Each does constant work per entry, so this is O(n) time. The entries of the real nodes and their depths take O(n) space.
