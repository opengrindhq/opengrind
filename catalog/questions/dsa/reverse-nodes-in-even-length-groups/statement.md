You are given the head of a singly linked list. Split its nodes, in order, into groups. The first group has room for 1 node, the second for 2, the third for 3, and so on. The last group takes the nodes that are left, so it may hold fewer than it has room for.

Reverse the nodes of every group that really holds an even number of nodes, the last group too. Leave the other groups as they are. The groups themselves stay in the same order.

Return the head of the changed list.

<figure data-figure="question"></figure>

## Constraints

- The list has `n` nodes, with `1 <= n <= 10^5`.
- `0 <= Node.val <= 10^5`. Values may repeat.
