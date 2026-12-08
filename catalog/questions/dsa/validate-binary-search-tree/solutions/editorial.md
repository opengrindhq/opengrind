## Check every subtree against its root

For each node, look at everything under its left side and check that all of it is smaller than the node. Then look at everything under its right side and check that all of it is larger. Do the same for every node in the tree. This is correct, because the rule is exactly that statement at each node. The cost is that a deep node is gathered again for each ancestor. On a straight chain of 10,000 nodes this is about 50 million steps, the worst case for this method. Time is O(n^2) in the worst case, and space is O(n).

## Collect the values in order, then check them

Walk the tree with an explicit stack, taking the left side first, then the node, then the right side. Write every value into a list. A valid tree gives a strictly increasing list, so check that the list has no value that is not larger than the one before. This is a clean pass, but it stores every value. Time is O(n) and space is O(n).

## Walk in order, checking as you go

Use the same walk, but keep only the last value visited. Each new value must be larger than that one, or the tree is invalid, and the walk can stop at once. The stack holds at most one path from the root, so the space is the tree height. Time is O(n).

Walk through the second example, the tree `[7, 3, 9, null, null, 5, 10]`. The root is 7, with 3 on its left and 9 on its right. The 9 has children 5 and 10. The walk visits 3, 7, 5. The 5 is not larger than the 7 before it, so the walk stops and the answer is false. Had the 5 been an 8, the walk would give 3, 7, 8, 9, 10, which is strictly increasing, and the tree would be valid.
