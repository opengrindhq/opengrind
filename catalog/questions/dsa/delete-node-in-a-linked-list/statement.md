A singly linked list has distinct values, and you are given one node in it. You are not given the head of the list, so you cannot reach the nodes that come before the given node.

Remove the given node from the list. The values before it and after it keep their order, and the list ends up one node shorter. The given node is never the last node, so a node always follows it.

The result is the whole list's values, in order, read from its first node after the removal. The first node's position never changes, even when the given node is the first one.

## Constraints

- The list has at least 2 and at most 1000 nodes.
- Each value is between -1000 and 1000, and no two nodes share a value.
- The node to remove is in the list and is not the last node.
