Two singly linked lists may join. After the join point, both lists continue through the same nodes until they end. Before the join point, each list has nodes of its own.

Given the heads of the two lists, return the first node they share. Compare nodes by identity, not by value: two different nodes can hold the same number and still be separate nodes. If the two lists share no node, return nothing.

Both lists must keep their links exactly as they were.

## Constraints

- Each list has between 1 and 3 * 10^4 nodes.
- Each value is between 1 and 10^5.
- The lists contain no loops.
- Try to use constant extra memory.
