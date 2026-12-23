You get the heads of two singly linked lists, A and B. The lists may join: from some node on, both run through the very same nodes until the end. Before that, each list has only nodes of its own.

Return the first node the two lists share. If they share no node, return nothing.

<figure data-figure="question"></figure>

Compare nodes, not values. Two different nodes can hold the same number, and they are still different nodes.

Don't change either list.

## Constraints

- Each list has between 1 and 30,000 nodes.
- Each value is an integer between 1 and 100,000, and values may repeat.
- Neither list contains a loop.
- Try to use constant extra memory.
