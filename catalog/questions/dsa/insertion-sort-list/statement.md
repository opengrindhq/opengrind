Given the head of a singly linked list of integers, sort the list in ascending order and return the head of the sorted list.

Build the sorted list one node at a time. Take the next node that is not yet in order, find the place it belongs among the nodes already in order, and link it in there. Repeat until every node is in order. Relink the existing nodes; do not copy their values into new nodes.

## Constraints

- `1 <= number of nodes <= 5000`
- `-5000 <= Node.val <= 5000`
