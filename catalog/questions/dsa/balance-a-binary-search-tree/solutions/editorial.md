## Rebuild from the middle value

The tree can lean anywhere, and moving one node can tip another part of it. Fixing it in place is hard.

The simplest idea is to start again: take the values out and add them to an empty search tree one by one. But the order of adding decides the shape. Add them level by level from the old tree, and each parent goes in before its children. Every value lands back in its old place. Add them from smallest to largest, and every value goes right, which makes one long chain. A chain also takes O(n²) time to build this way, since each value walks past all the earlier ones.

So we should choose the root, not let the order choose it. The old shape doesn't matter; only the values do. **With the values in a row from smallest to largest, the middle one splits the rest as evenly as possible.**

### Put the values in a row

At every node, smaller values are on the left and larger ones on the right. So read the left side first, then the node, then the right side. This is called an inorder traversal, and it gives the values from smallest to largest with no sorting.

The picture below reads the last example. Nodes whose left side isn't finished wait on `pending`, a stack: the last one put on is the first one taken off. Watch the row of values grow.

<figure data-figure="read-in-order"></figure>

### Build from the middle

Now make the middle value of the row the root. The values before it go left, and the values after it go right. Each side is a shorter row, so build it the same way. Splitting a problem into smaller copies of itself is called divide and conquer.

The picture below builds the new tree from the row we just made. Watch the blue and orange values: they become the two sides of the green one.

<figure data-figure="build-from-middle"></figure>

The old tree had four levels. The new one has three, and no node leans by more than one.

### Why it's correct

**It is a search tree.** The row is in increasing order, so everything before the middle is smaller and everything after it is larger.

**It is balanced.** A tree built this way has a height that depends only on how many values it holds. One extra value adds at most one level. At every node the two sides differ by at most one value, so their heights differ by at most one.

The middle must split the values by count, not by size. Take the values 1 to 7 and 100. The value nearest to halfway between 1 and 100 is 7. With 7 as the root, six values go left and only 100 goes right. The left side is three levels high and the right side is one. The `wide-gap-trap` test catches this.

The other trap is the end of a range. Here `hi` is one past the last position, so the left side is `lo` to `mid`. Passing `mid - 1` loses a value: on `two-nodes`, 3 disappears.

### Cost

The walk puts each node on `pending` once and takes it off once. The build makes one node for each value, and n + 1 calls find an empty range. Each step is constant work, so the total is O(n) time.

The row of values takes O(n) space, and so can `pending` when the old tree is a chain. The build's calls go only about log n deep, because each range is at most half of the one before. The walk uses its own stack for a reason: written as a recursive function, it would go 10,000 calls deep on a 10,000-node chain. That is too deep for some languages.
