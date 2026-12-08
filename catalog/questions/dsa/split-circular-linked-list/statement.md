You are given a circular linked list with an even number of nodes, N. The values are given in order around the circle, starting from the head.

Split it into two circular lists of equal size. The first list takes the first N/2 nodes, and the second list takes the last N/2 nodes. Each new list is circular, so its last node points back to its own first node. The tests check only the returned values, not the pointers.

Return a list of two lists: the first holds the values of the first new list in order from its head, and the second holds the values of the second new list in order from its head.

## Constraints

- `2 <= values.length <= 10000`
- `values.length` is even
- `-10^9 <= values[i] <= 10^9`
