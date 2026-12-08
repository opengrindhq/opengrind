## Bottom-up post-order validation

A subtree is a valid Binary Search Tree (BST) if and only if:
1. Its left child roots a valid BST whose maximum key is strictly less than the current node's value.
2. Its right child roots a valid BST whose minimum key is strictly greater than the current node's value.

Testing whether each node roots a BST top-down would take `O(n^2)` time because descendants are visited repeatedly. Instead, a post-order traversal processes both children before the parent, collecting all necessary information from the bottom up in a single `O(n)` pass.

Each recursive call returns a tuple:
- `is_bst`: whether the subtree is a valid BST.
- `subtree_sum`: the sum of all keys in the subtree.
- `min_val`: the minimum key in the subtree.
- `max_val`: the maximum key in the subtree.

An empty subtree returns `(True, 0, inf, -inf)`. For a non-empty node, we verify `left_is_bst and right_is_bst and left_max < node.val < right_min`. If valid, we sum the node value with both children's sums, update the global maximum sum, and pass the combined min and max up to the parent. An empty BST has sum 0, so the global maximum sum is initialized to 0.

### Walkthrough

Consider `root = [4, 2, 7, 1, 3]`:

- Leaf `1`: valid BST, sum 1, range `[1, 1]`.
- Leaf `3`: valid BST, sum 3, range `[3, 3]`.
- Node `2`: children `1` and `3` are valid BSTs and `1 < 2 < 3`. Valid BST, sum `2 + 1 + 3 = 6`, range `[1, 3]`.
- Leaf `7`: valid BST, sum 7, range `[7, 7]`.
- Root `4`: left subtree range `[1, 3]` has `max = 3 < 4`; right subtree range `[7, 7]` has `min = 7 > 4`.
  The entire tree is a valid BST with sum `4 + 6 + 7 = 17`.

The maximum sum across all valid subtrees is 17.

### Complexity

- **Time:** `O(n)`, visiting every node exactly once during post-order traversal.
- **Space:** `O(h)` auxiliary recursion stack space, where `h` is the height of the tree (`O(log n)` balanced, `O(n)` worst case).
