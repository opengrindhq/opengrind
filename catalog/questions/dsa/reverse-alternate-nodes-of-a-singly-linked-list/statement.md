You are given the head of a singly linked list of integers. Count its nodes from index 0.

- Nodes at even indices stay at the front, in the order they have now.
- Nodes at odd indices go after them, in reverse order.

Return the head of the resulting list. If the list is empty, return an empty list. The index decides where a node goes, not its value, and values may repeat.

<figure data-figure="question"></figure>

## Constraints

- `0 <= N <= 10^6`, where `N` is the number of nodes
- `-10^9 <= value <= 10^9`, and no value equals `-1`
