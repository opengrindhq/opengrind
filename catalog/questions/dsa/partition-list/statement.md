You get `head`, the first node of a singly linked list, and an integer `x`. Rearrange the list so that every node with a value below `x` comes first. The nodes with a value of `x` or more come after them.

Inside each of the two groups, the nodes keep the order they had in the original list. Values may repeat, and `x` itself may or may not be in the list. One of the groups may be empty.

<figure data-figure="question"></figure>

Return the head of the rearranged list. The list may be empty, and then the answer is an empty list.

## Constraints

- The list has between `0` and `200` nodes.
- `-100 <= Node.val <= 100`
- `-200 <= x <= 200`
