## Answer the children first, then combine

A leaf's answer is its own value: 1 is true, 0 is false.

Any other node needs two answers, one for each child. Get the left child's answer, get the right child's answer, and combine them. Value 2 is an OR, so the node is true when either child is true. Value 3 is an AND, so the node is true only when both children are true.

Every node is visited once. That makes the time O(n) for n nodes. The space is O(h) for the call stack, where h is the height of the tree. With at most 1000 nodes, h is at most 500 levels.

On the example `[2, 3, 0, 1, 1]`, the root holds 2, an OR. Its left child holds 3, an AND, with leaves 1 and 1 under it. Work from the bottom:

1. The AND node has 1 and 1, so its answer is true.
2. The right child is the leaf 0, so its answer is false.
3. The root is an OR of true and false, so the answer is true.

The method never needs the answer of a node before both of its children have one, so no node is worked out twice.
