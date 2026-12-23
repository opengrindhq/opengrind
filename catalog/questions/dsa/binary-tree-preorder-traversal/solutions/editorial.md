## Join the lists from each subtree

Writing a node before its children is easy. The hard part is the right child: it must wait until the whole left side is written, however big that is.

The definition can do the work for us. A node's list is its own value, then its left subtree's list, then its right subtree's list. So ask each child for its list by recursion, and join the three parts. An empty tree gives an empty list.

The picture below does this on the first example, one join at a time. Each new row of the grid is the list one node builds.

<figure data-figure="join-lists"></figure>

It is correct, because each join follows the definition of preorder. But the columns show the waste. A value is copied again by every node above it.

With `n` nodes and a tree `h` levels high, that is O(n × h) time. On a chain of 100 nodes it means about 5,000 values written. That is fast enough for this limit, but a longer chain would hurt: twice the length costs four times the work. The space is O(n): the lists waiting to be joined at any moment belong to separate parts of the tree.

## Walk with a stack of nodes still to visit

We only need to write each value once, at the right moment. For that, something must remember the right children while we work on the left.

A stack does this, because the last thing put on it is the first one taken off. Put the right child on first and the left child on top. Everything below the left child then goes on top of the right child too, so the right child can't come out early.

So start with the root on the stack. Take the top node and write its value. Push its right child, then its left child, skipping one that is missing. Repeat until the stack is empty.

Watch node 7 in the picture below. It goes on the stack in the first step and stays at the bottom until 2, 1 and 3 are written.

<figure data-figure="stack-walk"></figure>

This is depth-first search with an explicit stack. The usual recursion, which writes a node and then calls itself on the left and the right, does the same thing. There the language keeps the waiting nodes for you.

### Why the order is right

Each node on the stack stands for its whole subtree, still unwritten. From top to bottom, the subtrees are in the order they must be written. Taking a node replaces its subtree with the node itself, then its left side, then its right side. That is preorder, so the order on the stack still holds.

### The trap

Pushing the left child first feels natural, and it is wrong. The picture below tries it on `[1, 2, 3]`.

<figure data-figure="left-pushed-first"></figure>

The right child lands on top, so it is written before the left one.

### Cost

Each node is pushed once and taken once, so this is O(n) time. The stack holds at most one waiting right child for each level, plus the node on top. That is O(h) space, besides the answer itself.
