## Walk the tree once per round

The leaves of a tree can sit at very different depths, and every round changes which nodes are leaves. The simplest way is to do just what the question says.

Walk the tree from the left and collect every node with no children. Cut those nodes off. Then walk what is left, and repeat until the tree is empty.

One detail needs care. A node is a leaf only if it had no children when the round began. So check a node before going down to its children. If the check comes after they are cut, every parent looks like a leaf. On `example-1` that slip puts all five nodes in one round.

The picture below runs this on the third example. Watch the grid beside the tree: it has a row for each round, and shows the nodes that round walked.

<figure data-figure="rounds"></figure>

It is correct, but it repeats itself. Most rounds here cut one node, yet each round walks everything still in the tree.

A tree with `n` nodes and `h` levels takes `h` rounds, so the time is O(n × h). The worst tree is a chain, where every node has one child. Then `h` equals `n`, and the time is O(n²). For at most 100 nodes that is still fast. The lists and the recursion take O(n) space.

## File every node into its round in one walk

Do we have to play the rounds out? Ask one node how many rounds pass before it is a leaf. A leaf waits 0 rounds. Any other node must wait until both its children are gone, and the slower child decides.

The picture below works that number out from the bottom up. Watch the node 2, whose two children leave in different rounds.

<figure data-figure="waits"></figure>

So a node waits one round more than its slower child. This number is the node's **height**: the number of steps down to the deepest leaf below it. A node's height tells us its round, so nothing has to be cut.

A node needs its children's heights first. So we walk the left side, then the right side, and then handle the node itself. This order is called post-order. A missing child counts as height -1, which gives a leaf -1 + 1 = 0.

Each node then adds its value to the list with its height as the index. List 0 is the first round. The picture below runs the walk. Watch each node take the larger of the two numbers under it and add one.

<figure data-figure="one-walk"></figure>

### Why it's correct

**The round is right.** A node becomes a leaf when its last child goes. That child is the one with the larger height, so the node goes exactly one round later.

**The order is right.** Two nodes in the same list have the same height, so neither is below the other. One is wholly to the left, and the walk handles it first.

**No list is skipped.** A node of height 3 has a child of height 2, which was filed before it. So a new list is always the next one.

### The traps

- **Using the depth from the root.** Leaves at different depths go in the same round. On `uneven-depth`, grouping by depth puts 9 with 6, but 9 is a leaf and goes first.
- **Following only the left child.** On `right-taller`, the root's left child is a leaf but its right child is not. Looking only left files the root 5 with its own child 8.
- **Walking the right side first.** The heights are the same, but each list comes out backwards. On `two-leaves` the first round reads 8, 3 when it should be 3, 8.

### Cost

Each node is handled once with constant work, so the time is O(n). The lists hold every value once, which is O(n) space. The recursion goes as deep as the tree, which adds O(h).
