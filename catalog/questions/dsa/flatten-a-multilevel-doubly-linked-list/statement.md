You are given the head of a doubly linked list. Each node has a `prev`, a `next` and a `child` pointer. A `child` pointer is either `null` or leads to another doubly linked list of the same kind, whose nodes can have child lists of their own, to any depth.

Flatten the list so that every node is on one level. A node's child list goes right after that node, before the node that used to come next.

<figure data-figure="question"></figure>

Return the head of the flattened list. Every `child` must be `null`, and every `prev` must match the new order. An empty list stays empty.

In the tests, a list is written as one `[value, next, child]` entry per node. `next` and `child` are positions in the list of entries, or `null` for none, and position 0 is the head. The `prev` pointers follow from the `next` pointers. The answer is written the same way, with its entries in the flattened order.

## Constraints

- The number of nodes is at most `1000`
- `1 <= Node.val <= 10^5`, and values can repeat
