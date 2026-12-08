You are given the head of a singly linked list of integers. Number the nodes from `0`, starting at the head.

A node is a *peak* if its value is strictly greater than the values of both of its neighbours. A node is a *valley* if its value is strictly less than the values of both of its neighbours. Only a node with a neighbour on each side can be a peak or a valley. Peaks and valleys together are called *turning points*.

Find the smallest and the largest distance between two different turning points, where the distance between nodes `i` and `j` is `|i - j|`. Return them as `[minDistance, maxDistance]`.

If there are fewer than two turning points, return `[-1, -1]`.

## Constraints

- The number of nodes is in the range `[2, 10^5]`.
- `1 <= Node.val <= 10^5`
