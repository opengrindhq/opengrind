## Scan back for the parent

The dashes say how deep each node is, but not which node it hangs from. A whole subtree may be written between a node and its parent.

Two facts narrow it down. The parent was written earlier, because every node comes before its children. And the parent is exactly one level up, so it has one dash fewer.

Several earlier nodes may have that depth. The nearest one is the parent. A farther one was already finished when the nearer one was written.

So read the string into nodes with their depths. Then, for each node, step back until a node one level up appears. The first child to arrive goes on the left, the second on the right.

The picture below runs this on example 4. Watch the grey nodes: they are looked at and passed over.

<figure data-figure="scan-back"></figure>

A node may step back past almost every node before it. That is O(n²) time in the worst case, hundreds of thousands of looks for 1,000 nodes. The nodes and their depths take O(n) space. This is fast enough here, but the grey nodes get looked at again and again.

## Keep the path on a stack

When a node arrives at depth `d`, every earlier node at depth `d` or deeper is finished. The walk has left those subtrees and never returns. So no later node can hang from them, and we can forget them for good.

What remains is the path from the root to the latest node, with one node for each depth. Call it `path`, so `path[d]` is the latest node at depth `d`.

For each new node at depth `d`:

1. Cut `path` until it has `d` nodes.
2. The last one left, at depth `d - 1`, is the parent. If `path` is empty, the new node is the root.
3. Hang the new node on the parent's left if that is free, otherwise on its right.
4. Add the new node to the end of `path`.

Nodes join and leave only at the end, so `path` is a stack.

The picture below runs the same example. Watch 12 and 3 arrive: each cuts the finished nodes, and its parent is then last. There is no search.

<figure data-figure="keep-path"></figure>

### Why the parent is always right

After the cut, `path` holds the latest node at every depth above `d`. The parent is the latest node at depth `d - 1`, so it is the last one.

The side is right too. The left subtree is written before the right one, and a lone child is always on the left. So the first child to arrive is the left child.

### Traps

Cutting one node too few leaves a sibling at the end of the path. On `1-2--3-4`, that hangs 4 under 2, but 4 is a child of the root.

Skipping the depths and using the node written just before fails after a leaf. On `6-2--1--4-9`, it hangs 4 under 1, but 4 belongs under 2.

A value may have many digits, so read digits until a dash or the end of the string.

### Cost

Let `L` be the length of the string. Each character is read once, and each node joins the path once and leaves at most once. That is O(L) time. The path holds one node for each level, so in a tree that is one long chain it takes O(n) space.
