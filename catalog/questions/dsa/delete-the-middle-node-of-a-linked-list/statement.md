You are given `head`, the first node of a singly linked list. Remove the middle node and return the first node of what is left.

Positions start at 0. With `n` nodes, the middle is position `n / 2`, rounded down. So with an even number of nodes, it is the second of the two in the centre. If the list has only one node, removing it leaves an empty list.

The picture shows the first example. The red node is the one to remove.

<figure data-figure="question"></figure>

Values can repeat. Only the position decides which node goes.

## Constraints

- `1 <= n <= 100000`, where `n` is the number of nodes
- `1 <= node value <= 100000`
