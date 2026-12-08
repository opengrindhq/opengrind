## Sums on the way back up

A node's tilt needs the total of each of its two subtrees. Those totals are sums of whole subtrees, so the natural way to get them is to work from the bottom of the tree upward. A leaf's total is its own value. A parent's total is its value plus its two children's totals.

So one recursive walk does both jobs. Each call first asks for its left child's total and its right child's total. It adds the absolute gap between those two totals to a shared sum, then returns its own total to its parent. A missing child returns 0, so an empty side counts as zero.

Take `[6, 3, 8]`. The two leaves return 3 and 8, and each has a tilt of 0 because it has no children. The root compares 3 with 8, adding a tilt of 5. The shared sum is 5, so return 5.

Each node is visited once, so the work is O(n) time, where n is the number of nodes. The space is the depth of the recursion, O(h), which is the height of the tree.

Summing each subtree again for every node also gives the right answer, but it repeats work the walk already did.
