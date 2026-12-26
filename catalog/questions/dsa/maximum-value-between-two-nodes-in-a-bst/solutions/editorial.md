## Walk the whole tree

The nodes in range can be anywhere in the tree. A node out of range can even have some of them under it. So the direct way is to look at every node.

First put the two values in order: `low` is the smaller and `high` is the larger. Then visit each node. If its value is from `low` to `high`, and larger than the best so far, it becomes the new best.

The nodes still to visit wait on a stack, a pile where the last one in is the first one out. Here that visits the right side before the left. Any other order would do, because every node is visited anyway.

The picture below walks the first example. Watch 22: it is the largest value in the tree, but it is not the answer.

<figure data-figure="walk"></figure>

This is correct, because no node is skipped. It takes O(n) time, one visit for each of the n nodes. The stack takes O(h) space, where h is the height of the tree.

### Two shortcuts that fail

**The largest value in the whole tree** is easy to find: keep going right. But it ignores X and Y. On `trap-leaves` it returns 20, which is out of range. The answer is 12.

**The first node found in range** looks good too. The next picture tries it on the same tree, row by row.

<figure data-figure="first-found"></figure>

It returns 12, but 14 was waiting below. On `trap-first-seen` it returns the root, 5, and the answer is 8.

## Look only at the two ends

The walk finds every node in range. But we only want the largest one, so look at where the range stops.

The range stops at `high`, so nothing in range is larger than `high`. And `high` is X or Y, so it is a node of the tree. The picture below shows both facts on the same example.

<figure data-figure="ends"></figure>

So the answer is `max(x, y)`. The code never reads `root`.

### Why it never misses

Two things must hold, and the question promises both.

- **No node in range is larger.** That is what the end of a range means.
- **The value is really there.** X and Y are both in the tree, and both ends count.

The second one is easy to forget. Without it, the end of the range is only a limit. Take a tree that holds 1, 5 and 9, with X = 2 and Y = 7. The largest value in range is 5, not 7, and we would need to search the tree.

X can be the larger value. In the third example X is 4 and Y is 1, so returning Y would be wrong. Taking the larger of the two handles both orders.

Nothing here uses the order of a search tree. The same answer holds for any tree that contains both values.

### Cost

One comparison, whatever the tree: O(1) time and O(1) space. On the largest tests, that saves a walk over 100,000 nodes.
