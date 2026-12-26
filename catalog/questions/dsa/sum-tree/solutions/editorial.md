## Note every total, then write

A node's new value needs its children's original values. But the children change too, so a value can be gone before its parent has read it.

The plain way around this is to build a second tree. Fill it with the new values and leave the first one untouched. That is correct, and it takes O(n) time. But it makes a whole new tree, links and all, only to hold one new number per node.

**So keep only those numbers.** Work out every node's total, the sum of its children, while the tree is untouched. Write the totals in afterwards. This is still O(n) time and O(n) space, like the second tree. It saves only the new nodes and links.

It takes four passes:

1. **List.** Walk the tree with a stack, a pile where the last node put on comes off first. Put every node in a list. Any order will do.
2. **Read.** For each node in the list, add up its children and note the total.
3. **Write.** Put each total into its node.
4. **Answer.** Walk the changed tree in preorder and list its values.

The picture below shows the second pass on the first example. Watch the tree: its numbers never change.

<figure data-figure="note-totals"></figure>

Now nothing has to be read from a child again. The picture below writes the totals in.

<figure data-figure="write-totals"></figure>

### Listing in preorder

The answer needs the node first, then its left side, then its right side. The stack gives back the last node put on it. So the right child goes on first and the left child on top of it. The picture below shows the order that comes out.

<figure data-figure="list-preorder"></figure>

Put the left child on first and the two sides come out swapped. `example-1` would then give 5, 0, 9, 0, 0.

### Why it is correct

Every total is noted before the first write, so it is made of original values. Every node is in the list once, so every node gets its own total. The order of the list never matters.

### The traps

The first trap is writing too early. The picture below finishes the children first and writes each node at once.

<figure data-figure="write-too-early"></figure>

This makes every node 0, in every tree. `chain-three` catches it.

The danger is in the order. Going from the root down, a node can be written at once, because its children have not changed yet. Noting all the totals first means you never have to think about the order.

The second trap is adding everything below a node, not only its children.

<figure data-figure="count-too-deep"></figure>

`grandchild-trap` catches this one.

Two smaller slips: a leaf must become 0, not keep its value, and a missing child must be checked for before it is read. `example-3` has both.

### Cost

**Time** is O(n). Each pass handles each node once.

**Space** is O(n), for the list of nodes, the totals and the stack.

The tree can be a chain of 10,000 nodes. A recursive walk would then be 10,000 calls deep, which can overflow the call stack. The loops with a stack avoid that.
