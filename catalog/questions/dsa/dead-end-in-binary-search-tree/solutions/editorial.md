## Search the whole tree for each leaf

A leaf looks open on both sides, but the values around it may be used up. So for each leaf we ask: which new value could go under it?

Take a leaf holding 4. A left child must be smaller than 4, and the closest value is 3. A right child must be larger, and the closest is 5. If 3 is free, it can always go on the left of the 4. No value lies between 3 and 4, so every other node compares with 3 just as it does with 4.

If 3 is taken, nothing fits on the left. The 3 must sit above the leaf, so any new value below 3 goes to the other side of that node. The right side works the same way with 5. A leaf is a Dead End when both neighbouring values are taken.

The simplest way to find out is to walk the whole tree for each leaf. The picture below does that on the first example. The grid fills one row of nodes for every leaf checked.

<figure data-figure="walk-again"></figure>

It is correct, but the walks repeat. A tree of 100,000 nodes can have 50,000 leaves, which makes 5 billion looks. That is O(n²) time in the worst case. The list of leaves takes O(n) space.

## Neighbour lookup in a set

Every walk above reads the same values. So read them once and remember them.

One walk puts every value in a hash set, a store that answers "is this value in it?" in constant time on average. The same walk lists the leaves. Then each leaf needs at most two lookups.

The picture below starts after that walk. Watch the two numbers beside each leaf: a white one is free.

<figure data-figure="look-up"></figure>

### The leaf that holds 1

Positive integers start at 1, so nothing can ever go on the left of a 1. Its left side counts as full. Without that rule the code looks for 0, never finds it, and says there is room. On `leaf-one-trap`, the tree `[2, 1, 3]`, that returns false. The answer is true.

### Cost

Each node is visited once and each leaf takes at most two lookups. That is O(n) time on average. The set and the list hold up to `n` values, so the space is O(n).

## Pass each node the range of values that fit

We can drop the set too. The nodes above a leaf already decide what fits in its place.

The root may hold any positive integer, so its range is 1 to ∞. Go left from 5, and every value must be at most 4. Go right, and it must be at least 6. Each move down cuts one end of the range and keeps the other.

The picture below hands each node its range on the first example. A crossed number can't sit in that node's place. Watch how few are left by the time a leaf is reached.

<figure data-figure="ranges"></figure>

### Why it is correct

A new child of a leaf must obey the same nodes above it, so its value must be in the leaf's range. Any value in that range other than the leaf's own does fit, on the left or on the right. So a leaf is a Dead End exactly when its range is one value wide: `low == high`.

The leaf holding 1 needs no special rule, because the root's range starts at 1.

The near-miss is to give a child only its parent's limit. Leaf 4 in the first example would get 4 to ∞ from its parent 3, forgetting the 5 at the root. `example-1` then returns false.

### Cost

Each node is handled once, so the time is O(n). The stack holds at most about one waiting node per level, so the space is O(h), where `h` is the tree's height. A tree that is one long chain has a height of `n`.
