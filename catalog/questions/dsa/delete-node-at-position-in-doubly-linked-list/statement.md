A doubly linked list holds values in order. Each node stores its value, a link to the node before it (`prev`) and a link to the node after it (`next`). The first node's `prev` and the last node's `next` are empty.

You are given `head`, the first node of such a list, and an integer `position`. Remove the node at that position and return the head of the resulting list. The head is at position 0. If the list had only one node, return an empty list.

Values can repeat, so go by position. The other nodes keep their order. Both kinds of link are checked: every `prev` must match the `next` that leads the other way, and the new first node's `prev` must be empty.

The picture shows the first example. The third node, at position 2, is removed, so its two neighbours become neighbours of each other.

<figure data-figure="question"></figure>

## Constraints

- `1 <= length of the list <= 10^5`
- `0 <= position < length of the list`
- `-10^9 <= value of each node <= 10^9`
