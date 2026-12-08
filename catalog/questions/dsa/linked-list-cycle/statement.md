A linked list is a chain of nodes. Each node holds a value and a link to the next node, and the last node's link is empty. In this list the chain may loop: some node's link can point back to a node earlier in the chain, or to the node itself.

You are given the head of the list, which is the first node. Decide whether the chain loops.

Return `true` if, starting at the head and following links, you can reach some node a second time. Return `false` if the chain ends at an empty link. A list with no nodes does not loop.

Only the head is passed in. Where a loop starts is not given.

## Constraints

- The list has between 0 and 10^4 nodes.
- Each value is between -10^5 and 10^5.
- Links are the only connections between the nodes.
- Try to use constant extra memory.
