A doubly linked list holds values in order. Each node stores its value, a link to the node before it (`prev`) and a link to the node after it (`next`). The first node has no `prev` and the last node has no `next`.

Given the head of such a list and a position, remove the node at that position and return the head of the updated list. Positions start at 0 at the head. Keep the `prev` and `next` links of the remaining nodes correct: the tests read the returned list from the head and fail an answer whose `prev` links don't point back. If the list had only one node, the returned list is empty.

## Constraints

- `1 <= length of the list <= 10^5`
- `0 <= position < length of the list`
- `-10^9 <= value of each node <= 10^9`
