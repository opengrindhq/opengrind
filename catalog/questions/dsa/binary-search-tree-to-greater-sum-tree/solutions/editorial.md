## Add up the larger values for each node

Collect every value in the tree. Then, for each node, add up the collected values that are larger than the node's original value, and add that sum to the node. Use the collected list, not the tree, for the sums, so a node that has already changed doesn't affect the others. This is correct, but with n nodes it makes about n × n comparisons: O(n²) time, O(n) space for the list. The limit is 100 nodes, so it is quick here.

## Walk from the largest value down, keeping a running total

In a binary search tree, a reverse in-order walk (right subtree, then the node, then left subtree) meets the values from largest to smallest. Keep one running total of the original values passed so far. When you reach a node, add its original value to the total, then set the node to the total. At that moment the total is the node's value plus every larger value, which is exactly what it needs.

Take `[5, 2, 8, 1, 3]`, a root of 5 with 2 on the left and 8 on the right, and 1 and 3 under 2. The walk visits 8, 5, 3, 2, 1. The running totals are 8, 13, 16, 18 and 19, so the nodes become 8, 13, 16, 18 and 19. The result in level order is `[13, 18, 8, 19, 16]`.

Each node is visited once, so the work is O(n) time. The space is the recursion depth, which is the tree's height: O(n) in the worst case, when the tree is one long chain.
