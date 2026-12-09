## Find the root, then walk the whole tree in order

Follow parent links up to the root. An in-order walk of a search tree visits values from smallest to largest, so walk it with a loop and a stack and return the node visited right after `node`, or `-1` if `node` came last. Recursion is risky: a chain of `10^5` nodes is too deep. This is fast enough for these limits, but it reads the whole tree: `O(n)` time and `O(h)` space, where `h` is the tree's height.

## Leftmost on the right, or the first bigger ancestor

If `node` has a right subtree, every value there is bigger than `node`. Any other value bigger than `node` sits above it, and is also bigger than that whole subtree. So the answer is the smallest value in the right subtree: go to the right child, then left until there is no left child.

If `node` has no right subtree, climb the parent links and stop at the first ancestor holding a bigger value than `node`. Ancestors reached so far were smaller, and `node` was the largest value under the bigger one's left side, so nothing fits between them. If the climb passes the root, `node` holds the largest value and the answer is `-1`. `O(h)` time and `O(1)` space.

## Leftmost on the right, or climb until coming up from a left child

The same two cases, with the climb judged by links instead of values. Each time you come up from a right child, that parent is smaller than `node`, so keep going. The first time you come up from a left child, `node` lies in that parent's left subtree, so the parent is bigger, and it is the first bigger ancestor. Because values are distinct, both versions stop at the same node. `O(h)` time and `O(1)` space.

Example 1: `node = 0`, which holds 20.

| Step | At | Why |
|---|---|---|
| 1 | node 0 (20) | it has a right child |
| 2 | node 6 (30) | the right child; it has a left child |
| 3 | node 7 (25) | no left child: stop |

The answer is node `7`.

Example 3 shows the climb. Node 1 (9) has no right child and is the right child of node 0 (6). Node 0 is the right child of the root, node 4 (3). The climb passes the root, so the answer is `-1`.
