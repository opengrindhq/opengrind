## Split at the middle

Building a search tree from these values is easy. Keeping it balanced is the hard part.

The simplest way is to start with an empty tree and add the values one by one. Each value starts at the root and goes left if it is smaller, right if it is larger. It stops at the first empty place.

The picture below does this on the first example, `[0, 2, 5, 7, 9]`. Watch which side each new value goes to.

<figure data-figure="chain"></figure>

Every new value is larger than all the ones before it, so it always goes right. The result is a search tree, but it is one long chain. It is slow too: each value walks past all the earlier ones, which adds up to O(n²) time.

So the order of adding is the problem, and above all the choice of root. Once we pick a root, the list decides the rest: the values before it go left, and the values after it go right. Pick 0, and four values land on one side.

Pick the middle value instead. Then the two sides hold the same number of values, or differ by one. Each side is a shorter list in increasing order, so build it the same way. Solving a problem by splitting it into smaller copies of itself is called divide and conquer.

The picture below builds the same list, one range of positions at a time. Watch the blue and orange parts of the list: they become the left and right sides.

<figure data-figure="middle"></figure>

A range with an even number of values has two middles. The code rounds down and takes the first. Taking the second gives a different tree, which is just as correct.

### Why it's correct

**It is a search tree.** The list is increasing, so every value before the middle is smaller and every value after it is larger.

**It is balanced.** The height of a tree built this way depends only on how many values it holds. One extra value adds at most one level. At every node the two sides differ by at most one value, so their heights differ by at most one.

The trap is the stopping rule. Here `lo` and `hi` are both inside the range, so a range with `lo == hi` still holds one value. Stopping at `lo >= hi` loses that value. On the `single` test, `[5]`, it returns an empty tree.

### Cost

Each value becomes a node in one call, and n + 1 calls find an empty range. Each call does constant work, so this is O(n) time.

Each split halves the range, so the calls go about log n deep. That is O(log n) space, beyond the tree we return. Copying each half into a new list would cost O(n log n) time in total, so pass the two positions instead.
