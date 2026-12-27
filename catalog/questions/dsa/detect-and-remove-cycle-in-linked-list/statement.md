You are given `values`, the values of a singly linked list from the head to the last node, and `pos`. First build the list, with one node for each value:

- Each node links to the next one.
- If `pos` is `0` or more, the last node links back to node `pos`, counting from 0 at the head. The list then has a cycle: following the links goes round for ever.
- If `pos` is `-1`, the last node links to nothing, and there is no cycle.

Find out from the links whether the list has a cycle. If it does, remove it by cutting the one link that closes it, so the last node links to nothing. If it doesn't, change nothing.

<figure data-figure="question"></figure>

Return the values of the list from the head, one for each node, in order.

The last node can link back to any node: the head, one in the middle, or itself. Values can repeat, and two nodes with the same value are still different nodes.

The returned list always equals `values`, so the tests can't see whether you really cut the cycle. Cut it anyway, and read the values by walking the list from the head.

## Constraints

- `1 <= values.length <= 100000`
- `-10000 <= values[i] <= 10000`
- `-1 <= pos < values.length`
