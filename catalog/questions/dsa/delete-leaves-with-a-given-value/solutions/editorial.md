## Sweep again until nothing changes

Cutting a leaf is easy. The hard part is that a cut can turn its parent into a leaf, and that parent may hold the target too.

The simplest way is to keep looking. Sweep over the whole tree and cut every leaf that holds the target. Then sweep again, because the cuts may have left new target leaves. Stop when a sweep cuts nothing.

The picture below runs this on the fourth example. Each step is one sweep. Watch the `4` on the left: it becomes a leaf only after the first sweep.

<figure data-figure="sweeps"></figure>

This is correct, because it stops only when no target leaf is left. But every sweep looks at the whole tree to find a few new leaves. Here the three sweeps look at 13 nodes, in a tree of six.

A long chain is the worst case. With 3,000 nodes, all targets except the root, each sweep cuts one node. That takes 3,000 sweeps and about 4.5 million looks.

The time is O(n × h), where h is the height of the tree. The space is O(n): the nodes waiting take O(h), and the list of one sweep's cuts can hold half the tree. At this size it is fast enough, so it is a fair first answer.

## Visit children before parents

The second sweep is needed only because a parent was judged too early. A cut changes nothing except the node just above it. So judge every node after its children, and one look at each is enough.

First we need an order. Keep a stack, a pile where the last node put on is the first taken off. Take a node off, write it in a list, and put its children on the stack. The picture below builds the list for the same tree.

<figure data-figure="list-nodes"></figure>

A node's children join the stack only when the node itself is written down. So every parent comes before its children, and the list read backwards has every child before its parent.

Now walk the list from its end. At each node, clear the link to any child that is gone. If no child is left and the node holds the target, mark it as gone. In the picture below, watch the `4` on the left: its two children go first, so one look settles it.

<figure data-figure="settle"></figure>

Judging children before their parent is called a post-order, or bottom-up, walk. You can also write it as a recursive function that returns the node, or nothing if it goes. That is shorter. But this tree can be 3,000 nodes deep, and Python stops at about 1,000 nested calls by default.

### Why it is correct

A node's fate depends on its value and on which of its children stay. When the walk reaches a node, its children have been judged for good. So its own judgement is final too, all the way up to the root.

### Two near-misses

The first is one walk that judges each parent before its child. The picture below runs it on `[4, 7, null, 7, null, 7]` with target `7`.

<figure data-figure="one-walk"></figure>

The second is to return the root without checking it. On `[2, 2]` with target `2`, both nodes go, and the answer is an empty tree.

### Cost

Each node is listed once and judged once, so the time is O(n). The list, the stack and the marks each hold at most n nodes, so the space is O(n).
