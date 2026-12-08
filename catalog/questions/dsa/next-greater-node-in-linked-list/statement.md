You are given the head of a singly linked list with `n` nodes. Each node holds a positive integer.

For every node, look at the nodes that come after it. Its answer is the value of the first of them that is strictly larger than it, or `0` when no later node is larger.

Return a list with one answer per node, in list order.

## Constraints

- `1 <= n <= 10^4`
- `1 <= Node.val <= 10^9`
