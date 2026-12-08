## Walk down to the key, keeping the nearest neighbours seen

Start at the root and walk down toward the key. When the key is smaller than the node you are at, that node is bigger than the key, so it is a candidate for the successor; go left. When the key is bigger, the node is smaller, so it is a candidate for the predecessor; go right. Each new candidate on the path is closer to the key, so keep the latest one on each side.

When you reach the key, two more checks settle it. If the key has a left subtree, its largest value is the predecessor, and that beats any candidate from the path. If it has a right subtree, its smallest value is the successor, for the same reason.

Take the tree 10, 4, 15, 2, 6, 12, 18 with key 6. At 10 the key is smaller, so the successor candidate is 10. At 4 the key is bigger, so the predecessor candidate is 4. At 6 we have arrived, and it has no children. The answer is `[4, 10]`.

The walk visits one node per level, so time is O(h), where h is the height of the tree. That is logarithmic for a balanced tree and linear for a tree that is a single chain. Space is O(1).
