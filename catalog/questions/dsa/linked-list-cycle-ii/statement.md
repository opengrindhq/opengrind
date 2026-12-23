You are given the head of a singly linked list. Usually its last node links to nothing. But the last node may link back to a node of the list instead, and then the list has a loop.

Return the node where the loop begins: the first node you reach a second time when you walk from the head. If the list has no loop, return nothing.

<figure data-figure="question"></figure>

The last node can link back to any node: the head, one in the middle, or itself.

Values can repeat, so tell nodes apart by which node they are, not by the value they hold. Your answer is judged the same way. Do not change the list.

## Constraints

- The list has at most 10^4 nodes, and it may be empty.
- Each value is an integer between -10^5 and 10^5.
