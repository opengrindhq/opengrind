## Walk to the middle each time

The order of the list settles most of the tree. Pick a root, and every value before it can go left and every value after it can go right. The hard part is picking roots that keep the tree balanced, in a list we can only walk.

Making the first value the root doesn't work. Everything else lands on its right. Do that at every node and `[3, 6, 9]` becomes a chain.

The middle value works. It leaves the same number of values on each side, or one more on one side. Each side is a shorter list, so build it the same way. Splitting a problem into smaller copies of itself is called divide and conquer.

A list has no positions to jump to, so finding the middle takes a walk. Move `slow` one link at a time and `fast` two. When `fast` runs out, `slow` is halfway. To build a part, remember its first node, `start`, and the node just past its end, `stop`.

The picture below does this on `[2, 4, 5, 8, 12, 15]`. Each value stands in its own column, in the list and in the tree. Watch the strips: each one is a walk.

<figure data-figure="walk"></figure>

The trap is where `fast` stops. In a left part, the links carry on past the part's end. So compare `fast` with `stop`, not with the end of the list. On the `two-nodes` test, the wrong check finds the same middle forever.

### Cost

Each level of the tree walks nearly the whole list again, and there are about log n levels. That is O(n log n) time. The six values above needed 14 node visits. For 20,000 values it is about 267,000. The calls go as deep as the tree, so the space is O(log n).

## Build in order, consuming the list

All that repeated walking answers one question: where is the middle? We can avoid asking it.

Look at the tree in the picture again, column by column. Read from left to right, its values are the list. That order is left part, root, right part, and it is called an in-order walk. So if we build the tree in that order, each new root is simply the next value in the list.

We still need to know how large each part is. Walk the list once to count it. A part of `count` nodes gives `count // 2` to its left, one to its root, and the rest to its right.

Then build a part in this order:

1. Build its left part, which uses up that many values.
2. Take the value at `cursor` as the root, and move `cursor` on.
3. Build its right part from the values that follow.

The picture below runs this on the same six values. Orange places are waiting for their left part. Watch the green ones: they fill from left to right, as the list is read.

<figure data-figure="build"></figure>

### Why it's correct

**It is a search tree.** A root takes its value after its whole left part and before its whole right part. The list is ascending, so nothing on its left is bigger and nothing on its right is smaller. Equal values may land on either side, which the rules allow.

**It is balanced.** The height of a part depends only on its count, and one extra node adds at most one level. The two sides' counts differ by at most one at every node, so their heights do too.

Two mistakes break it:

- **Taking the root's value first.** On `two-nodes`, `[-4, 9]`, that puts -4 at the root and 9 on its left.
- **Giving each call its own `cursor`.** All calls must move the same one. Otherwise the values used by the left part are used again: `[3, 6, 9]` gives a tree of 3, 3 and 6.

### Cost

The list is walked twice, once to count and once to build. Each value becomes one node, so this is O(n) time. The calls go as deep as the tree, so the space is O(log n), beyond the tree we return.
