You are given the head of a singly linked list and an integer `k`. Starting from the head, split the list into blocks of `k` nodes in a row.

Reverse the order of the nodes inside each full block. The blocks themselves stay in the same order. If the last block has fewer than `k` nodes, leave it as it is.

Return the head of the changed list. You may change the links between nodes, but not the value in any node.

<figure data-figure="question"></figure>

## Constraints

- The list has `n` nodes, with `1 <= n <= 5,000`.
- `1 <= k <= n`.
- `0 <= Node.val <= 1,000`. Values may repeat.
