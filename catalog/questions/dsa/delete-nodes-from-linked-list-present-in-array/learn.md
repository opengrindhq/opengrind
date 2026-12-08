## Pattern

Walk a linked list and remove the nodes that match a set of values, using a pointer to the last node you kept.

## Key insight

A removal only needs the last kept node to point past the removed one. A set of the values makes each check fast. A dummy node in front of the head turns "remove the head" into the same case as every other removal.

## Questions that lead there

1. For one node, what decides whether it stays?
2. How quickly can you check whether a value is in nums? What would make it quicker?
3. When you remove a node, which pointer has to change?
4. What is different about removing the first node?
5. After a removal, which node do you check next?
6. Why does a dummy node in front of the head help?

## Traps

- **Forgetting the head.** Ask: "What happens if the first node's value is in nums?" Let them run `remove-head`.
- **Skipping the next node.** Ask: "After a removal, which node has been checked, and which has not?" Let them run `adjacent-removals`.
- **Repeated values.** Ask whether a value in nums that appears twice changes the answer. Let them run `repeated-values-in-nums`.

## Prerequisites

- Linked lists: following `next` pointers and relinking them.
- Hash sets for constant-time membership checks.
