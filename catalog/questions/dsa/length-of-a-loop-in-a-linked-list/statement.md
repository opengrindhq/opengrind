You are given the head of a singly linked list. Its last node may link back to a node of the list, and then the list has a loop: from that node on, following the links goes round for ever.

Return the number of nodes in the loop. Nodes before the loop don't count. If the list has no loop, return `0`.

<figure data-figure="question"></figure>

The last node can link back to any node: the head, one in the middle, or itself. You are not told which.

Values can repeat. Two nodes with the same value are still different nodes, so a repeated value is not a loop.

## Constraints

- `1 <= number of nodes <= 10^5`
- `0 <= node value <= 10^4`
