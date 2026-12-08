## Walk the list once, remembering two positions

A node is a turning point when it is strictly higher than both neighbours, or strictly lower than both. Walk the list with a previous node, a current node and a next node, and test the current node at each step. Count positions from the head, so the current node has position 1 when it is the second node.

Keep three things: the position of the first turning point, the position of the most recent one, and the smallest gap seen so far. When a new turning point appears, its gap from the most recent one is a candidate for the smallest gap. Then it becomes the most recent one.

At the end, the widest spread is the distance from the first turning point to the most recent one. If fewer than two turning points were found, the answer is minus one and minus one.

The reason this works is that the gap between two turning points that are not neighbours in the sequence is always at least the gap between a neighbouring pair inside them, so the smallest gap must be a neighbouring pair. The widest spread needs no pairs at all.

Walk through example 1, with the list 4, 2, 5, 1, 3. The node 2 is a valley (position 1), the node 5 is a peak (position 2), and the node 1 is a valley (position 3). The gaps between neighbours are 1 and 1, so the smallest is 1. The spread from position 1 to position 3 is 2. The answer is [1, 2].

Complexity: one pass over the list, so O(n) time, and O(1) extra space.
