## Scan the built nodes for each parent

Go through the descriptions in order. For each one, find the parent and the child among the nodes built so far, creating any that do not exist yet. Link the child under the parent on the side the description names. Keep a list of all children. When every description is done, the root is the one node whose value is not in that list.

This is correct. But finding a node is a scan of every node built so far, so each description can cost up to n steps. With 10,000 descriptions that is O(n²) time, and O(n) space for the nodes.

## Map from value to node, and the root by elimination

A value always names the same node, so keep a map from each value to its node. The first time a value appears, create its node. Then each description is two lookups and one link, which takes constant time.

The root is the one node that is never anyone's child. Keep the set of child values while reading. After the pass, the node whose value is missing from that set is the root. No search through the tree is needed.

Take the first example: `[[7, 3, 1], [7, 9, 0], [3, 5, 0]]`.
- `[7, 3, 1]`: create 7 and 3, and set 3 as the left child of 7.
- `[7, 9, 0]`: create 9, and set it as the right child of 7.
- `[3, 5, 0]`: create 5, and set it as the right child of 3.
- The children are 3, 9 and 5. The only value missing from them is 7, so 7 is the root.

Each description does a constant number of map and set operations, so the time is O(n). The map and set hold one entry per value, so the space is O(n).
