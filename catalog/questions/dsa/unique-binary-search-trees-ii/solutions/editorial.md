## Try each root

Each tree has a root, and the search-tree rule fixes the rest. Every value below the root must be in the left subtree, and every value above it in the right subtree. So for a root r, the left side is a tree on the values 1 to r - 1, and the right side is a tree on r + 1 to n.

For each root, build every tree for the smaller range and every tree for the larger range. Then join each left tree and each right tree under the root. Every pair gives a different valid tree, and every valid tree shows up exactly once, so the list of all pairs is the answer.

The same rule builds the smaller ranges. An empty range gives one empty tree, which lets a node have no left child or no right child. Without that empty tree, every tree with a missing child would vanish.

Walk through n = 4. Root 1 has the values 2, 3 and 4 on its right. Three values make 5 trees, so root 1 gives 5. Root 2 has 1 on the left, which is one tree, and 3 and 4 on the right, which make 2 trees, so root 2 gives 1 · 2 = 2. Root 3 has 1 and 2 on the left, which make 2 trees, and 4 on the right, which is one tree, so it gives 2 · 1 = 2. Root 4 mirrors root 1 and gives 5. The total is 5 + 2 + 2 + 5 = 14.

Complexity: the number of trees is the nth Catalan number, C(n), which is 1,430 for n = 8. Each tree has n nodes to write out, so the time is O(n · C(n)). The answer takes O(C(n)) space.
