A singly linked list starts at the node `head`, and `x` is an integer. Rearrange the nodes so that every node whose value is below `x` comes first, and every node whose value is `x` or more comes after them. Within each of those two groups, the nodes keep the order they had in the original list.

Return the head of the rearranged list. An empty list stays empty.

## Constraints

- The number of nodes is in the range `0` to `200`.
- `-100 <= Node.val <= 100`
- `-200 <= x <= 200`
