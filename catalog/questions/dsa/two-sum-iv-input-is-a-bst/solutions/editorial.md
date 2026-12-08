## Search the tree for each partner

For each node, the partner it needs is fixed: `k` minus the node's value. Search the tree from the root for that partner, the same way you would look up a value in any binary search tree. A match counts only when it is a different node, so a value that is its own partner is skipped.

The search costs the depth of the tree, and the walk does it once per node. That is O(n * h) time, where n is the number of nodes and h is the height, and O(h) space for the walk. On a balanced tree the height is small, so this is quick. On a tall, thin tree it takes close to n squared steps, which is slower, though it still gives the right answer at these limits.

## Walk the tree and remember the values

Visit every node once, and keep a set of the values already visited. Before a node's value goes into the set, check whether `k` minus that value is already there. If it is, the earlier node and this one make a pair. If the walk ends with no match, no pair adds to `k`.

Checking before adding is what stops a node pairing with itself. The walk can visit nodes in any order, because each pair is caught when its second node is visited.

Walk through the first example, `root = [10, 4, 15, 2, 7, 12, 20]` with `k = 22`. The walk takes the nodes in the order 10, 15, 20, 12. The set holds 10, 15 and 20 after those three visits. When the walk reaches 12, the partner it needs is 22 minus 12, which is 10, and 10 is in the set. So the answer is true. The 4 is never visited.

The time is O(n), since each node is visited once and each set lookup is constant on average. The space is O(n) for the set.

Both approaches agree on the answer. The second one is the one to write, because it does not depend on the tree being balanced.
