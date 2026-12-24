## Sort the children, then compare the two trees

Any node may need a flip, and we can't see which ones. Trying every set of flips is hopeless: a tree of 100 nodes has 2¹⁰⁰ of them.

But a flip changes only one thing, the order of two children. So make the order stop mattering. Sort the two children of every node in one fixed order, such as by value, with a missing child first. Do this to both trees, then compare them.

In code, each node gets a **form**: its value, then its children's forms in sorted order. A missing child has the empty form. The picture below builds the form of every node in the fourth example. Watch the colours: 2 hangs on the left in one tree and on the right in the other, but it turns blue in both.

<figure data-figure="sort-children"></figure>

A flip never changes a node's form, because the children are sorted anyway. So trees that flips can join have equal forms at the root. The other way holds too: sorting is itself a set of flips, so trees with equal forms can each be flipped into the same tree. Such a fixed way of writing equal things is called a canonical form.

**Time** and **space** are O(n²) at worst, where n is the number of nodes. Written out as text, a node's form repeats everything below it. On a chain of n nodes the forms hold about n²/2 values together. The Python code nests each child's form inside its parent's without copying it, so it stays within O(n).

## Line the children up by value at each node

We don't need to sort or build anything. No value repeats in a tree, so a child in one tree has at most one possible partner in the other: the child with the same value.

So compare the trees a pair of nodes at a time, starting with the two roots. The two nodes must hold the same value. Then look at their children, where there are three cases:

- **Straight:** left matches left and right matches right. No flip is needed.
- **Swapped:** left matches right and right matches left. One flip is needed.
- **Neither:** the trees are not flip equivalent.

A missing child matches only a missing child. When the children line up, check each child with its partner in the same way.

The picture below runs this on the fourth example. Each child and its partner share a colour, so you can see where the sides cross.

<figure data-figure="line-up"></figure>

It is correct because a flip never gives a node different children. If two matching nodes have different sets of children, no flips can help. If the sets are the same, the values leave only one way to pair them, so there is no choice to get wrong.

Checking that both trees hold the same values is not enough. The picture below runs `same-values-other-shape`, where 4 sits under 2 in one tree and under 3 in the other.

<figure data-figure="no-partner"></figure>

The opposite mistake is choosing one order for the whole tree: all straight, or all swapped. Each node needs its own answer. In `inner-flip-only` the root's children line up straight, and only node 2 needs a flip.

**Time** is O(n), where n is the number of nodes in the smaller tree. Each node is checked with one partner at most, and each check looks at four children. **Space** is O(h), where h is the height of the shorter tree, for the calls still open.
