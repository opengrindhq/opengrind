You are given the head of a singly linked list of integers. Number the nodes from `0`, starting at the head.

A node is a *peak* if its value is strictly greater than the values of both its neighbours. It is a *valley* if its value is strictly less than both. The first and last nodes have only one neighbour, so they are never either. Peaks and valleys together are called *turning points*.

<figure data-figure="question"></figure>

The distance between nodes `i` and `j` is `|i - j|`. Find the smallest and the largest distance between two different turning points, and return them as `[minDistance, maxDistance]`.

If there are fewer than two turning points, return `[-1, -1]`.

## Constraints

- The number of nodes is in the range `[2, 10^5]`.
- `1 <= Node.val <= 10^5`
