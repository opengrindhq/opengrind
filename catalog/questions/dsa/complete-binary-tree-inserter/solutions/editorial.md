## Search from the root on every insert

The new node must go in the first free spot, but nothing in the tree says where that spot is.

So look for it. Read the tree level by level, left to right. The first node missing a child is the parent, and its left side fills before its right.

To read in that order, keep the nodes still to read in a queue, a line where the first one in is the first one out. Start with the root. A node that already has two children sends both to the back of the line.

The picture below runs four inserts on the tree of the first example. Watch the rows of looks: every insert starts at the root again, so four inserts take 12 looks.

<figure data-figure="search-again"></figure>

It is correct, because every node before the parent was full. But about half of a complete tree's nodes have two children, and each insert reads past all of them. That is O(n) time per insert, for a tree of `n` nodes. The queue also grows to O(n) space. We should not have to find the same full nodes again.

## Number the nodes in level order

A complete tree has no gaps. So if we number the nodes level by level from 0, the number of nodes already tells us where the next one goes.

Keep the nodes in a list, in that order. The constructor builds it once. It reads the list from the front, and adds each node's children to the back.

<figure data-figure="list-nodes"></figure>

Now we need the parent of a new node without searching. The picture below shows where every node's children sit in the list. Watch the pairs fill the places in order.

<figure data-figure="child-places"></figure>

The children of position `p` sit at `2p + 1` and `2p + 2`. Going backwards, the parent of position `k` is at `(k - 1) // 2`, where `//` divides and rounds down. A binary heap stored in an array uses the same rule.

An insert is now a sum and one look at the list. The new node takes position `k`, the length of the list before the insert. Its parent is at `p`. If that parent has no left child, the new node goes left, otherwise right. Then it joins the end of the list.

The picture below runs four inserts from the same starting tree. The search took 12 looks for them, and here each takes one. Before the last one, the bottom level is full, so 6 starts a new level. The same sum handles it.

<figure data-figure="insert-by-position"></figure>

### Why it's correct

The list starts in level order, and the first free spot is always the next place in that order. So adding the new node to the end keeps the list right for the next insert. With no gaps, the sum always finds the true parent.

Two slips break this:

- **Using `k // 2` for the parent.** On a tree with only 7, insert 4 and then 6. The second insert has `k = 2`, so it picks position 1 and returns 4. The answer is 7.
- **Not adding the new node to the list.** Then `k` never grows. On `[4, 9]`, insert 1 and then 2. Both calls return 4, but the second should return 9.

There is another good way: keep only the nodes that still have room, in a queue. The front one is the next parent. The trap there is letting a parent leave too early, as in the picture below.

<figure data-figure="retired-early"></figure>

### Cost

The constructor reads each of the `n` starting nodes once, so it takes O(n) time. Each insert does one sum, one look and one append, so it takes O(1) time on average. The list holds every node, so the space is O(n).
