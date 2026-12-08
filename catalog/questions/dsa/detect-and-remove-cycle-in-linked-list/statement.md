You are given `values`, the values of a singly linked list in order from the head, and `pos`. Build the list yourself with one node per value. Node `i` links to node `i + 1`. The last node links to nothing, unless `pos` is at least 0. In that case the last node links back to node `pos`, which makes a loop.

Detect whether the list has a cycle. If it does, remove the cycle by breaking the one link that closes it, so the last node links to nothing. If there is no cycle, change nothing.

Return the values of the list from the head, one value for each node, in order. The tests check only this returned list, which always equals `values`, so they cannot see whether the cycle was really cut. Cut it anyway, and list exactly one value per node by walking the list from the head.

## Constraints

- `1 <= values.length <= 100000`
- `-10000 <= values[i] <= 10000`
- `-1 <= pos < values.length`
