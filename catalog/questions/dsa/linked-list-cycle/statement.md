A linked list is a chain of nodes. Each node holds a value and a link to the next node. The first node is the head, and it is all you are given.

Follow the links from the head. Either you reach a node whose link is empty, and the list ends, or some link leads back to a node you have already passed, and you go round for ever. That second case is a loop. Its link may lead back to any earlier node, or a node may link to itself.

Return `true` if the list loops, and `false` if it ends. A list with no nodes does not loop.

Values can repeat. Two nodes with the same value are still two different nodes, so a repeated value is not a loop. Only reaching the same node again is.

<figure data-figure="question"></figure>

## Constraints

- The list has between 0 and 10^4 nodes.
- Each value is an integer between -10^5 and 10^5.
- You are not told where the loop starts, or whether there is one.
- Try to use a fixed amount of extra memory, however long the list is.
