You are given the root of a binary tree with `N` nodes. Each node holds an integer.

A subtree is any one node together with every node below it. Its average is the sum of its values divided by the number of its nodes.

Return the largest average over all the subtrees. An answer that differs from the true value by at most `0.00001` is accepted.

The tree is given as a level-order list, with `null` for a missing child. The picture below shows the tree of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 10^5`
- `-10^4 <= value of each node <= 10^4`. Values can repeat.
