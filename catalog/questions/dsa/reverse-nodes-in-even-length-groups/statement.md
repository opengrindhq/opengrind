You are given the head of a singly linked list. Split its nodes, in order, into groups. The first group holds 1 node, the second holds 2 nodes, the third holds 3 nodes, and so on. The last group takes whatever nodes are left, so it may be shorter than its full size. Judge the last group by the number of nodes it actually holds: reverse it only if that number is even.

Reverse the nodes of every group whose length is even. Then return the head of the list.

## Constraints

- The number of nodes is in the range `[1, 10^5]`.
- `0 <= Node.val <= 10^5`
