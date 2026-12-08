You are given the head of a singly linked list. Split the list into consecutive blocks of `k` nodes, starting from the head. Turn each full block around, so its nodes come out in the opposite order. If the last block has fewer than `k` nodes, leave it exactly as it is.

Return the head of the changed list.

You may change which node points to which, but you must not change any node's value. The values stay in their nodes.

## Constraints

- The list has `n` nodes, with `1 <= n <= 5,000`.
- `1 <= k <= n`.
- `0 <= Node.val <= 1,000`.
