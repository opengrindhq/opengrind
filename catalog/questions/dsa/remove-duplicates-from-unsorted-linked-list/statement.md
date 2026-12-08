You are given the head of a singly linked list of integers. The values are in no particular order, and equal values can be anywhere in the list.

Remove every node whose value already appeared earlier in the list, so each value is kept only at its first position. The other nodes keep their order. Return the head of the list.

Do not use a hash set, a map, or any other extra data structure. Only a fixed number of variables is allowed. The tests check only the returned list, not how you got it.

## Constraints

- `0 <= length <= 2000`, where length is the number of nodes
- `-10000 <= value <= 10000` for each node's value
