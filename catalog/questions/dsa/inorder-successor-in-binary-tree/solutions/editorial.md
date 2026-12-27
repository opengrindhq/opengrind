## Write out the whole order

The next node can be below the target or far above it. The target has no link to its parent, so we can't climb from it.

The plain way is to do the traversal the question describes and write every value down. Visit a node's left side, then the node, then its right side. A pile called `pending` holds the nodes still waiting for their left side to finish. The last node put on is the first taken off, which makes it a stack.

When the list is complete, find the target in it. The answer is the value after it, or -1 if the target is last.

The picture below runs this on the fourth example. Watch what is written right after 8, the target.

<figure data-figure="whole-order"></figure>

It is correct, because the list is the traversal itself. But it stores all `n` values to use only two of them. It also walks on after the answer is written. That is O(n) time and O(n) space.

## Stop one node after the target

The answer is the first node visited after the target, so we don't need the list. We only need to remember whether the target has been visited.

Walk the tree the same way, with one flag, `found`, that starts as false. Each time a node comes off `pending`, do two things in this order:

1. If `found` is true, this node is the answer. Return its value.
2. If this node is the target, set `found` to true.

Then go to the node's right child and carry on. If the walk ends with no return, the target was last, so return -1.

The picture below runs this on the same tree. Watch `found` turn true at 8, and see which node comes off the pile next.

<figure data-figure="stop-after-target"></figure>

Node 8 has no right child, so its answer is above it. Its parent 7 and then 9 were visited before it, because 8 is on their right. Node 6 was still waiting, because 8 is on its left. The pile holds exactly the nodes still waiting, with the nearest one on top.

### When the target has a right side

Then the answer is below the target. The next node is the first one visited on that right side. To reach it, go right once, then left as far as you can. The code already walks this way, so it needs no second case. The picture below shows it on a tree whose root, 30, is the target.

<figure data-figure="right-side-first"></figure>

### Why it is correct

The walk visits nodes in inorder, and `found` turns true exactly at the target. So the next node off the pile is the next one in the order.

Three near-misses break this:

- **Looking only below the target.** With root 2, left child 1 and target 1, this returns -1. The answer is 2, above the target.
- **Returning the next larger value.** That works in a search tree. Here, in the tree of the last picture, no value is larger than 30, but 15 comes next.
- **Setting `found` before testing it.** Then the target returns itself. In the first example that gives 4, and the answer is 5.

### Cost

Each node goes on the pile once and comes off once, at most. If the target is near the end, the walk visits almost every node, so this is O(n) time. The pile holds nodes from a single path down the tree, so it takes O(h) space, where `h` is the height. That is about log n for a balanced tree and `n` for one long chain.
