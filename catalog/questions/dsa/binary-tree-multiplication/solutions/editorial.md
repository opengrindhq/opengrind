## Follow the flipped path for every node

Every node has to be multiplied by its mirror, but a node has no link to its mirror. The two can sit at opposite ends of the tree.

The definition does tell us how to get there. Say a node is reached by left, left. Swap every move and its mirror is reached by right, right. So walk the tree and keep the moves that reach each node. For each one, go back to the root and follow the swapped moves. Multiply the two values and add the product.

The picture below runs this on the fourth example. Watch the products in the second half of the run.

<figure data-figure="flipped-path"></figure>

The answer is right, because it does just what the definition says. But each node costs a new walk from the root, as long as the node is deep. That is O(n · h) time, where `h` is the height of the tree.

On a bushy tree, `h` is small. On a tree with two long arms it is about half of `n`. The test `long-arms` has 99,999 nodes, and the walks to the mirrors take about 2.5 billion moves. The paths take space too: one may wait at every level, each up to `h` long, so O(h²) at worst.

## Walk mirror pairs together

The first run met every product below the root twice: 4 × 7, then 7 × 4. Mirrors come in pairs. If we reach both nodes of a pair at once, we can add the product twice and be done with both.

So how do we reach both at once? Start with the root's two children, which mirror each other. Now take any pair, `a` and `b`, and go one move further down. A left move on one side is a right move on the other. So `a.left` mirrors `b.right`, the outer children. And `a.right` mirrors `b.left`, the inner children.

**Each pair hands us the pairs below it, so we never go back to the root.**

Keep the pairs still to do in a stack, a pile where the last one added comes off first. Take a pair, add its product twice, then put its outer and inner pairs on the pile. The picture below runs this on the same tree. Watch which children join up.

<figure data-figure="mirror-pairs"></figure>

Nine nodes took one sum for the root and four pairs.

### Why nothing is missed

Every node below the root has a parent, and the parents of two mirrored nodes are mirrors too, or both are the root. So when a pair of parents is taken, their children are paired correctly. Level by level, each node lands in one pair, and only one. The root is in no pair: it adds its own square once.

Two slips are common:

- **Pairing left with left.** That follows the same moves on both sides, not swapped ones. On the fourth example it multiplies 4 by 6 instead of 4 by 7.
- **Adding each pair once.** A pair stands for two nodes, and each of them counts the product. On the test `two-children`, a 3 above two 4s, this gives 25 instead of 41.

The sum can also grow past the modulus. Two values of 10,000 multiply to 100 million, and the test `mod-wrap` has 15 such nodes. Take the remainder after each addition, so the total stays small.

### Cost

Each pair is taken once and does a fixed amount of work, so this is O(n) time. At most one pair waits per level, apart from the pair just about to be taken, so the stack is O(h) space.

A recursive version does the same work. But on an arm of 50,000 nodes its calls go 50,000 deep, which can overflow the call stack. Our own stack avoids that.
