## Add up every downward path again

Every downward path is a pair: a node at the bottom, and one of its ancestors (or itself) at the top. For each bottom node, go up through each ancestor, add the values from that ancestor down to the bottom node, and count the sums that equal the target.

The sums are correct, but each one is added from scratch. On a chain of 1,000 nodes that is over a hundred million additions. This is O(n · depth²) time. On a balanced tree it is fast, but a skewed tree is far too slow.

## Running totals with a count of each

Walk the tree depth first and keep the running total from the root to the current node. The sum of the nodes between an ancestor and the current node is the difference of two running totals: the current one, and the one at the ancestor. So a path ending here adds up to the target when some earlier running total equals the current total minus the target.

Keep a count of how many times each running total occurs on the current path. Start with a total of zero counted once, which stands for "the path starts at the root". On the way down, look up the count, then add the current total. On the way back up, remove it.

On `[1, 2, 3]` with target `3`, the walk goes:

- Root, total 1. Look up `1 - 3 = -2`: nothing. Record total 1.
- Left child, total 3. Look up `3 - 3 = 0`: the empty total is there once, so the path from the root down to the left child, `1, 2`, is a match. Record total 3, then remove it on the way back.
- Right child, total 4. Look up `4 - 3 = 1`: the root's total is there, so the path that starts just below the root, the right child alone, is a match.

The answer is 2.

Each node is visited once, so the time is O(n). The counts hold one entry per distinct total on the current path, so the space is O(depth).
