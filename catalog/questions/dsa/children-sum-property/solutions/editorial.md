## Check each node that has children against its children

Every node with at least one child has one rule: its value must equal the sum of its two children's values, with a missing child counted as zero. Leaves have no rule and pass.

Walk the tree level by level. At each node with children, add the children's values, using zero for a missing child, and compare the total with the node's value. The first mismatch means the answer is false. If every node passes, the answer is true.

Each node is visited once and does a constant amount of work, so this takes O(n) time and O(n) space for the queue.

On the example `[7, 3, 4, 2, 1]`, the root 7 has children 3 and 4, and 3 + 4 = 7, so it passes. The node 3 has children 2 and 1, and 2 + 1 = 3, so it passes. The nodes 4, 2 and 1 are leaves and are skipped. Every rule holds, so the answer is true.
