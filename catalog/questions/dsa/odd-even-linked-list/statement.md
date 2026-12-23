You get the head of a singly linked list, which may be empty. Regroup its nodes so that the nodes in odd positions come first, followed by the nodes in even positions. Keep the original order inside each group.

Positions count from 1: the first node is odd, the second is even, and so on. A node's group depends on its position, never on its value. Values may repeat.

<figure data-figure="question"></figure>

Return the head of the regrouped list. Change only the links between nodes, and solve it in O(n) time with O(1) extra space.

## Constraints

- The list has between 0 and 10^4 nodes.
- `-10^6 <= Node.val <= 10^6`
