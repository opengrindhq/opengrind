## Remove from the rest of the list, then check the head

Ask the same question of the rest of the list first: what is the list without the value, starting after this node? Attach that answer back to this node. Then, if this node's own value matches, return the rest instead of this node.

This is correct and visits each node once, so it takes O(n) time. The recursion goes as deep as the list, which is O(n) space on the call stack. On 10,000 nodes that can overflow the call stack in languages with a small default limit, Python among them.

## Walk with a placeholder node in front

Put a placeholder node in front of the head so that the head has a node before it. Walk a pointer from the placeholder. If the node after the pointer holds the value, skip it by pointing the pointer's next at the node after that. Otherwise move the pointer forward. The pointer only moves forward when it keeps the node, so a run of matches is removed completely.

Each node is looked at once, so it takes O(n) time and O(1) extra space. The answer is the placeholder's next node, which is the new head whether or not the old head was removed.

On the first example, `[5, 1, 5, 2, 5]` with `val = 5`:

| Pointer on | Next node | Action |
|---|---|---|
| placeholder | 5 | skip it, next is 1 |
| placeholder | 1 | keep, move on |
| 1 | 5 | skip it, next is 2 |
| 1 | 2 | keep, move on |
| 2 | 5 | skip it, next is nothing |

The list is now `1, 2`.
