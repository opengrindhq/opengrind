You are given the head of a singly linked list and an integer `k`. Starting from the head, split the list into blocks of `k` nodes in a row. If the nodes run out, the last block is shorter.

Reverse the order of the nodes in the first block, leave the second block alone, reverse the third, and so on to the end of the list. The blocks themselves stay in the same order.

A short last block follows the same rule. If it is its turn to be reversed, reverse it. If not, leave it alone. When `k` is larger than the number of nodes, the whole list is the first block.

Return the head of the changed list. You may change the links between nodes, but not the value in any node.

<figure data-figure="question"></figure>

## Constraints

- The list has `n` nodes, with `1 <= n <= 5 * 10^4`.
- `-10^9 <= Node.val <= 10^9`. Values may repeat.
- `1 <= k <= 5 * 10^4`. `k` may be larger than `n`.
