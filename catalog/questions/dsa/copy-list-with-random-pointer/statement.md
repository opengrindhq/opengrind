Each node in a linked list holds a value, a next link to the following node, and a random link. The random link may go to any node in the list, even the node itself, or it may be empty.

Return the head of a deep copy of the list: a new node for every node, in the same order, with the same values. If a node's random link goes to some node, its copy's random link goes to the copy of that node. An empty random link stays empty. No link in the copy may lead to an original node.

<figure data-figure="question"></figure>

In the examples, each node is written as its value and its random link. The link is the position, counted from 0, of the node it goes to, or null if it is empty.

Values can repeat. If the list is empty, return an empty list.

## Constraints

- The list has between 0 and 1000 nodes.
- Each value is an integer between -10^4 and 10^4.
- Each random link is either empty or goes to a node in the list.
