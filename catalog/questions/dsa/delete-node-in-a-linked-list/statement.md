You are given one node of a singly linked list. You are not given the head, and no link leads back to the nodes before yours.

Remove your node's value from the list. All the other values stay, in the same order, and the list ends up one node shorter.

Change the list in place and return nothing. The caller still holds the first node, and reads the list from it afterwards. Only the values are checked, not which node holds each one.

<figure data-figure="question"></figure>

## Constraints

- The list has between 2 and 1,000 nodes.
- Each value is an integer between -1,000 and 1,000, and no two nodes share a value.
- Your node is in the list and is never the last one.
