A singly linked list can contain a loop. If it does, following the next links from the head eventually returns to a node you have already passed, because the last node points back to an earlier node in the list.

Return the node where the loop begins: the first node you reach a second time when you walk from the head. If the list has no loop, return nothing.

Do not change the list. Values can repeat, so tell nodes apart by identity, not by value. Your answer is judged by which node you return, not by the value it holds.

## Constraints

- The list has at most 10^4 nodes, and it may be empty.
- Each value is between -10^5 and 10^5.
- A loop, if there is one, points back to a node that is in the list.
