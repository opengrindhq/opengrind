You are given the head of a doubly linked list. Each node has a `prev` pointer, a `next` pointer and a `child` pointer. A child pointer may lead to a separate doubly linked list of the same kind, which can have child lists of its own, and so on, to any depth.

Flatten the list so that every node sits in one level. When a node has a child list, that child list goes between the node and the node that followed it, and the child pointer of every node becomes `null`. Return the head of the flattened list. The `prev` pointers must match the new order.

The list comes in as a list of nodes. Each node is written as its value, the position of its `next` node and the position of its `child` node, with `null` for none. Position 0 is the head. The `prev` pointers follow from the `next` pointers. The answer is written the same way, with positions numbered along the flattened list, so the head is at position 0 and each node's `next` is the position after it. An empty list stays empty.

## Constraints

- The number of nodes is at most `1000`
- `1 <= Node.val <= 10^5`
