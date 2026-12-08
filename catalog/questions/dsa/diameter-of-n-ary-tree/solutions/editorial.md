## Two longest branches at each node

Every path has one node that is highest in the tree, the one closest to the root. The path goes down one branch from that node, then up to it, then down a second branch. So the best path through each node is its two longest branches added together.

Process the nodes from the bottom up. A leaf's longest branch is zero. A node's longest branch is one more than the best of its children's branches. At each node, find its two longest child branches, add them, and keep the largest sum over all nodes. The answer is that largest sum.

This takes `O(n)` time and `O(n)` space, one visit per node. The walk uses an explicit list rather than recursion, so a line of 1000 nodes is no problem.

Walk through example 1. The tree has 9 at the top with children 4 and 7, and 4 has child 1. Node 1 is a leaf, so its branch is 0. Node 4 has one child, so its branch is `0 + 1 = 1`. Node 7 is a leaf, so its branch is 0. At node 9, the child branches are 2 (through 4) and 1 (through 7), because the branch through 4 is one longer than 4's own branch. The two longest add to `2 + 1 = 3`, which is the path from 1 up through 4 and 9 to 7.

A slower approach, measuring the farthest node from every start, takes `O(n^2)` time. It is correct, but too slow on 10,000 nodes.
