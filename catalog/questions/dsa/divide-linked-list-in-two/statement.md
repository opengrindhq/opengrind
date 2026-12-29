You are given the head of a singly linked list of integers. The list may be empty. Split it into two lists:

- The first list takes the 1st, 3rd, 5th and so on nodes, in their original order.
- The second list takes the 2nd, 4th, 6th and so on nodes, in their original order.

A node's place decides its list, never its value. Values may repeat.

<figure data-figure="question"></figure>

Return the two lists, first list then second list. If a list has no nodes, return it as an empty list. The tests check only the values of each returned list, in order.

## Constraints

- `0 <= length <= 5000`, where `length` is the number of nodes
- `1 <= value <= 10^9` for every node
