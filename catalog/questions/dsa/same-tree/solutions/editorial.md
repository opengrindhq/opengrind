## Walk both trees level by level

Put the two roots in a queue as a pair. Take a pair off the front. If both are empty, there is nothing to compare. If only one is empty, or the two values differ, the trees are different. Otherwise add the two left children as a pair, and the two right children as a pair.

If the loop ends without a difference, the trees are the same. This takes O(n) time, where n is the number of nodes in the smaller tree, and O(w) space for the queue, where w is the widest level.

## Recurse on matching children

Two trees are the same when their roots hold the same value, and their left children are the same, and their right children are the same. An empty tree is the same only as another empty tree.

This is O(n) time, since each node is visited once. The space is O(h) for the recursion, where h is the height.

On `p = [5, 3, 8]` and `q = [5, 3, 9]`:

| Pair compared | Result |
|---|---|
| roots 5 and 5 | same, go on |
| left children 3 and 3 | same, go on |
| right children 8 and 9 | different, stop |

The answer is `false`. The shapes match, but one value is different.

The pair walk is a fine answer too. The recursive version is shorter and is the one to write in an interview.
