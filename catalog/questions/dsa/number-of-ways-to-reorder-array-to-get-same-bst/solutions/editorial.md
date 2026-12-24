## Try every order

Many orders can build one tree, but looking at the tree doesn't tell you how many. The simplest way to find out is to try them all.

Generate each order of the values, build its tree, and compare it with the tree of `nums`. Count the ones that match, then take away one for `nums` itself.

The picture below does this for the three values of the second example. Watch which orders are crossed out.

<figure data-figure="every-order"></figure>

Every surviving order starts with 2. The first value always becomes the root, so a different first value means a different tree.

The count is right, because every order is checked. But `n` values have `n!` orders, and building one tree takes up to O(n²) steps. That is O(n! × n²) time, with O(n) space for the tree. Ten values already have 3,628,800 orders, and `nums` can hold 1,000.

## Build the tree, then count interleavings

The root must come first. So how much freedom do the other values have? Watch the tree of the first example being built, and look at which nodes each value is compared with.

<figure data-figure="walk-down"></figure>

A value meets only the nodes above it. The 1 meets 4 and 2, so it must come after both. It never meets 6, 5 or 7, so it doesn't matter whether they come before it or after it.

That is the insight: **the two sides of the root never affect each other, so they can be mixed in any way.** The picture below makes one such mix.

<figure data-figure="mix-two-sides"></figure>

With `a` values on the left and `b` on the right, there are `a + b` places after the root. Choose `a` of them for the left side. The number of ways to choose is the binomial coefficient `C(a + b, a)`. Here `C(6, 3)` is 20.

Each side also has a few orders of its own. In the left side, 2 must come before 1 and 3, but 1 and 3 can swap. That is the same question on a smaller tree, so the same count works at every node. The choices don't depend on each other, so they multiply.

The code visits the values from last inserted to first. A child is always inserted after its parent, so both sides of a node are measured before the node needs their sizes. Watch the product grow.

<figure data-figure="count-each-node"></figure>

### Why it's correct

Take any order that builds the tree. It starts with the root, and it splits in exactly one way into a left order, a right order and the places the left values take. Going back, any such three pieces make one valid order. So the product counts each valid order once.

The usual mistake is to count the mixes at the root and stop. On `nums = [6, 3, 8, 1, 4, 7, 9, 2, 5]` that returns 55, but the answer is 671. The root's 56 mixes must be multiplied by the 12 ways to order the insides of its sides.

The other trap is `nums` itself. When the values only rise, the tree is a single chain and one order builds it. The answer is then 0, not 1.

### Cost

Inserting a value walks past at most `n` nodes, so building the tree takes up to O(n²) time. The binomial coefficients come from Pascal's triangle, where each entry is the sum of two above it. Filling it takes O(n²) time and O(n²) space. The Python code calls the built-in `comb` instead, so it keeps only O(n) numbers.

Take the remainder after every multiplication. In C++ and Java the product would overflow without it.
