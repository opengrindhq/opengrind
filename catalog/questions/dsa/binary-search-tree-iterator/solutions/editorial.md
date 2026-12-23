## Collect every value up front

The values must come out in ascending order, one per call. But they are spread over the tree, and the smallest one is not at the root.

Look at any node. Every value in its left subtree is smaller, and every value in its right subtree is larger. So in sorted order the node comes right after its whole left subtree and right before its whole right subtree.

A walk that follows this rule everywhere meets the values in ascending order. It takes the left subtree, then the node, then the right subtree, and is called an in-order walk. The simplest iterator does the whole walk in the constructor and keeps the values in a list. Then `next` reads one place along, and `has_next` checks whether any places are left.

The picture below runs the constructor on the last example. Watch the list: it holds the whole tree before the first call.

<figure data-figure="write-all"></figure>

It is correct, but it does all the work early. Building takes O(n) time and O(n) space, even if the caller only wants two values. We want to keep far less than the whole tree.

## Walk on demand with a stack

The walk doesn't have to run to the end. It can stop after each value and carry on at the next call. To carry on, it only needs the nodes it passed on the way down and hasn't returned yet.

Keep those nodes on a stack, a pile where the last one added comes off first. The constructor starts at the root and goes left, putting each node on. The last one has no left child, so it is the smallest value, and it is on top.

Each `next` takes the top node off. The values after it are in its right subtree, if it has one. So start at its right child and go left again, putting each node on. Then return the value taken. `has_next` only asks whether the stack is empty.

The picture below runs the same example, one call per step. Watch the top of the stack: it is always the next value up.

<figure data-figure="paused-walk"></figure>

At its fullest the stack holds three nodes, not all six.

### Why nothing is missed

Two things are true of the top node after every call. Its whole left subtree has been returned, or it has none. And every node under it on the stack is larger, because the top node is in that node's left subtree. Values not reached yet are larger too: each is in the right subtree of a node still on the stack. So the top is the smallest value left.

The step people forget is the right subtree. The picture below takes the top off and stops there. On the first example it returns 10 where 7 was due.

<figure data-figure="right-side-lost"></figure>

The test `right-spine-trap` catches this too. The other near-miss is returning a node before its left subtree, a pre-order walk. On `preorder-trap` its first value is the root, 4, but the smallest is 1.

### Cost

One `next` may put many nodes on the stack, and another may put on none. But each node goes on once and comes off once. So returning all `n` values takes O(n) time in total, which is O(1) per call on average. A single `next` can take O(h), where `h` is the height of the tree, and so can the constructor. `has_next` is always O(1).

The nodes on the stack all lie on one path down from the root, so the space is O(h). In a balanced tree of 100,000 nodes that is at most 17. In a tree that is one long chain to the left, `h` is `n`, and the constructor puts every node on.
