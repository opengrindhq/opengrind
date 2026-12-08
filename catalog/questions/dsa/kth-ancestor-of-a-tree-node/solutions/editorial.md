## Climb one parent at a time

Keep the parent array as it is. To answer a query, follow the parent link `k` times. If a link leads to -1, the climb has passed the root, so stop and return -1.

This is simple and correct. Its cost is the problem: a query takes O(k) steps, and a chain of 50,000 nodes with 50,000 queries asks for tens of thousands of steps each time. Setup is O(1) and each query is O(k), which is too slow at the limits.

## Jump by powers of two

Set up a table once. Level 0 is the parent array. Level `j` holds, for each node, the node `2^j` steps above it. Each level is built from the level before it: the node `2^j` steps up is the node `2^(j-1)` steps above that node's `2^(j-1)`-step ancestor.

To answer a query, write `k` in binary. For each set bit `j`, jump using level `j`. Each jump halves the work left to do, so a query needs at most one jump per bit.

Take the tree `parent = [-1, 0, 1, 1, 3, 4]`. Node 5's chain is 5, 4, 3, 1, 0. For `k = 3` (binary 11), the first jump uses level 0: 5 goes to 4. The second uses level 1: from 4, two steps up is 1. The answer is 1.

Cost: setup builds about log n levels of n entries, so O(n log n) time and space. Each query takes O(log n) time. With n at 50,000, that is about 16 levels, which is small enough for every query.
