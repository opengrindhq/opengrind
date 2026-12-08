## Measure the tree again for every query

For each query, walk the tree from the root, skipping any node that holds the removed value, and record the deepest level reached. The tree is at most 10^5 nodes and there are up to 10^4 queries, so this does up to 10^9 steps. It is correct and it is the right idea to say first, but it is too slow at the top sizes.

## Walk up from the removed node

Compute each node's depth and height once. The tree that remains is the whole tree minus one subtree, so its deepest node hangs off some ancestor of the removed node. For each ancestor, the deepest node that stays through it is either the ancestor itself or the bottom of its other branch.

For a query, start at the removed node and walk up to the root, taking the largest of those values at each ancestor. This is O(n) to prepare, then O(depth) for each query. On a balanced tree that is quick. On a long path it is still a full walk per query.

## Pass the best value down from the root

Every query asks the same thing about its ancestors, so the answers can be shared. Compute heights once. Then go down from the root in a single pass. For each child, store the best depth that stays reachable when that child's subtree is cut: the larger of the parent's depth and the parent's depth plus one plus the height of the parent's other branch. Each child's stored value also keeps the best of its parent's stored value, since the parent's ancestors still count.

Now each query is a single lookup. The whole job is O(n + m) time and O(n) space.

Walk through the first example, root `[6, 3, 5, 1, null, 4, null, 2]`. The heights are 0 for node 2, 1 for node 1, 2 for node 3, 0 for node 4 and 1 for node 5. Going down from the root, node 3 gets max(0, 0 + 1 + 1) = 2, because the other branch under the root, node 5, has height 1. Node 5 gets max(0, 0 + 1 + 2) = 3, because the branch under node 3 has height 2. Removing the subtree at 3 therefore gives 2, and removing the subtree at 5 gives 3, matching the answers.
