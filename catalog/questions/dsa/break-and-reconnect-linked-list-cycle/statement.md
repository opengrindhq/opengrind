You are given the values of a singly linked list, in order from the head. All values are different. Positions count from 0 at the head.

The last node links back to the node at position `entry`, which closes a loop. That node is where the loop starts. Call its value the start value. If the last node is at `entry`, it links to itself.

The picture shows the first example.

<figure data-figure="question"></figure>

Break the loop at the last node. Then link the last node to the node holding the smallest value that is greater than the start value. If no value is greater than the start value, link the last node to nothing.

Return the position of the node the last node links to, or `-1` if it links to nothing. The target may be the last node itself. The tests check only this returned position.

## Constraints

- `1 <= values.length <= 10^5`
- `1 <= values[i] <= 10^9`
- All values are different.
- `0 <= entry < values.length`
