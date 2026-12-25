## Search the tree for each node's parent

Whether a node counts depends on a value two levels above it. But a node only has links down to its children. It can't look up.

The simplest way is to search. Start at the root and look at nodes until you reach the one whose child is our node: that is the parent. Search again for the parent's parent. If that grandparent has an even value, add our node's value.

The picture below does this on the first example. Each node a search checks is one look. Watch the count of looks grow under each node.

<figure data-figure="search"></figure>

It is correct, because each node has only one parent, and the search finds it. But every search starts again at the root. The tree has 7 nodes, and the searches took 41 looks.

On a single line of 10,000 nodes, that becomes about 100 million looks. So the time is O(n²). The nodes waiting in a search take O(h) space, where `h` is the height of the tree.

## Walk down once, carrying the parent and grandparent values

The searches keep finding the same thing again. To reach any node, a walk from the root has already passed its parent and its grandparent.

So don't look up. Let each node hand two values to its children: its own value, and its parent's value. For a child, those are exactly its parent's value and its grandparent's value.

At every level the two values shift by one. The node becomes the parent, the parent becomes the grandparent, and the old grandparent is dropped. Nothing further up can matter to the child.

The root has nothing above it. Give it 1 for both values. That is odd, so it never makes a node count.

The walk keeps a stack, a pile where the last entry put on comes off first. Each entry is a node with its two values. The picture below runs this on the fourth example, a tree with an odd grandparent in it. Watch the values each child waits with.

<figure data-figure="carry"></figure>

Going down one branch before coming back to the next is called a depth-first walk.

### Why it's correct

Every node except the root is put on the stack once, by its own parent. The parent knows both values, so the child always gets the right ones. Each node is then checked once, against its own grandparent.

Three slips break it:

- **Checking the parent's value.** On `trap-parent-parity`, a line of 5, 4, 8, the 8 has an even parent but an odd grandparent. This slip returns 8, and the answer is 0.
- **Walking only the left side.** On `trap-right-side`, `[2, 5, 6, null, null, 9, 1]`, the nodes that count hang under the right child. This slip returns 0, and the answer is 10.
- **Starting the root's values at 0.** Zero is even, so the root counts. On `lone-node`, `[9]`, this slip returns 9, and the answer is 0.

### Cost

Each node goes on the stack once and comes off once, with constant work. So the time is O(n) for `n` nodes.

At most about one node waits for each level, so the space is O(h). The walk is a loop, so a line of 10,000 nodes can't run out of recursion.
