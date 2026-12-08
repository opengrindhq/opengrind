## Recount before every cut

Before each part, count the nodes still left. Share them over the parts still to cut, rounding the share up, and cut that many nodes. Each count walks the rest of the list, so the total is O(k × n) time and O(k) space. At these limits, a list of at most 1,000 nodes and k of at most 50, that is still quick.

## One count, then one cut

Count the nodes once. Call the count n and the parts k. Every part gets n divided by k, rounded down. The first n mod k parts get one extra node. This satisfies both rules: no two parts differ by more than one, and the longer parts come first.

Then walk the list once. For each part, move to its last node, cut the link after it, and start the next part from the node that was after the cut. When the list runs out, a part gets no nodes and is empty.

This takes O(n + k) time, one walk to count and one to cut, and O(k) space for the result.

## Walkthrough on the first example

The list is `[7, 8, 9, 10, 11]` and k is 2. The count is 5, so the even share is 2 and one node is left over. The first part takes the extra node.

| Part | Size | Nodes cut off |
|---|---|---|
| 0 | 3 | 7, 8, 9 |
| 1 | 2 | 10, 11 |

The answer is `[[7, 8, 9], [10, 11]]`.
