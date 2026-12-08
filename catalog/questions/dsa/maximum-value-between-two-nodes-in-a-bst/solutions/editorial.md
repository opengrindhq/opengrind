## Look at the values

Both X and Y are nodes of the tree, and a node lies between them when its value is in the range from the smaller of X and Y up to the bigger one. The bigger value is in that range, because it is one of the two endpoints. No node in the range can be bigger than it, since the range stops there. So the answer is the bigger of X and Y. This takes O(1) time and O(1) space, and the tree is never read.

## Walk the whole tree

The direct method visits every node, keeps each value that falls in the range, and remembers the largest. Any traversal order works, and this one uses a stack. On the first example, the tree [20, 8, 22, 4, 12, null, null, null, null, 10, 14] with X 10 and Y 14 has 7 nodes. The walk visits 20, 22, 8, 12, 14, 10 and 4. It keeps 10, 12 and 14, which are in range, and the largest of them is 14. This takes O(n) time and O(h) space for the stack, where h is the height of the tree.

## Why the tree does not matter

The walk is correct, and so is the endpoint rule, because the answer is always an endpoint. On the same example, the bigger of 10 and 14 is 14. That is the same answer with no visit at all. The walk is still a useful check while you reason, and it stays correct if you doubt that X and Y are present, but the endpoint rule is the one to write.
