In a circular linked list, each node leads to the next one, and the last node leads back to the first. The first node is called the head.

You get a circular linked list with an even number of nodes as a list, `values`. It holds the nodes' values in order, starting from the head. After the last value, the circle goes back to `values[0]`.

<figure data-figure="question"></figure>

Split it into two circular linked lists of equal size. The first takes the first half of the nodes, and the second takes the other half. In each new list, the nodes keep their order, and the last node leads back to that list's own first node.

Return a list of two lists: the values of the first new list, then the values of the second, each read once round from its own first node. Only these values are checked.

Values can repeat.

## Constraints

- `2 <= values.length <= 10000`
- `values.length` is even
- `-10^9 <= values[i] <= 10^9`
