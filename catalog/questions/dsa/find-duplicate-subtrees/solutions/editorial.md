## Compare every pair of subtrees

List every node. For each one, check it against the nodes before it. Two subtrees match when their roots hold the same value, their left children match, and their right children match. A node that matches an earlier one goes into the answer, unless an earlier match of the same shape is already there.

The checks are right, but they add up. One comparison can walk a whole subtree, and a chain of 5,000 nodes has about 12.5 million pairs of nodes to compare. The time is O(n³) in the worst case, and the space is O(n) for the list of nodes.

## Label each subtree by its parts

Walk the tree bottom up. A missing child gets the number 0. Each node gets a key made of its value and its two children's numbers. The first time a key appears, it gets the next free number. Two subtrees get the same number exactly when they match, so comparing numbers replaces comparing whole subtrees.

Keep a count for each number. The second time a number appears, the node carrying it is a repeat, so add that node to the answer. Later copies add nothing new.

Take example 2, `[4, 6, 6, null, 9, null, 9]`. The 9 under the first 6 gets number 1, and the first 6 gets number 2. The 9 under the second 6 gets number 1 again, and its count reaches 2, so it is reported. The second 6 gets number 2, its count reaches 2, and it is reported too. The root 4 gets number 3 and appears once. The answer is the two repeated subtrees, the 9 and the 6.

Each node is visited once, and each step is one dictionary lookup. The time is O(n) and the space is O(n).
