## List the nodes, then link them

The chain replaces the very links we need for reading the tree. Point a node's right link at its left child, and we lose the way to its old right subtree.

The simplest cure is to finish reading before changing anything. Walk the tree in pre-order: a node, then its whole left subtree, then its whole right subtree. Write each node into a list as it is read. A stack holds the nodes still to read. Push the right child before the left, so the left one comes off first.

Then go down the list. Clear each node's left child, and point its right link at the next node.

The picture below runs this on the first example. Watch the tree fill up first, then the arrows join the list.

<figure data-figure="list-then-link"></figure>

It is correct because the list is the chain, already in order. Every node is read once and linked once, so this takes O(n) time. The list holds all n nodes, which is O(n) extra space. That list is what we want to avoid.

## Splice the left subtree into the right side

Look at one node with two subtrees. In pre-order, its right subtree is read only after everything in its left subtree. So the right subtree can hang below the left one, and the order stays the same.

It hangs from the left subtree's **rightmost node**: start at the left child and go right until there is no right child. The picture below does this for the root of the fourth example.

<figure data-figure="one-splice"></figure>

Now the right subtree is safe, and the left subtree can move into the right slot. Joining it in like this is called a splice.

After the splice, the node has no left child, and its right child is the next node of the chain. So step right and do the same there. A node with no left child needs no work. The picture below runs the whole loop. Watch the row under the tree: it is the pre-order, and no step changes it.

<figure data-figure="splice-down"></figure>

### Why it's correct

Every splice keeps the pre-order the same, and leaves the current node with no left child. The walk then steps right, so it reaches every node. At the end no node has a left child, and pre-order simply follows the right links.

The rightmost node isn't always the last one read in the left subtree. Node 7 still had 6 on its left when 20 was hung from it. That is fine: 6 is read before anything on 7's right. When the walk reaches 7, a splice of its own puts 6 in between.

The trap is moving the left subtree before the right one has a new home. On `[10, 5, 20, 2, 7, 15, 30]`, that loses 20 and everything under it. Hang the right subtree first, then move the left one, then clear the left link.

### Cost

The inner loop looks as if it could make this O(n²). But the nodes it passes lie on a left subtree's right edge, and the splice moves that whole edge onto the chain. No later search passes them again. So each node is passed by at most one search and handled once by the main walk, which is O(n) time in total.

Only two pointers are kept, so the extra space is O(1). There is no recursion either, so a tree 2,000 levels deep is no problem.
