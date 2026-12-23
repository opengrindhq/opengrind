## Insert one by one

The listing gives every value but no lines between them. We have to work out which node each value hangs from.

One fact makes that easy: preorder lists a node before anything under it. So when a value's turn comes, its parent is already in the tree.

That gives the simplest way. Start with an empty tree and insert the values in the order listed. Each one starts at the root and goes left if it is smaller, right if it is larger. It stops at the first empty place.

The picture below inserts the first example, `[20, 10, 5, 15, 30]`. Watch the orange nodes: they are the comparisons each value pays for.

<figure data-figure="insert-each"></figure>

It is correct, because the comparisons lead each value to its own parent. The parent is there, and the place under it is still empty.

The waste is that every value begins again at the root. In a balanced tree that is about log n comparisons a value, so O(n log n) time. In a tree that is one long chain, the last value passes all the others, so the total is O(n²). The recursion goes as deep as the tree, so space is O(n).

## Split by binary search

Now use the order of the listing itself. The first value is the root. Its left subtree comes next, and every value there is smaller. Its right subtree comes last, and every value there is larger.

So the rest of the listing is two blocks: smaller values, then larger ones. Each block is the same question again. We only need the place where the larger block starts, and binary search finds it.

The picture below splits the same listing. Watch the brace: it marks the piece being built. The blue block becomes the left subtree, the orange block the right.

<figure data-figure="two-blocks"></figure>

The larger block can be missing. Then the split is the end of the piece, so the search must be able to return the end. A search that stops one place short breaks on the `descending-pair` test, `[9, 4]`. It puts 4 on the right of 9.

Each node pays for one binary search, so this is O(n log n) time on any tree. The recursion can be n deep, so space is O(n).

## Walk with value limits

The search is not needed either. We don't have to know where a subtree ends before building it, because the next value tells us.

Think of a slot, a place where a subtree may go. The nodes above it set two limits. Every value in the slot must be above the low limit and below the high one. A node passes its own value down: it is the high limit of its left slot and the low limit of its right slot.

Fill the slots in preorder: a node, then its left slot, then its right slot. A slot's root is listed before the rest of its subtree, so it can only be the next unused value. If that value is inside the limits, the slot takes it. If not, the slot is empty.

The picture below gives each slot one step. Watch 15: two slots under 5 turn it down, and it stays next until the right slot of 10 takes it.

<figure data-figure="limits"></figure>

### Why a refused slot is really empty

Suppose a slot did hold a subtree. Its root would come next in the listing, and it would be inside the limits. So a next value outside the limits means there is no subtree here. The position does not move, and the value waits for a slot higher up.

One trap is giving the left slot its parent's high limit instead of the parent's value. Then nothing stops a large value from going left. On the `mixed-tree` test, every value lands in one long left chain.

The other trap is giving each call its own copy of the position. All the calls must share one, or a value is used twice.

### Cost

There are n slots that take a value and n + 1 that stay empty, so there are 2n + 1 calls. Each does constant work, so this is O(n) time. The recursion is as deep as the tree, at most n, so space is O(n).
