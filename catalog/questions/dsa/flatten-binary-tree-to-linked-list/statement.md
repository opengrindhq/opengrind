You are given the root of a binary tree. Each node holds an integer.

Rearrange the tree in place into one chain that uses only right links. Every node's left child must be empty, and its right child must be the next node in the chain. The last node has no right child.

The chain lists the nodes in pre-order: a node first, then everything in its left subtree, then everything in its right subtree. The picture shows the first example, before the change.

<figure data-figure="question"></figure>

Change the tree you are given and return nothing. An empty tree stays empty. Values may repeat; keep every node.

In the examples, a tree is written as a list in level order: the root, then the left and right child of each node in turn. `null` marks a missing child, and `null`s at the end are left out. The changed tree is shown the same way.

Once you have a working answer, try to use only a fixed amount of extra memory.

## Constraints

- The tree has between 0 and 2000 nodes.
- Each value is between -100 and 100, inclusive.
